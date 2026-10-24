using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Security.Cryptography;
using System.Configuration;
using System.Web;
using System.Web.Caching;

namespace Cafe101Website.Code
{
    // Website data-access helper.
    // Mirrors the FES DatabaseHelper.cs conventions (same hashing, same
    // parameterised-query pattern) so the two applications share one
    // consistent way of talking to the same Caf\u00e9101 database.
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["Cafe101DB"].ConnectionString;

        // Short-lived server cache for read-heavy, rarely-changing data
        // (menu/categories). Cuts a DB round trip on nearly every page
        // load without risking stale prices for more than a few seconds.
        private static readonly Cache PageCache = HttpRuntime.Cache;
        private static T GetOrSetCache<T>(string key, int seconds, Func<T> load)
        {
            if (PageCache[key] is T cached) return cached;
            var value = load();
            PageCache.Insert(key, value, null, DateTime.Now.AddSeconds(seconds), Cache.NoSlidingExpiration);
            return value;
        }
        public static void InvalidateMenuCache()
        {
            PageCache.Remove("categories");
            PageCache.Remove("featured");
            PageCache.Remove("featured:4");
        }

        public static SqlConnection GetConnection() => new SqlConnection(ConnectionString);

        public static int ExecuteNonQuery(string sql, params SqlParameter[] p)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandTimeout = 30;
                if (p != null) cmd.Parameters.AddRange(p);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] p)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandTimeout = 30;
                if (p != null) cmd.Parameters.AddRange(p);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static DataTable GetDataTable(string sql, params SqlParameter[] p)
        {
            var dt = new DataTable();
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandTimeout = 30;
                if (p != null) cmd.Parameters.AddRange(p);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // \u2500\u2500 AUTH: unified login across staff (Users) and customers \u2500\u2500\u2500\u2500\u2500\u2500
        // Returns a AuthResult describing who logged in, or null if invalid.
        public class AuthResult
        {
            public int Id;
            public string FullName;
            public string Email;
            public string Role;       // Cashier / HeadChef / Manager / Owner / DeliveryStaff / Customer
            public bool IsStaff;
        }

        public static AuthResult Login(string email, string password)
        {
            string hash = HashPassword(password);

            // Everyone (staff AND customers) lives in the Users table.
            // Customers have Role = 'Customer'.
            var user = GetDataTable(
                "SELECT UserID, FirstName+' '+LastName AS FullName, Role, Email " +
                "FROM Users WHERE Email=@e AND PasswordHash=@p AND IsActive=1",
                new SqlParameter("@e", email), new SqlParameter("@p", hash));
            if (user.Rows.Count > 0)
            {
                string role = user.Rows[0]["Role"].ToString();
                return new AuthResult
                {
                    Id = (int)user.Rows[0]["UserID"],
                    FullName = user.Rows[0]["FullName"].ToString(),
                    Email = user.Rows[0]["Email"].ToString(),
                    Role = role,
                    IsStaff = role != "Customer"
                };
            }

            return null;
        }

        // PASSWORD RESET \u2500\u2500 token-based, emailed via EmailService \u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500
        public static Guid? GeneratePasswordResetToken(string email)
        {
            var token = Guid.NewGuid();
            int rows = ExecuteNonQuery(
                "UPDATE Users SET ResetToken=@t, ResetTokenExpiry=DATEADD(MINUTE,30,GETDATE()) WHERE Email=@e",
                new SqlParameter("@t", token), new SqlParameter("@e", email));
            return rows > 0 ? (Guid?)token : null;
        }

        // Looks up a display name for a known email, so the reset email can
        // say "Hi Lungisani" instead of a generic greeting. Returns null for
        // an unrecognised email (caller should still send a generic email or
        // none at all - never reveal via a different code path).
        public static string GetNameForEmail(string email)
        {
            var user = GetDataTable(
                "SELECT FirstName FROM Users WHERE Email=@e", new SqlParameter("@e", email));
            return user.Rows.Count > 0 ? user.Rows[0]["FirstName"].ToString() : null;
        }

        public static bool ResetPasswordWithToken(Guid token, string newPassword)
        {
            string hash = HashPassword(newPassword);
            int rows = ExecuteNonQuery(
                "UPDATE Users SET PasswordHash=@p, ResetToken=NULL, ResetTokenExpiry=NULL " +
                "WHERE ResetToken=@t AND ResetTokenExpiry > GETDATE()",
                new SqlParameter("@p", hash), new SqlParameter("@t", token));
            return rows > 0;
        }

        public static bool EmailInUse(string email)
        {
            int count = Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email=@e", new SqlParameter("@e", email)));
            return count > 0;
        }

        public static void RegisterCustomer(string firstName, string lastName, string email,
            string phone, string address, string password)
        {
            ExecuteNonQuery(
                "INSERT INTO Users (FirstName,LastName,Email,Phone,Address,PasswordHash,Role,IsActive,CreatedAt) " +
                "VALUES (@fn,@ln,@em,@ph,@ad,@pw,'Customer',1,GETDATE())",
                new SqlParameter("@fn", firstName),
                new SqlParameter("@ln", lastName),
                new SqlParameter("@em", email),
                new SqlParameter("@ph", (object)phone ?? DBNull.Value),
                new SqlParameter("@ad", (object)address ?? DBNull.Value),
                new SqlParameter("@pw", HashPassword(password)));
        }

        // \u2500\u2500 STOCK PHOTO FALLBACK (Unsplash, free-license CDN \u2014 same
        // approach used across free food-tech demo sites) used only when
        // an item has no ImagePath of its own set in the database yet.
        private static readonly System.Collections.Generic.Dictionary<string, string> StockPhotos =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "coffee",    "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?w=500&q=70" },
            { "cappuccino","https://images.unsplash.com/photo-1572442388796-11668a67e53d?w=500&q=70" },
            { "latte",     "https://images.unsplash.com/photo-1561047029-3000c68339ca?w=500&q=70" },
            { "espresso",  "https://images.unsplash.com/photo-1510707577719-ae7c14805e3a?w=500&q=70" },
            { "tea",       "https://images.unsplash.com/photo-1519676867240-f03562e64548?w=500&q=70" },
            { "burger",    "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=500&q=70" },
            { "sandwich",  "https://images.unsplash.com/photo-1509722747041-616f39b57569?w=500&q=70" },
            { "toastie",   "https://images.unsplash.com/photo-1528736235302-52922df5c122?w=500&q=70" },
            { "wrap",      "https://images.unsplash.com/photo-1626700051175-6818013e1d4f?w=500&q=70" },
            { "pizza",     "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=500&q=70" },
            { "muffin",    "https://images.unsplash.com/photo-1607958996333-41aef7caefaa?w=500&q=70" },
            { "croissant", "https://images.unsplash.com/photo-1555507036-ab1f4038808a?w=500&q=70" },
            { "cake",      "https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=500&q=70" },
            { "cookie",    "https://images.unsplash.com/photo-1499636136210-6f4ee915583e?w=500&q=70" },
            { "salad",     "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=500&q=70" },
            { "juice",     "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=500&q=70" },
            { "smoothie",  "https://images.unsplash.com/photo-1502741224143-90386d7f8c82?w=500&q=70" },
            { "water",     "https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=500&q=70" },
            { "chips",     "https://images.unsplash.com/photo-1630384060421-cb20d0e0649d?w=500&q=70" },
            { "pasta",     "https://images.unsplash.com/photo-1551183053-bf91a1d81141?w=500&q=70" },
            { "hot chocolate", "https://images.unsplash.com/photo-1542990253-0d0f5be5f0ed?w=500&q=70" },
            { "chocolate", "https://images.unsplash.com/photo-1481391319762-47dff72954d9?w=500&q=70" },
            { "milkshake", "https://images.unsplash.com/photo-1572490122747-3968b75cc699?w=500&q=70" },
            { "brownie",   "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=500&q=70" },
            { "scone",     "https://images.unsplash.com/photo-1571506165871-ee72a35bc9d4?w=500&q=70" },
            { "bagel",     "https://images.unsplash.com/photo-1585478259715-4d3a5f3f9a8e?w=500&q=70" },
            { "pie",       "https://images.unsplash.com/photo-1621743478914-cc8a86d7e7b5?w=500&q=70" },
            { "waffle",    "https://images.unsplash.com/photo-1562376552-0d160a2f238d?w=500&q=70" },
            { "pancake",   "https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=500&q=70" },
            { "yoghurt",   "https://images.unsplash.com/photo-1488477181946-6428a0291777?w=500&q=70" },
            { "yogurt",    "https://images.unsplash.com/photo-1488477181946-6428a0291777?w=500&q=70" },
            { "chicken",   "https://images.unsplash.com/photo-1598103442097-8b74394b95c6?w=500&q=70" },
            { "egg",       "https://images.unsplash.com/photo-1482049016688-2d3e1b311543?w=500&q=70" },
            { "cheese",    "https://images.unsplash.com/photo-1486297678162-eb2a19b0a32d?w=500&q=70" },
            { "soup",      "https://images.unsplash.com/photo-1547592166-23ac45744acd?w=500&q=70" },
        };
        private static readonly string[] GenericFoodPhotos = {
            "https://images.unsplash.com/photo-1546554137-f86b9593a222?w=500&q=70",
            "https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=500&q=70",
            "https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=500&q=70",
            "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=500&q=70",
            "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?w=500&q=70",
        };

        public static string ResolveItemPhoto(string itemName, string dbImagePath)
        {
            if (!string.IsNullOrWhiteSpace(dbImagePath)) return null; // caller uses the real DB image instead
            foreach (var kv in StockPhotos)
                if (itemName.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0) return kv.Value;
            // No keyword matched \u2014 pick a stable-but-varied fallback so
            // unmatched items don't all show the exact same photo.
            int hash = Math.Abs(itemName.ToLowerInvariant().GetHashCode());
            return GenericFoodPhotos[hash % GenericFoodPhotos.Length];
        }

        // \u2500\u2500 MENU (public) \u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500
        public static DataTable GetCategories() =>
            GetOrSetCache("categories", 30, () =>
                GetDataTable("SELECT CategoryID, Name FROM Categories WHERE IsActive=1 ORDER BY Name"));

        public static DataTable GetMenuItems(int? categoryId = null, string search = null)
        {
            // Reviews are an optional enhancement: if the Review table/schema is
            // not yet deployed on the configured database, the menu must still load.
            string filters = " FROM MenuItems m JOIN Categories c ON m.CategoryID=c.CategoryID WHERE 1=1 ";
            var ps = new System.Collections.Generic.List<SqlParameter>();
            if (categoryId.HasValue) { filters += "AND m.CategoryID=@cid "; ps.Add(new SqlParameter("@cid", categoryId.Value)); }
            if (!string.IsNullOrWhiteSpace(search)) { filters += "AND m.Name LIKE @s "; ps.Add(new SqlParameter("@s", "%" + search + "%")); }

            string ratedSql = "SELECT m.ItemID, c.Name AS Category, m.Name, m.Description, m.Price, " +
                "m.StockQty, m.MinStockQty, m.IsAvailable, ISNULL(m.ImagePath,'') AS ImagePath, " +
                "CAST(CASE WHEN m.StockQty <= m.MinStockQty THEN 1 ELSE 0 END AS BIT) AS LowStock, " +
                "CAST(ISNULL((SELECT AVG(CAST(r.Rating AS DECIMAL(5,2))) FROM Review r WHERE r.MenuItemID=m.ItemID),0) AS DECIMAL(5,2)) AS AvgRating, " +
                "(SELECT COUNT(*) FROM Review r WHERE r.MenuItemID=m.ItemID) AS ReviewCount " + filters + " ORDER BY c.Name, m.Name";
            try { return GetDataTable(ratedSql, ps.ToArray()); }
            catch (SqlException)
            {
                string basicSql = "SELECT m.ItemID, c.Name AS Category, m.Name, m.Description, m.Price, " +
                    "m.StockQty, m.MinStockQty, m.IsAvailable, ISNULL(m.ImagePath,'') AS ImagePath, " +
                    "CAST(CASE WHEN m.StockQty <= m.MinStockQty THEN 1 ELSE 0 END AS BIT) AS LowStock, " +
                    "CAST(0 AS DECIMAL(5,2)) AS AvgRating, CAST(0 AS INT) AS ReviewCount " + filters + " ORDER BY c.Name, m.Name";
                return GetDataTable(basicSql, ps.ToArray());
            }
        }

        public static DataTable GetFeaturedItems(int topN = 4)
        {
            return GetOrSetCache($"featured:{topN}", 30, () =>
            {
                try
                {
                    return GetDataTable(
                        "SELECT TOP(@n) m.ItemID, m.Name, m.Description, m.Price, c.Name AS Category, ISNULL(m.ImagePath,'') AS ImagePath, " +
                        "CAST(ISNULL((SELECT AVG(CAST(r.Rating AS DECIMAL(5,2))) FROM Review r WHERE r.MenuItemID=m.ItemID),0) AS DECIMAL(5,2)) AS AvgRating, " +
                        "(SELECT COUNT(*) FROM Review r WHERE r.MenuItemID=m.ItemID) AS ReviewCount " +
                        "FROM MenuItems m JOIN Categories c ON m.CategoryID=c.CategoryID " +
                        "WHERE m.IsAvailable=1 AND m.StockQty>0 ORDER BY m.Price DESC", new SqlParameter("@n", topN));
                }
                catch (SqlException)
                {
                    return GetDataTable(
                        "SELECT TOP(@n) m.ItemID, m.Name, m.Description, m.Price, c.Name AS Category, ISNULL(m.ImagePath,'') AS ImagePath, " +
                        "CAST(0 AS DECIMAL(5,2)) AS AvgRating, CAST(0 AS INT) AS ReviewCount " +
                        "FROM MenuItems m JOIN Categories c ON m.CategoryID=c.CategoryID " +
                        "WHERE m.IsAvailable=1 AND m.StockQty>0 ORDER BY m.Price DESC", new SqlParameter("@n", topN));
                }
            });
        }

        // Live (never cached) stock + price lookup for one item. GetMenuItems()
        // is cached for 30s for menu browsing performance, which is fine for
        // display but not for a stock/pricing decision - this always hits
        // the database. Also used at checkout to recompute the order total
        // from the real price rather than trusting whatever price ended up
        // in the session cart (see Fmt.cs for how that could previously
        // drift, and why a price should never be trusted purely from a
        // round-trip through markup/session state).
        public static (decimal price, int stockQty, bool isAvailable) GetItemPricing(int itemId)
        {
            var dt = GetDataTable("SELECT Price, StockQty, IsAvailable FROM MenuItems WHERE ItemID=@id",
                new SqlParameter("@id", itemId));
            if (dt.Rows.Count == 0) return (0, 0, false);
            return (Convert.ToDecimal(dt.Rows[0]["Price"]), Convert.ToInt32(dt.Rows[0]["StockQty"]), Convert.ToBoolean(dt.Rows[0]["IsAvailable"]));
        }

        // \u2500\u2500 ONLINE ORDERS (guest order-ahead + registered customer) \u2500\u2500\u2500
        public static int CreateOnlineOrder(string customerName, int? customerId, string orderType,
            string deliveryAddress, string paymentMethod, decimal subtotal, decimal vat, decimal total,
            string specialInstructions = null, DateTime? scheduledFor = null)
        {
            // Every new order starts Unpaid, regardless of method. Cash/Card
            // settle at handover (unchanged). "Online Payment" used to be
            // marked Paid immediately here before a real payment gateway
            // existed - now that PayFast is wired up, it only
            // becomes Paid once PayFast actually confirms the payment
            // (see PaymentReturn.aspx / PayFastNotify.ashx).
            return Convert.ToInt32(ExecuteScalar(
                "INSERT INTO Orders (CustomerName,CustomerID,OrderType,DeliveryAddress,PaymentMethod," +
                "PaymentStatus,Subtotal,VAT,TotalAmount,Status,SpecialInstructions,ScheduledFor) " +
                "OUTPUT INSERTED.OrderID " +
                "VALUES (@cn,@cid,@ot,@da,@pm,'Unpaid',@sub,@vat,@tot,'Pending',@si,@sf)",
                new SqlParameter("@si", (object)specialInstructions ?? DBNull.Value),
                new SqlParameter("@sf", SqlDbType.DateTime) { Value = (object)scheduledFor ?? DBNull.Value },
                new SqlParameter("@cn", customerName),
                new SqlParameter("@cid", customerId.HasValue ? (object)customerId.Value : DBNull.Value),
                new SqlParameter("@ot", orderType),
                new SqlParameter("@da", (object)deliveryAddress ?? DBNull.Value),
                new SqlParameter("@pm", paymentMethod),
                new SqlParameter("@sub", subtotal),
                new SqlParameter("@vat", vat),
                new SqlParameter("@tot", total)));
        }

        // -- PAYMENT GATEWAY (PayFast) ----------------------------------
        public static DataTable GetOrderForPayment(int orderId) =>
            GetDataTable(
                "SELECT o.OrderID, o.TotalAmount, o.CustomerName, o.PaymentStatus, " +
                "ISNULL(u.Email, '') AS CustomerEmail " +
                "FROM Orders o LEFT JOIN Users u ON o.CustomerID=u.UserID " +
                "WHERE o.OrderID=@id", new SqlParameter("@id", orderId));

        public static void MarkOrderPaid(int orderId) =>
            ExecuteNonQuery("UPDATE Orders SET PaymentStatus='Paid' WHERE OrderID=@id AND PaymentStatus<>'Paid'",
                new SqlParameter("@id", orderId));

        // -- CUSTOMER NOTIFICATIONS ---------------------------------------
        public static void AddOrderNotification(int orderId, string message) =>
            ExecuteNonQuery(
                "INSERT INTO Notifications (UserID, OrderID, Message) " +
                "SELECT CustomerID, OrderID, @m FROM Orders WHERE OrderID=@id AND CustomerID IS NOT NULL",
                new SqlParameter("@m", message), new SqlParameter("@id", orderId));

        public static int GetUnreadNotificationCount(int userId) =>
            Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM Notifications WHERE UserID=@u AND IsRead=0",
                new SqlParameter("@u", userId)));

        public static DataTable GetNotifications(int userId, int topN = 5) =>
            GetDataTable(
                "SELECT TOP (@n) NotificationID, OrderID, Message, IsRead, " +
                "CONVERT(NVARCHAR,CreatedAt,103)+' '+CONVERT(NVARCHAR(5),CreatedAt,108) AS CreatedAt " +
                "FROM Notifications WHERE UserID=@u ORDER BY CreatedAt DESC, NotificationID DESC",
                new SqlParameter("@n", topN), new SqlParameter("@u", userId));

        public static void MarkNotificationsRead(int userId) =>
            ExecuteNonQuery("UPDATE Notifications SET IsRead=1 WHERE UserID=@u AND IsRead=0",
                new SqlParameter("@u", userId));

        // South African time - the cafe's clock, whatever time zone the server runs in.
        public static DateTime SouthAfricaNow()
        {
            try { return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("South Africa Standard Time")); }
            catch { return DateTime.Now; }
        }

        // -- MANAGER MAILBOX ----------------------------------------------
        // One shared inbox for all managers/owners. Posting never throws, so a
        // mailbox problem can never break a customer's order or review.
        public static void PostManagerMail(string category, string subject, string body, string relatedUrl = null)
        {
            try
            {
                if (subject != null && subject.Length > 150) subject = subject.Substring(0, 150);
                if (body != null && body.Length > 1000) body = body.Substring(0, 1000);
                ExecuteNonQuery(
                    "INSERT INTO ManagerMailbox (Category, Subject, Body, RelatedUrl) VALUES (@c,@s,@b,@u)",
                    new SqlParameter("@c", category), new SqlParameter("@s", subject),
                    new SqlParameter("@b", body), new SqlParameter("@u", (object)relatedUrl ?? DBNull.Value));
            }
            catch (Exception ex) { Logger.LogError("DatabaseHelper.PostManagerMail", ex); }
        }

        public static int GetUnreadManagerMailCount() =>
            Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM ManagerMailbox WHERE IsRead=0"));

        public static DataTable GetManagerMail(string category) =>
            GetDataTable(
                "SELECT TOP 200 MessageID, Category, Subject, Body, RelatedUrl, IsRead, " +
                "CONVERT(NVARCHAR,CreatedAt,103)+' '+CONVERT(NVARCHAR(5),CreatedAt,108) AS CreatedText " +
                "FROM ManagerMailbox WHERE (@c='' OR Category=@c) ORDER BY CreatedAt DESC, MessageID DESC",
                new SqlParameter("@c", category ?? ""));

        public static void MarkManagerMailRead(int messageId) =>
            ExecuteNonQuery("UPDATE ManagerMailbox SET IsRead=1 WHERE MessageID=@id", new SqlParameter("@id", messageId));

        public static void MarkAllManagerMailRead() =>
            ExecuteNonQuery("UPDATE ManagerMailbox SET IsRead=1 WHERE IsRead=0");

        // -- PAYMENT METHOD DISTRIBUTION (Reports) -----------------------
        public static DataTable GetPaymentMethodDistribution(DateTime from, DateTime to) =>
            GetDataTable(
                "SELECT ISNULL(PaymentMethod,'Not specified') AS Method, COUNT(*) AS OrderCount, SUM(TotalAmount) AS Revenue " +
                "FROM Orders WHERE CreatedAt >= @from AND CreatedAt < @to AND Status<>'Cancelled' " +
                "GROUP BY PaymentMethod ORDER BY OrderCount DESC",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        // -- DELIVERY PERFORMANCE (Reports) ------------------------------
        // Deliberately scoped to counts only (total/completed/outstanding).
        // Average delivery TIME would need a full status-change history
        // with a timestamp per transition; Orders only stores the latest
        // UpdatedAt, which gets overwritten on every status change, so
        // there's no real data to compute a duration from - reporting one
        // anyway would be fabricating a number, which this project avoids.
        public static DataTable GetDeliveryPerformance(DateTime from, DateTime to) =>
            GetDataTable(
                "SELECT COUNT(*) AS TotalDeliveries, " +
                "SUM(CASE WHEN Status='Delivered' THEN 1 ELSE 0 END) AS Completed, " +
                "SUM(CASE WHEN Status IN ('Pending','Preparing','Ready','OutForDelivery') THEN 1 ELSE 0 END) AS Outstanding " +
                "FROM Orders WHERE OrderType='Delivery' AND CreatedAt >= @from AND CreatedAt < @to AND Status<>'Cancelled'",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        public static void AddOnlineOrderItem(int orderId, int itemId, string itemName, int qty, decimal unitPrice)
        {
            ExecuteNonQuery(
                "INSERT INTO OrderItems (OrderID,ItemID,ItemName,Quantity,UnitPrice) VALUES (@oid,@iid,@nm,@qty,@up)",
                new SqlParameter("@oid", orderId), new SqlParameter("@iid", itemId),
                new SqlParameter("@nm", itemName), new SqlParameter("@qty", qty),
                new SqlParameter("@up", unitPrice));
            ExecuteNonQuery(
                "UPDATE MenuItems SET StockQty=StockQty-@q WHERE ItemID=@id AND StockQty>=@q",
                new SqlParameter("@q", qty), new SqlParameter("@id", itemId));
        }

        public static DataTable GetOrderStatus(int orderId) =>
            GetDataTable(
                "SELECT OrderID, CustomerName, OrderType, Status, TotalAmount, " +
                "CONVERT(NVARCHAR,CreatedAt,103)+' '+CONVERT(NVARCHAR(5),CreatedAt,108) AS OrderTime, " +
                "CASE WHEN ScheduledFor IS NULL THEN NULL ELSE CONVERT(NVARCHAR,ScheduledFor,103)+' '+CONVERT(NVARCHAR(5),ScheduledFor,108) END AS ScheduledText " +
                "FROM Orders WHERE OrderID=@id",
                new SqlParameter("@id", orderId));

        public static DataTable GetOrderItemsForOrder(int orderId) =>
            GetDataTable("SELECT ItemName, Quantity, UnitPrice, Subtotal FROM OrderItems WHERE OrderID=@id",
                new SqlParameter("@id", orderId));

        public static DataTable GetCustomerProfile(int customerId) =>
            GetDataTable("SELECT FirstName,LastName,Email,Phone,Address FROM Users WHERE UserID=@id",
                new SqlParameter("@id", customerId));

        public static void UpdateCustomerProfile(int customerId, string firstName, string lastName, string phone, string address) =>
            ExecuteNonQuery(
                "UPDATE Users SET FirstName=@fn,LastName=@ln,Phone=@ph,Address=@ad WHERE UserID=@id",
                new SqlParameter("@fn", firstName), new SqlParameter("@ln", lastName),
                new SqlParameter("@ph", (object)phone ?? DBNull.Value), new SqlParameter("@ad", (object)address ?? DBNull.Value),
                new SqlParameter("@id", customerId));

        // \u2500\u2500 CUSTOMER ORDER HISTORY \u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500
        public static DataTable GetOrdersForCustomer(int customerId) =>
            GetDataTable(
                "SELECT o.OrderID, o.OrderType, o.Status, o.TotalAmount, " +
                "CONVERT(NVARCHAR,o.CreatedAt,103)+' '+CONVERT(NVARCHAR(5),o.CreatedAt,108) + " +
                "CASE WHEN o.ScheduledFor IS NULL THEN '' ELSE ' (scheduled for '+CONVERT(NVARCHAR(5),o.ScheduledFor,103)+' '+CONVERT(NVARCHAR(5),o.ScheduledFor,108)+')' END AS OrderTime, " +
                "CASE WHEN o.Status='Pending' THEN 1 ELSE 0 END AS CanCancel, " +
                "CASE WHEN o.Status IN ('Delivered','Collected','Served') " +
                " AND EXISTS (SELECT 1 FROM OrderItems oi WHERE oi.OrderID=o.OrderID " +
                " AND NOT EXISTS (SELECT 1 FROM Review r WHERE r.OrderID=o.OrderID AND r.MenuItemID=oi.ItemID AND r.CustomerID=o.CustomerID)) " +
                " THEN 1 ELSE 0 END AS CanReview " +
                "FROM Orders o WHERE o.CustomerID=@cid ORDER BY o.CreatedAt DESC",
                new SqlParameter("@cid", customerId));

        // \u2500\u2500 KITCHEN QUEUE (web mirror of FES HeadChef view) \u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500
        // Scheduled orders only appear in the kitchen queue once they are due
        // within KitchenLeadMinutes (so tomorrow's orders don't clutter today's queue).
        public const int KitchenLeadMinutes = 60;

        public static DataTable GetKitchenQueue() =>
            GetDataTable(
                "SELECT OrderID, CustomerName, OrderType, Status, ISNULL(SpecialInstructions,'') AS SpecialInstructions, " +
                "DATEDIFF(MINUTE,CreatedAt,GETDATE()) AS MinutesAgo, " +
                "CASE WHEN ScheduledFor IS NULL THEN CAST(DATEDIFF(MINUTE,CreatedAt,GETDATE()) AS NVARCHAR(10))+' min' " +
                "ELSE 'Due '+CONVERT(NVARCHAR(5),ScheduledFor,108)+' ('+CONVERT(NVARCHAR(5),ScheduledFor,103)+')' END AS WaitingText " +
                "FROM Orders WHERE Status IN ('Pending','Preparing') " +
                "AND (ScheduledFor IS NULL OR Status='Preparing' OR ScheduledFor <= @horizon) " +
                "ORDER BY ISNULL(ScheduledFor, CreatedAt) ASC",
                new SqlParameter("@horizon", SqlDbType.DateTime) { Value = SouthAfricaNow().AddMinutes(KitchenLeadMinutes) });

        public static void AdvanceKitchenStatus(int orderId, string newStatus) =>
            ExecuteNonQuery("UPDATE Orders SET Status=@s,UpdatedAt=GETDATE() WHERE OrderID=@id",
                new SqlParameter("@s", newStatus), new SqlParameter("@id", orderId));

        // \u2500\u2500 DELIVERY QUEUE \u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500
        public static DataTable GetDeliveryQueue() =>
            GetDataTable(
                "SELECT OrderID, CustomerName, ISNULL(DeliveryAddress,'') AS DeliveryAddress, Status, TotalAmount, " +
                "CASE WHEN ScheduledFor IS NULL THEN 'ASAP' ELSE CONVERT(NVARCHAR(5),ScheduledFor,108)+' ('+CONVERT(NVARCHAR(5),ScheduledFor,103)+')' END AS DueText " +
                "FROM Orders WHERE OrderType='Delivery' AND Status IN ('Ready','OutForDelivery') ORDER BY ISNULL(ScheduledFor, CreatedAt) ASC");

        public static void AdvanceDeliveryStatus(int orderId, string newStatus) =>
            ExecuteNonQuery("UPDATE Orders SET Status=@s,UpdatedAt=GETDATE() WHERE OrderID=@id",
                new SqlParameter("@s", newStatus), new SqlParameter("@id", orderId));

        // ── COLLECTION QUEUE ──────────────────────────────────────────
        // "Collect on campus" orders never went through a status-advance
        // path anywhere - the kitchen marked them "Ready" and then nothing
        // in the site ever moved them on to "ReadyForCollection"/"Collected",
        // even though TrackOrder.aspx and the review-eligibility check both
        // already expected those statuses. That meant a collection order
        // could sit at "Ready" forever and a customer could never leave a
        // review for it. This mirrors the delivery queue for OrderType='Collection'.
        public static DataTable GetCollectionQueue() =>
            GetDataTable(
                "SELECT OrderID, CustomerName, Status, TotalAmount, " +
                "CASE WHEN ScheduledFor IS NULL THEN 'ASAP' ELSE CONVERT(NVARCHAR(5),ScheduledFor,108)+' ('+CONVERT(NVARCHAR(5),ScheduledFor,103)+')' END AS DueText " +
                "FROM Orders WHERE OrderType IN ('Collection','Takeaway') AND Status IN ('Ready','ReadyForCollection') ORDER BY ISNULL(ScheduledFor, CreatedAt) ASC");

        public static void AdvanceCollectionStatus(int orderId, string newStatus) =>
            ExecuteNonQuery("UPDATE Orders SET Status=@s,UpdatedAt=GETDATE() WHERE OrderID=@id",
                new SqlParameter("@s", newStatus), new SqlParameter("@id", orderId));

        // \u2500\u2500 MANAGER BI (reuses the same queries as the FES OwnerDashboard) \u2500
        // Revenue is recognised when an order is placed (not cancelled),
        // matching standard retail practice where "sales" means orders taken,
        // not literally cash already in the till \u2014 a cash/card order paid at
        // handover is still a real sale for reporting purposes. Only orders
        // the customer actually cancelled are excluded.
        public static decimal GetTodaySales() =>
            Convert.ToDecimal(ExecuteScalar(
                "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE CAST(CreatedAt AS DATE)=CAST(GETDATE() AS DATE) AND Status<>'Cancelled'") ?? 0);

        public static int GetTodayOrderCount() =>
            Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM Orders WHERE CAST(CreatedAt AS DATE)=CAST(GETDATE() AS DATE) AND Status<>'Cancelled'") ?? 0);

        public static int GetActiveOrderCount() =>
            Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM Orders WHERE Status NOT IN ('Served','Delivered','Collected','Cancelled')") ?? 0);

        public static DataTable GetTopSellersToday() =>
            GetDataTable(
                "SELECT TOP 5 oi.ItemName, SUM(oi.Quantity) AS Qty FROM OrderItems oi " +
                "JOIN Orders o ON oi.OrderID=o.OrderID " +
                "WHERE CAST(o.CreatedAt AS DATE)=CAST(GETDATE() AS DATE) AND o.Status<>'Cancelled' " +
                "GROUP BY oi.ItemName ORDER BY Qty DESC");

        // \u2500\u2500 LOW STOCK (public availability + manager alert reuse) \u2500\u2500\u2500\u2500\u2500
        public static DataTable GetLowStockItems() =>
            GetDataTable(
                "SELECT c.Name AS Category, m.Name, m.StockQty, m.MinStockQty " +
                "FROM MenuItems m JOIN Categories c ON m.CategoryID=c.CategoryID " +
                "WHERE m.StockQty<=m.MinStockQty AND m.IsAvailable=1 ORDER BY m.StockQty ASC");

        // \u2500\u2500 ABOUT PAGE STATS (real counts, not fabricated) \u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500
        public static int GetMenuItemCount() =>
            Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM MenuItems WHERE IsAvailable=1") ?? 0);

        public static int GetCompletedOrderCount() =>
            Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM Orders WHERE Status IN ('Served','Delivered','Collected')") ?? 0);

        // \u2500\u2500 ORDER CANCELLATION (customer-initiated, before kitchen starts) \u2500
        // Only allows cancelling an order that hasn't moved to Preparing yet.
        public static bool CancelOrder(int orderId, int customerId, string reason)
        {
            int rows = ExecuteNonQuery(
                "UPDATE Orders SET Status='Cancelled', CancellationReason=@r, UpdatedAt=GETDATE() " +
                "WHERE OrderID=@id AND CustomerID=@cid AND Status='Pending'",
                new SqlParameter("@r", (object)reason ?? DBNull.Value),
                new SqlParameter("@id", orderId),
                new SqlParameter("@cid", customerId));
            return rows > 0;
        }

        // \u2500\u2500 CANCELLATION / REFUND REPORT (Manager) \u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500
        public static DataTable GetCancellationReport() =>
            GetDataTable(
                "SELECT ISNULL(NULLIF(CancellationReason,''),'No reason given') AS Reason, " +
                "COUNT(*) AS Count, SUM(TotalAmount) AS RefundValue " +
                "FROM Orders WHERE Status='Cancelled' " +
                "GROUP BY CancellationReason ORDER BY Count DESC");

        public static int GetCancelledOrderCount() =>
            Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Orders WHERE Status='Cancelled'") ?? 0);

        // \u2500\u2500 CUSTOMER FEEDBACK (rating + comment after fulfilment) \u2500\u2500\u2500\u2500\u2500\u2500\u2500
        public static bool HasFeedback(int orderId) =>
            Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM OrderFeedback WHERE OrderID=@id", new SqlParameter("@id", orderId)) ?? 0) > 0;

        public static void SubmitFeedback(int orderId, int rating, string comment)
        {
            ExecuteNonQuery(
                "INSERT INTO OrderFeedback (OrderID, Rating, Comment) VALUES (@oid,@r,@c)",
                new SqlParameter("@oid", orderId), new SqlParameter("@r", rating),
                new SqlParameter("@c", (object)comment ?? DBNull.Value));

            // Tell the managers (their mailbox) that a new order review came in.
            try
            {
                string who = Convert.ToString(ExecuteScalar("SELECT CustomerName FROM Orders WHERE OrderID=@id",
                    new SqlParameter("@id", orderId)));
                PostManagerMail("Review",
                    "New order review: " + rating + "/5 for order #" + orderId,
                    "Customer: " + (string.IsNullOrWhiteSpace(who) ? "Cafe101 customer" : who) + "\n" +
                    "Rating: " + rating + "/5\n" +
                    "Comment: " + (string.IsNullOrWhiteSpace(comment) ? "(no comment left)" : comment),
                    "~/Account/Reports.aspx");
            }
            catch (Exception ex) { Logger.LogError("DatabaseHelper.SubmitFeedback.Mail", ex); }
        }

        public static DataTable GetFeedbackSummary() =>
            GetDataTable(
                "SELECT AVG(CAST(Rating AS DECIMAL(3,2))) AS AvgRating, COUNT(*) AS TotalReviews " +
                "FROM OrderFeedback");

        public static DataTable GetRecentFeedback(int topN = 8) =>
            GetDataTable(
                "SELECT TOP(@n) f.Rating, ISNULL(f.Comment,'') AS Comment, " +
                "CONVERT(NVARCHAR,f.CreatedAt,103) AS FeedbackDate, o.OrderID " +
                "FROM OrderFeedback f JOIN Orders o ON f.OrderID=o.OrderID " +
                "ORDER BY f.CreatedAt DESC", new SqlParameter("@n", topN));

        // -- PUBLIC SOCIAL PROOF (Home page) -----------------------------
        // Only shows genuinely high (4-5 star) reviews that actually have
        // a written comment - a 5-star row with no text isn't a quotable
        // testimonial, and this is public-facing, so nothing here is
        // invented or cherry-picked beyond "real, positive, has content".
        public static DataTable GetPublicTestimonials(int topN = 3) =>
            GetDataTable(
                "SELECT TOP(@n) f.Rating, f.Comment, " +
                "ISNULL(u.FirstName,'A Cafe101 customer') AS ReviewerName " +
                "FROM OrderFeedback f " +
                "JOIN Orders o ON f.OrderID=o.OrderID " +
                "LEFT JOIN Users u ON o.CustomerID=u.UserID " +
                "WHERE f.Rating>=4 AND LEN(ISNULL(f.Comment,''))>0 " +
                "ORDER BY f.CreatedAt DESC", new SqlParameter("@n", topN));

        // -- PERSONALISATION: reorder your usual (Customer dashboard) ----
        // Real order-history based, not a guessed/fake "recommendation
        // engine" - shows what this specific customer has actually
        // ordered before, most-frequent first.
        public static DataTable GetFrequentItemsForCustomer(int customerId, int topN = 4) =>
            GetDataTable(
                "SELECT TOP(@n) oi.ItemID, oi.ItemName, m.Price, COUNT(*) AS TimesOrdered, " +
                "m.IsAvailable, m.StockQty " +
                "FROM OrderItems oi " +
                "JOIN Orders o ON oi.OrderID=o.OrderID " +
                "JOIN MenuItems m ON oi.ItemID=m.ItemID " +
                "WHERE o.CustomerID=@cid " +
                "GROUP BY oi.ItemID, oi.ItemName, m.Price, m.IsAvailable, m.StockQty " +
                "ORDER BY TimesOrdered DESC",
                new SqlParameter("@n", topN), new SqlParameter("@cid", customerId));

        // -- ITEM REVIEWS (only customers who completed an order can review) --
        public static DataTable GetMenuItemDetails(int itemId)
        {
            // Keep item details available even if the optional Review schema is
            // missing or differs on a local database. The menu uses the same fallback.
            try
            {
                return GetDataTable(
                    "SELECT m.ItemID, m.Name, m.Description, m.Price, c.Name AS Category, " +
                    "ISNULL(m.ImagePath,'') AS ImagePath, m.IsAvailable, m.StockQty, " +
                    "CAST(ISNULL((SELECT AVG(CAST(r.Rating AS DECIMAL(5,2))) FROM Review r WHERE r.MenuItemID=m.ItemID),0) AS DECIMAL(5,2)) AS AvgRating, " +
                    "(SELECT COUNT(*) FROM Review r WHERE r.MenuItemID=m.ItemID) AS ReviewCount " +
                    "FROM MenuItems m JOIN Categories c ON m.CategoryID=c.CategoryID WHERE m.ItemID=@id",
                    new SqlParameter("@id", itemId));
            }
            catch (SqlException)
            {
                return GetDataTable(
                    "SELECT m.ItemID, m.Name, m.Description, m.Price, c.Name AS Category, " +
                    "ISNULL(m.ImagePath,'') AS ImagePath, m.IsAvailable, m.StockQty, " +
                    "CAST(0 AS DECIMAL(5,2)) AS AvgRating, CAST(0 AS INT) AS ReviewCount " +
                    "FROM MenuItems m JOIN Categories c ON m.CategoryID=c.CategoryID WHERE m.ItemID=@id",
                    new SqlParameter("@id", itemId));
            }
        }

        public static DataTable GetReviewsForMenuItem(int itemId)
        {
            try
            {
                return GetDataTable(
                    "SELECT r.Rating, ISNULL(r.Comment,'') AS Comment, r.ReviewDate, " +
                    "ISNULL(u.FirstName,'Cafe101 customer') AS ReviewerName " +
                    "FROM Review r LEFT JOIN Users u ON r.CustomerID=u.UserID " +
                    "WHERE r.MenuItemID=@id ORDER BY r.ReviewDate DESC",
                    new SqlParameter("@id", itemId));
            }
            catch (SqlException)
            {
                // Return an empty, correctly shaped result so a review-query issue
                // cannot prevent the photo, name, price and description from showing.
                var empty = new DataTable();
                empty.Columns.Add("Rating", typeof(int));
                empty.Columns.Add("Comment", typeof(string));
                empty.Columns.Add("ReviewDate", typeof(DateTime));
                empty.Columns.Add("ReviewerName", typeof(string));
                return empty;
            }
        }

        public static DataTable GetReviewableItemsForOrder(int customerId, int orderId) =>
            GetDataTable(
                "SELECT DISTINCT m.ItemID, m.Name, m.Description, m.Price, ISNULL(m.ImagePath,'') AS ImagePath " +
                "FROM Orders o JOIN OrderItems oi ON oi.OrderID=o.OrderID " +
                "JOIN MenuItems m ON m.ItemID=oi.ItemID " +
                "WHERE o.OrderID=@oid AND o.CustomerID=@cid AND o.Status IN ('Delivered','Collected','Served') " +
                "AND NOT EXISTS (SELECT 1 FROM Review r WHERE r.OrderID=o.OrderID AND r.MenuItemID=oi.ItemID AND r.CustomerID=o.CustomerID) " +
                "ORDER BY m.Name",
                new SqlParameter("@oid", orderId), new SqlParameter("@cid", customerId));

        public static DataTable GetEligibleReviewOrders(int customerId, int itemId) =>
            GetDataTable(
                "SELECT o.OrderID, CONVERT(NVARCHAR,o.CreatedAt,103) AS OrderDate " +
                "FROM Orders o JOIN OrderItems oi ON oi.OrderID=o.OrderID " +
                "WHERE o.CustomerID=@cid AND oi.ItemID=@itemId " +
                "AND o.Status IN ('Delivered','Collected','Served') " +
                "AND NOT EXISTS (SELECT 1 FROM Review r WHERE r.OrderID=o.OrderID " +
                "AND r.MenuItemID=oi.ItemID AND r.CustomerID=o.CustomerID) " +
                "GROUP BY o.OrderID,o.CreatedAt ORDER BY o.CreatedAt DESC",
                new SqlParameter("@cid", customerId), new SqlParameter("@itemId", itemId));

        public static bool CanCustomerReviewItem(int customerId, int orderId, int itemId) =>
            Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM Orders o JOIN OrderItems oi ON oi.OrderID=o.OrderID " +
                "WHERE o.OrderID=@oid AND o.CustomerID=@cid AND oi.ItemID=@itemId " +
                "AND o.Status IN ('Delivered','Collected','Served') " +
                "AND NOT EXISTS (SELECT 1 FROM Review r WHERE r.OrderID=o.OrderID " +
                "AND r.MenuItemID=oi.ItemID AND r.CustomerID=o.CustomerID)",
                new SqlParameter("@oid", orderId), new SqlParameter("@cid", customerId),
                new SqlParameter("@itemId", itemId)) ?? 0) > 0;

        public static void SubmitMenuItemReview(int customerId, int orderId, int itemId, int rating, string comment)
        {
            if (rating < 1 || rating > 5) throw new ArgumentOutOfRangeException(nameof(rating));
            if (!CanCustomerReviewItem(customerId, orderId, itemId))
                throw new InvalidOperationException("A review can only be submitted for an item in a completed order, once per order.");
            ExecuteNonQuery(
                "INSERT INTO Review (CustomerID,OrderID,MenuItemID,Rating,Comment,ReviewDate) " +
                "VALUES (@cid,@oid,@itemId,@rating,@comment,GETDATE())",
                new SqlParameter("@cid", customerId), new SqlParameter("@oid", orderId),
                new SqlParameter("@itemId", itemId), new SqlParameter("@rating", rating),
                new SqlParameter("@comment", (object)comment ?? DBNull.Value));
            InvalidateMenuCache();

            // Tell the managers (their mailbox) that a new item review came in.
            try
            {
                string itemName = Convert.ToString(ExecuteScalar("SELECT Name FROM MenuItems WHERE ItemID=@i",
                    new SqlParameter("@i", itemId)));
                string who = Convert.ToString(ExecuteScalar("SELECT FirstName FROM Users WHERE UserID=@u",
                    new SqlParameter("@u", customerId)));
                PostManagerMail("Review",
                    "New review: " + itemName + " - " + rating + "/5",
                    "Customer: " + (string.IsNullOrWhiteSpace(who) ? "Cafe101 customer" : who) + "\n" +
                    "Item: " + itemName + " (order #" + orderId + ")\n" +
                    "Rating: " + rating + "/5\n" +
                    "Comment: " + (string.IsNullOrWhiteSpace(comment) ? "(no comment left)" : comment),
                    "~/ItemDetails.aspx?id=" + itemId);
            }
            catch (Exception ex) { Logger.LogError("DatabaseHelper.SubmitMenuItemReview.Mail", ex); }
        }

        // -- MENU MANAGEMENT (Manager CRUD) ------------------------------
        public static DataTable GetAllMenuItemsForManager() =>
            GetDataTable(
                "SELECT m.ItemID, m.Name, m.Description, m.Price, m.CategoryID, c.Name AS Category, " +
                "m.StockQty, m.MinStockQty, m.IsAvailable " +
                "FROM MenuItems m JOIN Categories c ON m.CategoryID=c.CategoryID " +
                "ORDER BY c.Name, m.Name");

        public static int AddMenuItem(string name, string description, decimal price, int categoryId,
            int stockQty, int minStockQty, bool isAvailable) =>
            Convert.ToInt32(ExecuteScalar(
                "INSERT INTO MenuItems (Name,Description,Price,CategoryID,StockQty,MinStockQty,IsAvailable) " +
                "OUTPUT INSERTED.ItemID VALUES (@n,@d,@p,@c,@s,@ms,@a)",
                new SqlParameter("@n", name), new SqlParameter("@d", (object)description ?? DBNull.Value),
                new SqlParameter("@p", price), new SqlParameter("@c", categoryId),
                new SqlParameter("@s", stockQty), new SqlParameter("@ms", minStockQty),
                new SqlParameter("@a", isAvailable)));

        public static void UpdateMenuItem(int itemId, string name, string description, decimal price,
            int categoryId, int stockQty, int minStockQty, bool isAvailable) =>
            ExecuteNonQuery(
                "UPDATE MenuItems SET Name=@n, Description=@d, Price=@p, CategoryID=@c, " +
                "StockQty=@s, MinStockQty=@ms, IsAvailable=@a WHERE ItemID=@id",
                new SqlParameter("@n", name), new SqlParameter("@d", (object)description ?? DBNull.Value),
                new SqlParameter("@p", price), new SqlParameter("@c", categoryId),
                new SqlParameter("@s", stockQty), new SqlParameter("@ms", minStockQty),
                new SqlParameter("@a", isAvailable), new SqlParameter("@id", itemId));

        // Hard-deletes only if the item has no order history (FK-safe).
        // Returns false (instead of throwing) when the item can't be
        // deleted, so the manager gets a clear "mark unavailable instead"
        // message rather than a raw SQL error.
        public static bool DeleteMenuItem(int itemId)
        {
            try
            {
                ExecuteNonQuery("DELETE FROM MenuItems WHERE ItemID=@id", new SqlParameter("@id", itemId));
                return true;
            }
            catch (SqlException)
            {
                return false;
            }
        }

        public static void SetMenuItemAvailability(int itemId, bool isAvailable) =>
            ExecuteNonQuery("UPDATE MenuItems SET IsAvailable=@a WHERE ItemID=@id",
                new SqlParameter("@a", isAvailable), new SqlParameter("@id", itemId));

        // -- REPORTS (Manager) - all take an explicit date range so the ------
        // -- page can offer Today / 7 Days / 30 Days / Custom -----------------
        public static DataTable GetPeakHours(DateTime from, DateTime to) =>
            GetDataTable(
                "SELECT DATEPART(HOUR, CreatedAt) AS HourOfDay, COUNT(*) AS OrderCount " +
                "FROM Orders WHERE CreatedAt >= @from AND CreatedAt < @to AND Status<>'Cancelled' " +
                "GROUP BY DATEPART(HOUR, CreatedAt) ORDER BY HourOfDay",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        // Online = placed through the website (has a CustomerID, which only
        // the website's checkout ever sets). In-person = taken at the
        // counter through the FES, which never links a CustomerID.
        public static DataTable GetOnlineVsInPerson(DateTime from, DateTime to) =>
            GetDataTable(
                "SELECT CASE WHEN CustomerID IS NOT NULL THEN 'Online' ELSE 'In-person' END AS Channel, " +
                "COUNT(*) AS OrderCount, SUM(TotalAmount) AS Revenue " +
                "FROM Orders WHERE CreatedAt >= @from AND CreatedAt < @to AND Status<>'Cancelled' " +
                "GROUP BY CASE WHEN CustomerID IS NOT NULL THEN 'Online' ELSE 'In-person' END",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        // Daily revenue split by channel, for the Sales Trend line chart.
        // Every day in the range is present (LEFT JOIN a generated date
        // spine) even with zero orders, so the line doesn't jump oddly
        // across gaps - a real day with no sales is a flat zero, not a gap.
        public static DataTable GetSalesTrendByDay(DateTime from, DateTime to) =>
            GetDataTable(
                "WITH DateSpine AS ( " +
                "  SELECT CAST(@from AS DATE) AS D " +
                "  UNION ALL SELECT DATEADD(DAY,1,D) FROM DateSpine WHERE D < CAST(DATEADD(DAY,-1,@to) AS DATE) " +
                ") " +
                "SELECT ds.D AS OrderDate, " +
                "  ISNULL(SUM(CASE WHEN o.CustomerID IS NOT NULL THEN o.TotalAmount END),0) AS OnlineRevenue, " +
                "  ISNULL(SUM(CASE WHEN o.CustomerID IS NULL THEN o.TotalAmount END),0) AS InPersonRevenue " +
                "FROM DateSpine ds " +
                "LEFT JOIN Orders o ON CAST(o.CreatedAt AS DATE) = ds.D AND o.Status<>'Cancelled' " +
                "GROUP BY ds.D ORDER BY ds.D OPTION (MAXRECURSION 366)",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        // Revenue by menu category - the honest equivalent of a "customer
        // segments" breakdown for a single campus cafe, which has no real
        // customer-type data to segment by.
        public static DataTable GetRevenueByCategory(DateTime from, DateTime to) =>
            GetDataTable(
                "SELECT c.Name AS Category, SUM(oi.Subtotal) AS Revenue " +
                "FROM OrderItems oi " +
                "JOIN Orders o ON oi.OrderID=o.OrderID " +
                "JOIN MenuItems m ON oi.ItemID=m.ItemID " +
                "JOIN Categories c ON m.CategoryID=c.CategoryID " +
                "WHERE o.CreatedAt >= @from AND o.CreatedAt < @to AND o.Status<>'Cancelled' " +
                "GROUP BY c.Name ORDER BY Revenue DESC",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        public static decimal GetAverageOrderValue(DateTime from, DateTime to) =>
            Convert.ToDecimal(ExecuteScalar(
                "SELECT ISNULL(AVG(TotalAmount),0) FROM Orders WHERE CreatedAt >= @from AND CreatedAt < @to AND Status<>'Cancelled'",
                new SqlParameter("@from", from), new SqlParameter("@to", to)) ?? 0);

        public static decimal GetRevenueForRange(DateTime from, DateTime to) =>
            Convert.ToDecimal(ExecuteScalar(
                "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE CreatedAt >= @from AND CreatedAt < @to AND Status<>'Cancelled'",
                new SqlParameter("@from", from), new SqlParameter("@to", to)) ?? 0);

        public static int GetOrderCountForRange(DateTime from, DateTime to) =>
            Convert.ToInt32(ExecuteScalar(
                "SELECT COUNT(*) FROM Orders WHERE CreatedAt >= @from AND CreatedAt < @to AND Status<>'Cancelled'",
                new SqlParameter("@from", from), new SqlParameter("@to", to)) ?? 0);

        public static DataTable GetTopSellersForRange(DateTime from, DateTime to, int topN = 5) =>
            GetDataTable(
                "SELECT TOP(@n) oi.ItemName, SUM(oi.Quantity) AS Qty, SUM(oi.Subtotal) AS Revenue " +
                "FROM OrderItems oi JOIN Orders o ON oi.OrderID=o.OrderID " +
                "WHERE o.CreatedAt >= @from AND o.CreatedAt < @to AND o.Status<>'Cancelled' " +
                "GROUP BY oi.ItemName ORDER BY Qty DESC",
                new SqlParameter("@n", topN), new SqlParameter("@from", from), new SqlParameter("@to", to));

        // -- EMPLOYEE MANAGEMENT (Manager CRUD on the Users table) -----------
        public static DataTable GetAllEmployees() =>
            GetDataTable(
                "SELECT UserID, FirstName, LastName, Email, Phone, Role, IsActive " +
                "FROM Users ORDER BY IsActive DESC, Role, FirstName");

        public static int AddEmployee(string firstName, string lastName, string email, string phone,
            string role, string password) =>
            Convert.ToInt32(ExecuteScalar(
                "INSERT INTO Users (FirstName,LastName,Email,Phone,Role,PasswordHash,IsActive) " +
                "OUTPUT INSERTED.UserID VALUES (@fn,@ln,@e,@ph,@r,@pw,1)",
                new SqlParameter("@fn", firstName), new SqlParameter("@ln", lastName),
                new SqlParameter("@e", email), new SqlParameter("@ph", (object)phone ?? DBNull.Value),
                new SqlParameter("@r", role), new SqlParameter("@pw", HashPassword(password))));

        public static void UpdateEmployee(int userId, string firstName, string lastName, string email,
            string phone, string role) =>
            ExecuteNonQuery(
                "UPDATE Users SET FirstName=@fn, LastName=@ln, Email=@e, Phone=@ph, Role=@r WHERE UserID=@id",
                new SqlParameter("@fn", firstName), new SqlParameter("@ln", lastName),
                new SqlParameter("@e", email), new SqlParameter("@ph", (object)phone ?? DBNull.Value),
                new SqlParameter("@r", role), new SqlParameter("@id", userId));

        public static void SetEmployeeActive(int userId, bool isActive) =>
            ExecuteNonQuery("UPDATE Users SET IsActive=@a WHERE UserID=@id",
                new SqlParameter("@a", isActive), new SqlParameter("@id", userId));

        public static bool EmployeeEmailInUse(string email, int? excludeUserId = null)
        {
            string sql = "SELECT COUNT(*) FROM Users WHERE Email=@e";
            if (excludeUserId.HasValue) sql += " AND UserID<>@id";
            var ps = new System.Collections.Generic.List<SqlParameter> { new SqlParameter("@e", email) };
            if (excludeUserId.HasValue) ps.Add(new SqlParameter("@id", excludeUserId.Value));
            return Convert.ToInt32(ExecuteScalar(sql, ps.ToArray())) > 0;
        }
    }
}