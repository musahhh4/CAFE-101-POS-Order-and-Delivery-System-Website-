using System;
using System.Globalization;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class ManagerDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;
            // Welcome page + monitoring only - orders themselves are run from the FES.
            LoadWelcome();
            LoadDashboard();
            LoadLockedDeliveries();
            LoadUnreadMail();
            LoadRecentReviews();
        }

        // "Good morning, Lungisani" + today's date (South African time)
        void LoadWelcome()
        {
            try
            {
                DateTime now = DatabaseHelper.SouthAfricaNow();
                string part = now.Hour < 12 ? "Good morning" : (now.Hour < 17 ? "Good afternoon" : "Good evening");
                string full = (Session["FullName"] as string ?? "").Trim();
                string first = full.Length == 0 ? "" : full.Split(' ')[0];
                lblGreeting.Text = Server.HtmlEncode(first.Length == 0 ? part : part + ", " + first);
                lblToday.Text = now.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.ManagerDashboard.LoadWelcome", ex);
                lblGreeting.Text = "Welcome back";
            }
        }

        // Unread mailbox messages: banner in the welcome area + badge on the Mailbox tile
        void LoadUnreadMail()
        {
            try
            {
                int unread = DatabaseHelper.GetUnreadManagerMailCount();
                if (unread > 0)
                {
                    lblMailAlertCount.Text = unread.ToString();
                    pnlMailAlert.Visible = true;
                    lblMailBadge.Text = unread.ToString();
                    lblMailBadge.Visible = true;
                }
            }
            catch (Exception ex) { Logger.LogError("Account.ManagerDashboard.LoadUnreadMail", ex); }
        }

        // The 5 newest reviews (service ratings + item reviews)
        void LoadRecentReviews()
        {
            try
            {
                var reviews = ReportsData.GetRecentFeedback(5);
                rptRecentReviews.DataSource = reviews;
                rptRecentReviews.DataBind();
                lblNoReviews.Visible = reviews.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.ManagerDashboard.LoadRecentReviews", ex);
                lblNoReviews.Visible = true;
            }
        }

        protected string Stars(object rating)
        {
            int n;
            if (rating == null || rating == DBNull.Value || !int.TryParse(Convert.ToString(rating), out n)) return "";
            n = Math.Max(0, Math.Min(5, n));
            return new string('\u2605', n) + new string('\u2606', 5 - n);
        }

        // Locked delivery orders (wrong delivery code entered too many times) - own try/catch so
        // a problem here can never break the rest of the dashboard.
        void LoadLockedDeliveries()
        {
            try
            {
                int locked = DeliveryOtp.GetLockedCount();
                if (locked > 0)
                {
                    lblLockedBadge.Text = locked.ToString();
                    lblLockedBadge.Visible = true;
                    lblLockedCount.Text = locked.ToString();
                    pnlLocked.Visible = true;
                }
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.LoadLockedDeliveries", ex); }
        }

        void LoadDashboard()
        {
            try
            {
                lblSales.Text = DatabaseHelper.GetTodaySales().ToString("0.00");
                lblOrders.Text = DatabaseHelper.GetTodayOrderCount().ToString();
                lblActive.Text = DatabaseHelper.GetActiveOrderCount().ToString();

                var lowStock = DatabaseHelper.GetLowStockItems();
                lblLowStockCount.Text = lowStock.Rows.Count.ToString();
                rptLowStock.DataSource = lowStock;
                rptLowStock.DataBind();
                lblNoLowStock.Visible = lowStock.Rows.Count == 0;

                var top = DatabaseHelper.GetTopSellersToday();
                rptTopSellers.DataSource = top;
                rptTopSellers.DataBind();
                lblNoSales.Visible = top.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.aspx.cs", ex);
                lblSales.Text = "\u2014"; lblOrders.Text = "\u2014"; lblActive.Text = "\u2014"; lblLowStockCount.Text = "\u2014";
            }
        }
    }
}