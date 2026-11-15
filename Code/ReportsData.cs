using System;
using System.Data;
using System.Data.SqlClient;

namespace Cafe101Website.Code
{
    // All queries used by Account/Reports.aspx live here so the KPI cards,
    // the charts and the Pending list are all built from the SAME rules.
    // DatabaseHelper.cs is left untouched (other pages still use it).
    public static class ReportsData
    {
        // ── THE THREE RULES (change them here and the whole page follows) ──

        // 1) Which orders count as sales: everything except cancelled orders
        //    (paid or unpaid - cash orders are often still 'Unpaid' when served).
        public const string CountedOrders = "o.Status <> 'Cancelled'";

        // 2) Online = placed on the website by a logged-in customer
        //    (has a CustomerID and no cashier). Everything else = in-person.
        public const string OnlineCondition = "(o.CashierID IS NULL AND o.CustomerID IS NOT NULL)";

        // 3) Which statuses the "Pending orders" button lists.
        public const string PendingStatuses = "'Pending','Preparing'";

        // ── KPI SUMMARY (one query -> Revenue, Orders, Average, Online/In-person) ──
        public class SalesSummary
        {
            public decimal Revenue;
            public int Orders;
            public int OnlineOrders;
            public decimal OnlineRevenue;

            public int InPersonOrders { get { return Orders - OnlineOrders; } }
            public decimal InPersonRevenue { get { return Revenue - OnlineRevenue; } }
            public decimal AverageOrder { get { return Orders == 0 ? 0m : Math.Round(Revenue / Orders, 2); } }
        }

        public static SalesSummary GetSalesSummary(DateTime from, DateTime to)
        {
            var dt = DatabaseHelper.GetDataTable(
                "SELECT COUNT(*) AS Orders, " +
                "ISNULL(SUM(o.TotalAmount),0) AS Revenue, " +
                "ISNULL(SUM(CASE WHEN " + OnlineCondition + " THEN 1 ELSE 0 END),0) AS OnlineOrders, " +
                "ISNULL(SUM(CASE WHEN " + OnlineCondition + " THEN o.TotalAmount ELSE 0 END),0) AS OnlineRevenue " +
                "FROM Orders o WHERE o.CreatedAt >= @from AND o.CreatedAt < @to AND " + CountedOrders,
                new SqlParameter("@from", from), new SqlParameter("@to", to));

            var r = dt.Rows[0];
            return new SalesSummary
            {
                Orders = Convert.ToInt32(r["Orders"]),
                Revenue = Convert.ToDecimal(r["Revenue"]),
                OnlineOrders = Convert.ToInt32(r["OnlineOrders"]),
                OnlineRevenue = Convert.ToDecimal(r["OnlineRevenue"])
            };
        }

