using System;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class DeliveryDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "DeliveryStaff", "Manager", "Owner")) return;
            // Must rebind every request \u2014 see the note in Menu.aspx.cs for why.
            BindQueue();
        }

        void BindQueue()
        {
            try
            {
                var dt = DatabaseHelper.GetDeliveryQueue();
                rptQueue.DataSource = dt;
                rptQueue.DataBind();
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.DeliveryDashboard.aspx.cs", ex);
                lblEmpty.Visible = true;
                lblEmpty.Text = "The delivery queue is temporarily unavailable.";
            }
        }

        protected void rptQueue_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Advance") return;
            var parts = e.CommandArgument.ToString().Split('|');
            int orderId = int.Parse(parts[0]);
            string currentStatus = parts[1];

            string next = currentStatus == "Ready" ? "OutForDelivery" : "Delivered";

            try
            {
                DatabaseHelper.AdvanceDeliveryStatus(orderId, next);
                NotifyCustomer(orderId, next);
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("Account.DeliveryDashboard.aspx.cs", ex); }

            BindQueue();
        }

        // Same best-effort notification as ManagerDashboard's delivery
        // queue - kept as a small local copy rather than a shared static
        // helper, since both dashboards already independently duplicate
        // their own status-transition logic this way.
        static void NotifyCustomer(int orderId, string newStatus)
        {
            try
            {
                DatabaseHelper.AddOrderNotification(orderId, "Order #" + orderId + " is " + (newStatus == "OutForDelivery" ? "out for delivery" : "delivered") + ".");

                var order = DatabaseHelper.GetOrderForPayment(orderId);
                if (order.Rows.Count == 0) return;
                string email = order.Rows[0]["CustomerEmail"].ToString();
                string name = order.Rows[0]["CustomerName"].ToString();
                if (string.IsNullOrWhiteSpace(email)) return;

                string friendly = newStatus == "OutForDelivery" ? "out for delivery" : "delivered";
                EmailService.SendOrderStatusEmail(email, name, orderId, friendly);
            }
            catch (Exception ex) { Logger.LogError("Account.DeliveryDashboard.NotifyCustomer", ex); }
        }
    }
}