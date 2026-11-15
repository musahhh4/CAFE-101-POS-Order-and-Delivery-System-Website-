using System;
using System.Web.UI.WebControls;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class DeliveryCodes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;
            BindList();   // re-bound every request, same pattern as the other dashboards
        }

        void BindList()
        {
            try
            {
                var dt = DeliveryOtp.GetLockedOrders();
                rptLocked.DataSource = dt;
                rptLocked.DataBind();
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.DeliveryCodes.BindList", ex);
                lblEmpty.Visible = true;
                lblEmpty.Text = "The locked deliveries list is temporarily unavailable.";
            }
        }

        protected void rptLocked_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                int orderId = int.Parse(e.CommandArgument.ToString());
                if (e.CommandName == "Unlock")
                {
                    DeliveryOtp.Unlock(orderId);
                    Show("Order #" + orderId + " unlocked. The driver has 5 new tries with the same code.", true);
                }
                else if (e.CommandName == "Reissue")
                {
                    DeliveryOtp.Reissue(orderId);
                    Show("Order #" + orderId + ": a new code was generated and is being emailed to the customer.", true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.DeliveryCodes.ItemCommand", ex);
                Show("That action failed. Please try again.", false);
            }
            BindList();
        }

        void Show(string msg, bool ok)
        {
            lblMsg.Visible = true;
            lblMsg.Text = msg;
            lblMsg.CssClass = ok ? "alert alert-success" : "alert alert-danger";
        }
    }
}