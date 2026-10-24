using System;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class ManagerDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;
            // Must rebind every request \u2014 see the note in Menu.aspx.cs for why
            // this can't be guarded by !IsPostBack (breaks the Advance buttons).
            LoadDashboard();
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

            BindKitchenQueue();
            BindDeliveryQueue();
            BindCollectionQueue();
        }

        void BindKitchenQueue()
        {
            try
            {
                var dt = DatabaseHelper.GetKitchenQueue();
                rptKitchen.DataSource = dt;
                rptKitchen.DataBind();
                lblKitchenEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.aspx.cs", ex);
                lblKitchenEmpty.Visible = true;
                lblKitchenEmpty.Text = "The kitchen queue is temporarily unavailable.";
            }
        }

        void BindDeliveryQueue()
        {
            try
            {
                var dt = DatabaseHelper.GetDeliveryQueue();
                rptDelivery.DataSource = dt;
                rptDelivery.DataBind();
                lblDeliveryEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.aspx.cs", ex);
                lblDeliveryEmpty.Visible = true;
                lblDeliveryEmpty.Text = "The delivery queue is temporarily unavailable.";
            }
        }

        void BindCollectionQueue()
        {
            try
            {
                var dt = DatabaseHelper.GetCollectionQueue();
                rptCollection.DataSource = dt;
                rptCollection.DataBind();
                lblCollectionEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.aspx.cs", ex);
                lblCollectionEmpty.Visible = true;
                lblCollectionEmpty.Text = "The collection queue is temporarily unavailable.";
            }
        }

        protected void rptKitchen_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Advance") return;
            var parts = e.CommandArgument.ToString().Split('|');
            int orderId = int.Parse(parts[0]);
            string next = parts[1] == "Pending" ? "Preparing" : "Ready";
            try
            {
                DatabaseHelper.AdvanceKitchenStatus(orderId, next);
                NotifyCustomer(orderId, next);
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.aspx.cs", ex); }
            LoadDashboard();
        }

        protected void rptDelivery_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Advance") return;
            var parts = e.CommandArgument.ToString().Split('|');
            int orderId = int.Parse(parts[0]);
            string next = parts[1] == "Ready" ? "OutForDelivery" : "Delivered";
            try
            {
                DatabaseHelper.AdvanceDeliveryStatus(orderId, next);
                NotifyCustomer(orderId, next);
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.aspx.cs", ex); }
            LoadDashboard();
        }

        protected void rptCollection_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Advance") return;
            var parts = e.CommandArgument.ToString().Split('|');
            int orderId = int.Parse(parts[0]);
            string next = parts[1] == "Ready" ? "ReadyForCollection" : "Collected";
            try
            {
                DatabaseHelper.AdvanceCollectionStatus(orderId, next);
                NotifyCustomer(orderId, next);
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.aspx.cs", ex); }
            LoadDashboard();
        }

        // Best-effort order-status email. Never allowed to fail the
        // actual status update above - a broken SMTP config shouldn't stop
        // staff from running the kitchen/delivery queue, so any failure
        // here is just logged, not surfaced to the person clicking Advance.
        static void NotifyCustomer(int orderId, string newStatus)
        {
            try
            {
                var order = DatabaseHelper.GetOrderForPayment(orderId);
                if (order.Rows.Count == 0) return;
                string email = order.Rows[0]["CustomerEmail"].ToString();
                string name = order.Rows[0]["CustomerName"].ToString();
                if (string.IsNullOrWhiteSpace(email)) return;

                string friendly = FriendlyStatus(newStatus);
                Cafe101Website.Code.EmailService.SendOrderStatusEmail(email, name, orderId, friendly);
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.NotifyCustomer", ex); }
        }

        static string FriendlyStatus(string status)
        {
            switch (status)
            {
                case "Preparing": return "being prepared";
                case "Ready": return "ready";
                case "OutForDelivery": return "out for delivery";
                case "Delivered": return "delivered";
                case "ReadyForCollection": return "ready for collection at the counter";
                case "Collected": return "collected";
                default: return status;
            }
        }
    }
}
