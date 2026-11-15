using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Cafe101Website.Code
{
    public enum OtpResult { Ok, Wrong, Locked, CodeJustIssued }

    // Delivery one-time code. Uses DatabaseHelper's own connection (Cafe101DB).
    // Adds its own columns to Orders automatically the first time it runs - no SQL script needed.
    public static class DeliveryOtp
    {
        const int MaxAttempts = 5;
        static bool _schemaReady;
        static readonly object _lock = new object();

        static void EnsureColumns()
        {
            if (_schemaReady) return;
            lock (_lock)
            {
                if (_schemaReady) return;
                DatabaseHelper.ExecuteNonQuery("IF COL_LENGTH('dbo.Orders','DeliveryOtp') IS NULL ALTER TABLE dbo.Orders ADD DeliveryOtp VARCHAR(6) NULL");
                DatabaseHelper.ExecuteNonQuery("IF COL_LENGTH('dbo.Orders','OtpAttempts') IS NULL ALTER TABLE dbo.Orders ADD OtpAttempts INT NOT NULL CONSTRAINT DF_Orders_OtpAttempts DEFAULT 0");
                DatabaseHelper.ExecuteNonQuery("IF COL_LENGTH('dbo.Orders','OtpEmailed') IS NULL ALTER TABLE dbo.Orders ADD OtpEmailed BIT NOT NULL CONSTRAINT DF_Orders_OtpEmailed DEFAULT 0");
                _schemaReady = true;
            }
        }

        static string NewCode()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                var b = new byte[4];
                uint v;
                do { rng.GetBytes(b); v = BitConverter.ToUInt32(b, 0); }
                while (v >= 4294000000u);              // avoid modulo bias
                return (v % 1000000u).ToString("000000");
            }
        }

        // Checkout: Delivery orders only. Never throws (a failure must not break the order).
        public static void Assign(int orderId)
        {
            try
            {
                EnsureColumns();
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Orders SET DeliveryOtp=@o, OtpAttempts=0, OtpEmailed=0 WHERE OrderID=@id AND OrderType='Delivery'",
                    new SqlParameter("@o", NewCode()), new SqlParameter("@id", orderId));
            }
            catch (Exception ex) { Logger.LogError("DeliveryOtp.Assign", ex); }
        }

        // Returns the code ONLY if this customer owns the order and it is still undelivered.
        public static string GetForOwner(int orderId, int customerId)
        {
            EnsureColumns();
            object o = DatabaseHelper.ExecuteScalar(
                "SELECT DeliveryOtp FROM Orders WHERE OrderID=@id AND CustomerID=@c AND OrderType='Delivery' " +
                "AND Status NOT IN ('Delivered','Cancelled')",
                new SqlParameter("@id", orderId), new SqlParameter("@c", customerId));
            return o == null || o is DBNull ? null : o.ToString();
        }

        // Server-side check - the driver never sees the code.
        public static OtpResult Verify(int orderId, string entered, out int attemptsLeft)
        {
            attemptsLeft = 0;
            EnsureColumns();
            var dt = DatabaseHelper.GetDataTable(
                "SELECT DeliveryOtp, OtpAttempts FROM Orders WHERE OrderID=@id AND OrderType='Delivery'",
                new SqlParameter("@id", orderId));
            if (dt.Rows.Count == 0) return OtpResult.Locked;      // not a delivery order: never completes here

            // Delivery order with no code yet (placed before OTP existed): issue one now and
            // refuse - delivery can never be completed without the customer's code.
            if (dt.Rows[0]["DeliveryOtp"] is DBNull)
            {
                Assign(orderId);
                EmailOnce(orderId);
                return OtpResult.CodeJustIssued;
            }

            string otp = dt.Rows[0]["DeliveryOtp"].ToString();
            int attempts = Convert.ToInt32(dt.Rows[0]["OtpAttempts"]);
            if (attempts >= MaxAttempts) return OtpResult.Locked;

            if ((entered ?? "").Trim() == otp) return OtpResult.Ok;

            DatabaseHelper.ExecuteNonQuery("UPDATE Orders SET OtpAttempts=OtpAttempts+1 WHERE OrderID=@id",
                new SqlParameter("@id", orderId));
            attemptsLeft = MaxAttempts - attempts - 1;
            if (attemptsLeft <= 0) { NotifyManagersLocked(orderId); return OtpResult.Locked; }
            return OtpResult.Wrong;
        }

        // ---- Manager tools -------------------------------------------------------------

        // Tells the managers' mailbox the moment an order locks (never throws).
        static void NotifyManagersLocked(int orderId)
        {
            try
            {
                var dt = DatabaseHelper.GetDataTable("SELECT CustomerName, ISNULL(DeliveryAddress,'') AS Addr FROM Orders WHERE OrderID=@id",
                    new SqlParameter("@id", orderId));
                string who = dt.Rows.Count > 0 ? dt.Rows[0]["CustomerName"].ToString() : "";
                string addr = dt.Rows.Count > 0 ? dt.Rows[0]["Addr"].ToString() : "";
                DatabaseHelper.PostManagerMail("Delivery",
                    "Delivery order #" + orderId + " is locked",
                    "The driver entered the wrong delivery code " + MaxAttempts + " times.\n" +
                    "Customer: " + who + "\nAddress: " + addr + "\n" +
                    "Check with the customer, then unlock the order or issue a new code.",
                    "~/Account/DeliveryCodes.aspx");
            }
            catch (Exception ex) { Logger.LogError("DeliveryOtp.NotifyManagersLocked", ex); }
        }

        public static DataTable GetLockedOrders()
        {
            EnsureColumns();
            return DatabaseHelper.GetDataTable(
                "SELECT o.OrderID, o.CustomerName, ISNULL(o.DeliveryAddress,'') AS DeliveryAddress, o.Status, o.OtpAttempts, " +
                "ISNULL(u.FirstName+' '+u.LastName,'-') AS Driver " +
                "FROM Orders o LEFT JOIN Users u ON o.DeliveryStaffID=u.UserID " +
                "WHERE o.OrderType='Delivery' AND o.OtpAttempts>=@m AND o.Status NOT IN ('Delivered','Cancelled') " +
                "ORDER BY o.OrderID", new SqlParameter("@m", MaxAttempts));
        }

        public static int GetLockedCount()
        {
            EnsureColumns();
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Orders WHERE OrderType='Delivery' AND OtpAttempts>=@m AND Status NOT IN ('Delivered','Cancelled')",
                new SqlParameter("@m", MaxAttempts)));
        }

        // Manager: give the driver 5 fresh tries with the SAME code.
        public static void Unlock(int orderId)
        {
            EnsureColumns();
            DatabaseHelper.ExecuteNonQuery("UPDATE Orders SET OtpAttempts=0 WHERE OrderID=@id", new SqlParameter("@id", orderId));
        }

        // Manager: new code + fresh tries, and the customer is emailed the new code.
        public static void Reissue(int orderId)
        {
            Assign(orderId);       // new code, attempts 0, OtpEmailed 0
            EmailOnce(orderId);
        }

        // For the order-confirmation email: the code for a Delivery order, or null.
        public static string GetForEmail(int orderId)
        {
            try
            {
                EnsureColumns();
                object o = DatabaseHelper.ExecuteScalar(
                    "SELECT DeliveryOtp FROM Orders WHERE OrderID=@id AND OrderType='Delivery'", new SqlParameter("@id", orderId));
                return o == null || o is DBNull ? null : o.ToString();
            }
            catch (Exception ex) { Logger.LogError("DeliveryOtp.GetForEmail", ex); return null; }
        }

        // Emails the code once per order, in the background.
        public static void EmailOnce(int orderId)
        {
            Task.Run(() =>
            {
                bool claimed = false;
                try
                {
                    EnsureColumns();
                    int rows = DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Orders SET OtpEmailed=1 WHERE OrderID=@id AND OrderType='Delivery' AND OtpEmailed=0 AND DeliveryOtp IS NOT NULL",
                        new SqlParameter("@id", orderId));
                    if (rows == 0) return;
                    claimed = true;

                    string otp = Convert.ToString(DatabaseHelper.ExecuteScalar(
                        "SELECT DeliveryOtp FROM Orders WHERE OrderID=@id", new SqlParameter("@id", orderId)));
                    var order = DatabaseHelper.GetOrderForPayment(orderId);
                    if (order.Rows.Count == 0 || string.IsNullOrEmpty(otp)) return;
                    string email = order.Rows[0]["CustomerEmail"].ToString();
                    string name = order.Rows[0]["CustomerName"].ToString();
                    if (string.IsNullOrWhiteSpace(email)) return;

                    SendBrevo(email, name, "Your Caf\u00e9101 delivery code for order #" + orderId,
                        "<p>Hi " + WebUtility.HtmlEncode(name) + ",</p>" +
                        "<p>Your delivery code for order <b>#" + orderId + "</b> is:</p>" +
                        "<p style='font-size:32px;letter-spacing:6px;font-weight:bold'>" + otp + "</p>" +
                        "<p>Give this code to the driver <b>only when your order arrives</b>. " +
                        "The delivery can't be completed without it.</p>");
                    claimed = false;
                }
                catch (Exception ex)
                {
                    Logger.LogError("DeliveryOtp.EmailOnce", ex);
                    if (claimed)   // allow a later page load to retry
                        try { DatabaseHelper.ExecuteNonQuery("UPDATE Orders SET OtpEmailed=0 WHERE OrderID=@id", new SqlParameter("@id", orderId)); }
                        catch { }
                }
            });
        }

        static void SendBrevo(string to, string toName, string subject, string html)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var body = new JavaScriptSerializer().Serialize(new Dictionary<string, object> {
                { "sender", new Dictionary<string, string> { { "name", "Caf\u00e9101" }, { "email", ConfigurationManager.AppSettings["Email:FromAddress"] } } },
                { "to", new[] { new Dictionary<string, string> { { "email", to }, { "name", toName } } } },
                { "subject", subject },
                { "htmlContent", html }
            });
            var req = (HttpWebRequest)WebRequest.Create("https://api.brevo.com/v3/smtp/email");
            req.Method = "POST";
            req.ContentType = "application/json";
            req.Headers.Add("api-key", ConfigurationManager.AppSettings["Brevo:ApiKey"]);
            byte[] data = Encoding.UTF8.GetBytes(body);
            req.ContentLength = data.Length;
            using (var rs = req.GetRequestStream()) rs.Write(data, 0, data.Length);
            try
            {
                using (var resp = (HttpWebResponse)req.GetResponse()) { }
            }
            catch (WebException wex)
            {
                string detail = "";
                if (wex.Response != null)
                    using (var sr = new StreamReader(wex.Response.GetResponseStream())) detail = sr.ReadToEnd();
                throw new Exception("Brevo error: " + detail, wex);
            }
        }
    }
}