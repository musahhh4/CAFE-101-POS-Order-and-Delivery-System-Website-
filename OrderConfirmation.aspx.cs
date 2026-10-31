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
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("OrderConfirmation.aspx.cs", ex); ShowNotFound(); }
        }

        void ShowNotFound()
        {
            pnlFound.Visible = false;
            pnlNotFound.Visible = true;
        }
    }
}