        // ── SALES TREND ──
        // Daily buckets (every day present, zero-filled) for multi-day periods.
        public static DataTable GetSalesTrendByDay(DateTime from, DateTime to) =>
            DatabaseHelper.GetDataTable(
                "WITH DateSpine AS ( " +
                "  SELECT CAST(@from AS DATE) AS D " +
                "  UNION ALL SELECT DATEADD(DAY,1,D) FROM DateSpine WHERE D < CAST(DATEADD(DAY,-1,@to) AS DATE) " +
                ") " +
                "SELECT ds.D AS Bucket, " +
                "  ISNULL(SUM(CASE WHEN " + OnlineCondition + " THEN o.TotalAmount ELSE 0 END),0) AS OnlineRevenue, " +
                "  ISNULL(SUM(CASE WHEN " + OnlineCondition + " THEN 0 ELSE o.TotalAmount END),0) AS InPersonRevenue " +
                "FROM DateSpine ds " +
                "LEFT JOIN Orders o ON CAST(o.CreatedAt AS DATE) = ds.D AND " + CountedOrders + " " +
                "GROUP BY ds.D ORDER BY ds.D OPTION (MAXRECURSION 366)",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        // Hourly buckets (00:00-23:00) used when the period is a single day ("Today"),
        // because one daily point can't draw a line.
        public static DataTable GetSalesTrendByHour(DateTime from, DateTime to) =>
            DatabaseHelper.GetDataTable(
                "WITH H AS ( SELECT 0 AS N UNION ALL SELECT N+1 FROM H WHERE N < 23 ) " +
                "SELECT DATEADD(HOUR, H.N, CAST(CAST(@from AS DATE) AS DATETIME)) AS Bucket, " +
                "  ISNULL(SUM(CASE WHEN " + OnlineCondition + " THEN o.TotalAmount ELSE 0 END),0) AS OnlineRevenue, " +
                "  ISNULL(SUM(CASE WHEN " + OnlineCondition + " THEN 0 ELSE o.TotalAmount END),0) AS InPersonRevenue " +
                "FROM H " +
                "LEFT JOIN Orders o ON o.CreatedAt >= @from AND o.CreatedAt < @to " +
                "  AND DATEPART(HOUR, o.CreatedAt) = H.N AND " + CountedOrders + " " +
                "GROUP BY H.N ORDER BY H.N",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        // ── PENDING ORDERS (the button) - not limited to the time period ──
        public static DataTable GetPendingOrders() =>
            DatabaseHelper.GetDataTable(
                "SELECT o.OrderID, o.CustomerName, o.OrderType, o.Status, " +
                "ISNULL(o.PaymentMethod,'-') AS PaymentMethod, o.PaymentStatus, o.TotalAmount, " +
                "CASE WHEN " + OnlineCondition + " THEN 'Online' ELSE 'In-person' END AS Channel, " +
                "CONVERT(NVARCHAR(16), o.CreatedAt, 120) AS Placed, " +
                "DATEDIFF(MINUTE, o.CreatedAt, GETDATE()) AS MinutesAgo " +
                "FROM Orders o WHERE o.Status IN (" + PendingStatuses + ") " +
                "ORDER BY o.CreatedAt ASC");

        // ── DELIVERY (ISNULL fixes a crash when there are no delivery orders:
        //    SUM() over zero rows is NULL and Convert.ToInt32(NULL) throws) ──
        public static DataTable GetDeliveryPerformance(DateTime from, DateTime to) =>
            DatabaseHelper.GetDataTable(
                "SELECT COUNT(*) AS TotalDeliveries, " +
                "ISNULL(SUM(CASE WHEN Status='Delivered' THEN 1 ELSE 0 END),0) AS Completed, " +
                "ISNULL(SUM(CASE WHEN Status IN ('Pending','Preparing','Ready','OutForDelivery') THEN 1 ELSE 0 END),0) AS Outstanding " +
                "FROM Orders WHERE OrderType='Delivery' AND CreatedAt >= @from AND CreatedAt < @to AND Status<>'Cancelled'",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        // ── DELIVERY TIMES + PER-DRIVER PERFORMANCE (needs Database/add_delivery_tracking.sql) ──
        // "Total" = order placed -> delivered. "On the road" = driver took it -> delivered.
        public static DataTable GetDeliveryTimes(DateTime from, DateTime to) =>
            DatabaseHelper.GetDataTable(
                "SELECT AVG(CAST(DATEDIFF(MINUTE, CreatedAt, DeliveredAt) AS FLOAT)) AS AvgTotalMinutes, " +
                "AVG(CAST(DATEDIFF(MINUTE, DispatchedAt, DeliveredAt) AS FLOAT)) AS AvgOnRoadMinutes " +
                "FROM Orders WHERE OrderType='Delivery' AND Status='Delivered' AND DeliveredAt IS NOT NULL " +
                "AND DeliveredAt >= @from AND DeliveredAt < @to",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        public static DataTable GetDeliveryByStaff(DateTime from, DateTime to) =>
            DatabaseHelper.GetDataTable(
                "SELECT u.UserID, u.FirstName + ' ' + u.LastName AS DriverName, COUNT(*) AS Delivered, " +
                "AVG(CAST(DATEDIFF(MINUTE, o.DispatchedAt, o.DeliveredAt) AS FLOAT)) AS AvgOnRoadMinutes, " +
                "AVG(CAST(DATEDIFF(MINUTE, o.CreatedAt, o.DeliveredAt) AS FLOAT)) AS AvgTotalMinutes, " +
                "(SELECT AVG(CAST(f.DeliveryRating AS FLOAT)) FROM ServiceRating f JOIN Orders o2 ON o2.OrderID=f.OrderID " +
                "  WHERE o2.DeliveryStaffID=u.UserID AND o2.OrderType='Delivery' AND o2.DeliveredAt >= @from AND o2.DeliveredAt < @to AND f.DeliveryRating IS NOT NULL) AS AvgRating, " +
                "(SELECT COUNT(*) FROM ServiceRating f JOIN Orders o2 ON o2.OrderID=f.OrderID " +
                "  WHERE o2.DeliveryStaffID=u.UserID AND o2.OrderType='Delivery' AND o2.DeliveredAt >= @from AND o2.DeliveredAt < @to AND f.DeliveryRating IS NOT NULL) AS RatingCount " +
                "FROM Orders o JOIN Users u ON u.UserID = o.DeliveryStaffID " +
                "WHERE o.OrderType='Delivery' AND o.Status='Delivered' AND o.DeliveredAt >= @from AND o.DeliveredAt < @to " +
                "GROUP BY u.UserID, u.FirstName, u.LastName ORDER BY COUNT(*) DESC",
                new SqlParameter("@from", from), new SqlParameter("@to", to));

        // ── FEEDBACK: order/service ratings AND item reviews, newest first ──
        // The manager's "Customer reviews" table used to read ServiceRating only, so the per-item
        // reviews customers write on the item pages (Review table) never showed up. Both are
        // combined here. If the Review table can't be read, it falls back to service ratings only.
        public static DataTable GetRecentFeedback(int topN = 8)
        {
            try
            {
                string itemCol = ReviewItemColumn();
                if (itemCol != null)
                {
                    return DatabaseHelper.GetDataTable(
                        "SELECT TOP(@n) x.Rating, x.Comment, x.About, CONVERT(NVARCHAR(10), x.Created, 103) AS FeedbackDate " +
                        "FROM (" +
                        "  SELECT f.Rating AS Rating, ISNULL(f.Comment,'') AS Comment, N'Service' AS About, f.CreatedAt AS Created " +
                        "  FROM ServiceRating f " +
                        "  UNION ALL " +
                        "  SELECT r.Rating, ISNULL(r.Comment,''), N'Item: ' + ISNULL(m.Name, N'Menu item'), r.ReviewDate " +
                        "  FROM Review r LEFT JOIN MenuItems m ON m.ItemID = r." + itemCol +
                        ") x ORDER BY x.Created DESC",
                        new SqlParameter("@n", topN));
                }
            }
            catch (Exception ex) { Logger.LogError("ReportsData.GetRecentFeedback (with item reviews)", ex); }

            return ServiceOnlyFeedback(topN);
        }

        // Average + count across service ratings and item reviews (all-time).
        public static DataTable GetFeedbackSummaryAll()
        {
            try
            {
                if (ReviewItemColumn() != null)
                {
                    return DatabaseHelper.GetDataTable(
                        "SELECT AVG(CAST(x.Rating AS DECIMAL(5,2))) AS AvgRating, COUNT(*) AS TotalReviews " +
                        "FROM (SELECT Rating FROM ServiceRating UNION ALL SELECT Rating FROM Review) x");
                }
            }
            catch (Exception ex) { Logger.LogError("ReportsData.GetFeedbackSummaryAll", ex); }

            return DatabaseHelper.GetFeedbackSummary();
        }

        // The project has used both ItemID and MenuItemID as the Review table's item column.
        static string ReviewItemColumn()
        {
            var dt = DatabaseHelper.GetDataTable(
                "SELECT CASE WHEN COL_LENGTH('dbo.Review','MenuItemID') IS NOT NULL THEN 'MenuItemID' " +
                "WHEN COL_LENGTH('dbo.Review','ItemID') IS NOT NULL THEN 'ItemID' ELSE NULL END AS Col");
            if (dt.Rows.Count == 0 || dt.Rows[0][0] == DBNull.Value) return null;
            return Convert.ToString(dt.Rows[0][0]);
        }

        static DataTable ServiceOnlyFeedback(int topN)
        {
            try
            {
                return DatabaseHelper.GetDataTable(
                    "SELECT TOP(@n) f.Rating, ISNULL(f.Comment,'') AS Comment, N'Service' AS About, " +
                    "CONVERT(NVARCHAR(10), f.CreatedAt, 103) AS FeedbackDate " +
                    "FROM ServiceRating f ORDER BY f.CreatedAt DESC",
                    new SqlParameter("@n", topN));
            }
            catch (SqlException)
            {
                return DatabaseHelper.GetDataTable(
                    "SELECT TOP(@n) Rating, ISNULL(Comment,'') AS Comment, N'Service' AS About, '' AS FeedbackDate FROM ServiceRating",
                    new SqlParameter("@n", topN));
            }
        }
    }
}