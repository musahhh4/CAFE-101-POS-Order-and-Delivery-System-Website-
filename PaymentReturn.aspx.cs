using System;
using Cafe101Website.Code;

namespace Cafe101Website
{
    // Order-placed pop-up: order number, delivery PIN (delivery orders) and an OK button to Track Order.
    public partial class PaymentReturn : System.Web.UI.Page
    {
        protected string TrackUrl = "TrackOrder.aspx";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["orderId"], out int orderId))
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            // Only the customer who just placed this order may see the pop-up (and its PIN).
            if (!(Session["JustPlacedOrderId"] is int just) || just != orderId)
            {
                Response.Redirect("~/TrackOrder.aspx?id=" + orderId);
                return;
            }

            TrackUrl = ResolveUrl("~/TrackOrder.aspx") + "?id=" + orderId;
            litOrderNo.Text = orderId.ToString("D9");
            lblMessage.Text = "We'll email you an order confirmation with details and tracking info.";

            try
            {
                if (Session["Role"]?.ToString() == "Customer" && Session["UserId"] != null)
                {
                    string pin = DeliveryOtp.GetForOwner(orderId, Convert.ToInt32(Session["UserId"]));
                    if (!string.IsNullOrEmpty(pin))
                    {
                        litPin.Text = pin;
                        pnlPin.Visible = true;
                        DeliveryOtp.EmailOnce(orderId);
                    }
                }
            }
            catch (Exception ex) { Logger.LogError("PaymentReturn.PIN", ex); }
        }
    }
}
