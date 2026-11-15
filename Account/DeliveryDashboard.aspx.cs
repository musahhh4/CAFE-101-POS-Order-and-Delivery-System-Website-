using System;
using System.Web.UI.WebControls;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class DeliveryDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "DeliveryStaff")) return;
            // Must rebind every request - see the note in Menu.aspx.cs for why.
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

        void Toast(string icon, string title, string msg)
        {
            ClientScript.RegisterStartupScript(GetType(), "t" + Guid.NewGuid().ToString("N"),
                "showToast('" + icon + "','" + title + "','" + msg.Replace("'", "\\'") + "');", true);
        }

        protected void rptQueue_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                int staffId = Convert.ToInt32(Session["UserId"]);

                if (e.CommandName == "Advance")
                {
                    var parts = e.CommandArgument.ToString().Split('|');
                    int orderId = int.Parse(parts[0]);
                    if (parts[1] != "Ready") return;          // Delivered can ONLY happen via OTP below

                    bool moved = DatabaseHelper.AdvanceDeliveryStatus(orderId, "OutForDelivery", staffId);
                    if (moved) NotifyCustomer(orderId, "OutForDelivery");
                    else Toast("\u26A0\uFE0F", "Not your delivery", "Another driver already took this order.");
                }
                else if (e.CommandName == "Deliver")
                {
                    int orderId = int.Parse(e.CommandArgument.ToString());
                    // The queue is re-bound in Page_Load, which replaces the textbox before this event runs and
                    // empties it - so read what the driver actually typed straight from the posted form.
                    var tb = (TextBox)e.Item.FindControl("txtOtp");
                    string code = (Request.Form[tb.UniqueID] ?? "").Trim();

                    int left;
                    switch (DeliveryOtp.Verify(orderId, code, out left))
                    {
                        case OtpResult.Ok:
                            bool moved = DatabaseHelper.AdvanceDeliveryStatus(orderId, "Delivered", staffId);
                            if (moved) { NotifyCustomer(orderId, "Delivered"); Toast("\u2705", "Delivered", "Order #" + orderId + " marked as delivered."); }
                            else Toast("\u26A0\uFE0F", "Not your delivery", "Another driver already took this order.");
                            break;
                        case OtpResult.Wrong:
                            Toast("\u274C", "Wrong code", "That code is incorrect. " + left + " attempt(s) left.");
                            break;
                        case OtpResult.CodeJustIssued:
                            Toast("\u2139\uFE0F", "Code issued", "This order had no code. One was just sent to the customer - ask them for it.");
                            break;
                        case OtpResult.Locked:
                            Toast("\uD83D\uDD12", "Order locked", "Too many wrong codes. Please contact the manager.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.DeliveryDashboard.aspx.cs", ex);
                Toast("\u26A0\uFE0F", "Something went wrong", "Could not complete that action. Please try again.");
            }

            BindQueue();
        }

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