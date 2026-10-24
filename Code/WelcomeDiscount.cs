using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Web.SessionState;
using Cafe101Website.Code;

namespace Cafe101Website.Code
{
    // A new customer's welcome offer: a random discount between 5% and 50%
    // (in steps of 5) on every product, valid for 2 days after signup.
    //
    // No database change is needed:
    //  - "new customer" and the 2-day window come from Users.CreatedAt,
    //    which RegisterCustomer already sets at signup.
    //  - the random percentage is derived from the customer's UserID and
    //    signup time, so it is different from customer to customer but
    //    always the same for the same customer (it can't change on refresh).
    public class WelcomeOffer
    {
        public int Percent { get; set; }
        public DateTime ExpiresAt { get; set; }

        public string BannerHtml =>
            "<div class=\"alert alert-success\" style=\"display:block;max-width:1160px;margin:16px auto;text-align:center;\">" +
            "&#127881; <strong>Welcome offer: " + Percent + "% off everything</strong> &mdash; " +
            "new customers only, ends " + ExpiresAt.ToString("ddd d MMM 'at' HH:mm") + "." +
            "</div>";
    }

    // One cart line with the welcome discount applied, for display and checkout.
    public class PricedLine
    {
        public int ItemID { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal OriginalPrice { get; set; }   // normal menu price
        public decimal Price { get; set; }           // price after discount (equals OriginalPrice if none)
        public bool Discounted { get; set; }
        public decimal Subtotal => Price * Quantity;
    }

    public static class WelcomeDiscount
    {
        public const int ValidDays = 2;
        static readonly int[] Steps = { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };

        // Returns the offer for the logged-in customer, or null if they are
        // not a customer, not new any more (signed up over 2 days ago), or
        // anything goes wrong - a discount problem must never break ordering.
        public static WelcomeOffer ForSession(HttpSessionState session)
        {
            try
            {
                if (session == null) return null;
                if (!string.Equals(session["Role"] as string, "Customer", StringComparison.Ordinal)) return null;
                if (!(session["UserId"] is int)) return null;
                return ForCustomer((int)session["UserId"]);
            }
            catch (Exception ex)
            {
                Logger.LogError("WelcomeDiscount.ForSession", ex);
                return null;
            }
        }

        public static WelcomeOffer ForCustomer(int userId)
        {
            // The 2-day window is judged by the database clock, the same
            // clock that stamped CreatedAt when the customer registered.
            DataTable dt = DatabaseHelper.GetDataTable(
                "SELECT CreatedAt, " +
                "CASE WHEN DATEADD(DAY, @d, CreatedAt) > GETDATE() THEN 1 ELSE 0 END AS Active " +
                "FROM Users WHERE UserID=@id AND Role='Customer'",
                new System.Data.SqlClient.SqlParameter("@d", ValidDays),
                new System.Data.SqlClient.SqlParameter("@id", userId));

            if (dt.Rows.Count == 0 || dt.Rows[0]["CreatedAt"] == DBNull.Value) return null;
            if (Convert.ToInt32(dt.Rows[0]["Active"]) != 1) return null;

            DateTime created = Convert.ToDateTime(dt.Rows[0]["CreatedAt"]);
            return new WelcomeOffer
            {
                Percent = PercentFor(userId, created),
                ExpiresAt = created.AddDays(ValidDays)
            };
        }

        static int PercentFor(int userId, DateTime createdAt)
        {
            using (var sha = SHA256.Create())
            {
                byte[] h = sha.ComputeHash(Encoding.UTF8.GetBytes(userId + "|" + createdAt.Ticks + "|cafe101-welcome"));
                uint v = BitConverter.ToUInt32(h, 0);
                return Steps[(int)(v % (uint)Steps.Length)];
            }
        }

        public static decimal Apply(decimal price, int percent) =>
            percent <= 0 ? price : Math.Round(price * (100 - percent) / 100m, 2, MidpointRounding.AwayFromZero);

        public static List<PricedLine> PriceLines(IEnumerable<CartItem> cart, int percent)
        {
            var lines = new List<PricedLine>();
            foreach (var c in cart)
                lines.Add(new PricedLine
                {
                    ItemID = c.ItemID,
                    Name = c.Name,
                    Quantity = c.Quantity,
                    OriginalPrice = c.Price,
                    Price = Apply(c.Price, percent),
                    Discounted = percent > 0
                });
            return lines;
        }
    }
}
