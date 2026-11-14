using System;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class PaymentReturn : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["orderId"], out int orderId))
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            lnkConfirmation.HRef = "OrderConfirmation.aspx?id=" + orderId;

            try
            {
                // In production, PayFast's Instant Transaction Notification
                // (PayFastNotify.ashx) is the authoritative, server-to-server
                // confirmation that should mark the order Paid - it can't be
                // spoofed by a customer editing this page's query string,
                // since it's validated by signature and comes directly from
                // PayFast's servers.
                //
                // Locally (IIS Express on localhost), PayFast's sandbox
                // servers have no way to reach that notify URL over the
                // internet, so the ITN never arrives during a local demo.
                // This fallback marks the order Paid on the customer's own
                // browser redirect back instead, purely so the flow is
                // demonstrable without a public URL. This is a deliberate,
                // documented trade-off for a student/dev environment, not
                // how a real production deployment should rely on payment
                // confirmation - a live site should remove this fallback
                // once its notify_url is genuinely publicly reachable.
                if (DatabaseHelper.TryMarkOrderPaid(orderId))
                    EmailService.SendOrderConfirmation(orderId);
                lblMessage.Text = "Your payment was received. Your order is now being processed.";
            }
            catch (Exception ex)
            {
                Logger.LogError("PaymentReturn.aspx.cs", ex);
                lblMessage.Text = "Thanks - we're confirming your payment now. Check your order status shortly.";
            }
        }
    }
}
