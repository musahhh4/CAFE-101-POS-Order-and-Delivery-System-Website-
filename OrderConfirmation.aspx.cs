using System;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class OrderConfirmation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out int orderId)) { ShowNotFound(); return; }

            try
            {
                var dt = DatabaseHelper.GetOrderStatus(orderId);
                if (dt.Rows.Count == 0) { ShowNotFound(); return; }

                lblOrderId.Text = orderId.ToString();
                lblTotal.Text = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]).ToString("0.00");
                lnkTrack.HRef = "TrackOrder.aspx?id=" + orderId;

                if (!(dt.Rows[0]["ScheduledText"] is DBNull))
                {
                    lblSchedule.Visible = true;
                    lblSchedule.Text = (dt.Rows[0]["OrderType"].ToString() == "Delivery" ? "Scheduled delivery for " : "Scheduled collection for ")
                        + dt.Rows[0]["ScheduledText"];
                }

                ShowOtpIfOwner(orderId, dt.Rows[0]["OrderType"].ToString());
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("OrderConfirmation.aspx.cs", ex); ShowNotFound(); }
        }

        // The code is only shown to the logged-in customer who owns the order
        // (order numbers are guessable, so it must never show to anyone else).
        void ShowOtpIfOwner(int orderId, string orderType)
        {
            if (orderType != "Delivery") return;
            if (Session["Role"]?.ToString() != "Customer" || Session["UserId"] == null) return;
            try
            {
                string otp = DeliveryOtp.GetForOwner(orderId, Convert.ToInt32(Session["UserId"]));
                if (otp == null) return;
                lblOtp.Text = otp;
                pnlOtp.Visible = true;
                DeliveryOtp.EmailOnce(orderId);   // sends once; later loads do nothing
            }
            catch (Exception ex) { Logger.LogError("OrderConfirmation.ShowOtpIfOwner", ex); }
        }

        void ShowNotFound()
        {
            pnlFound.Visible = false;
            pnlNotFound.Visible = true;
        }
    }
}