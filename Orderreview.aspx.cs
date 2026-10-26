using System;
using System.Data;
using System.Web;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class OrderReview : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Customer")) return;
            int orderId;
            if (!int.TryParse(Request.QueryString["id"], out orderId) || orderId <= 0)
            {
                lblMessage.Text = "Please select a valid order from your order history.";
                lblMessage.Visible = true;
                return;
            }
            lblOrderId.Text = orderId.ToString();
            // Service rating first and on its own: it must still work even if the item list can't load.
            try { BindService(orderId); }
            catch (Exception ex) { Logger.LogError("OrderReview.BindService", ex); }

            try
            {
                DataTable items = DatabaseHelper.GetReviewableItemsForOrder(Convert.ToInt32(Session["UserId"]), orderId);
                rptItems.DataSource = items;
                rptItems.DataBind();
                pnlNoItems.Visible = items.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("OrderReview.Load", ex);
                lblMessage.Text = "We couldn't load the review options right now. Please try again shortly.";
                lblMessage.Visible = true;
            }
        }

        // Shows the service-rating form, the "thank you", or nothing - depending on the order.
        void BindService(int orderId)
        {
            pnlService.Visible = false;
            pnlServiceDone.Visible = false;
            switch (DatabaseHelper.GetServiceRatingEligibility(orderId, Convert.ToInt32(Session["UserId"])))
            {
                case "ok":
                    pnlService.Visible = true;
                    litDeliveryHint.Text = DatabaseHelper.GetOrderType(orderId) == "Delivery" ? ", delivery" : "";
                    break;
                case "done":
                    pnlServiceDone.Visible = true;
                    int r = DatabaseHelper.GetServiceRating(orderId) ?? 0;
                    litServiceStars.Text = "<span class='stars-static'>" + new string('\u2605', r) + new string('\u2606', 5 - r) + "</span>";
                    break;
            }
        }

        protected void btnServiceRating_Click(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Customer")) return;
            if (!int.TryParse(Request.QueryString["id"], out int orderId) || orderId <= 0) return;
            try
            {
                if (!int.TryParse(Request.Form["svcRating"], out int rating) || rating < 1 || rating > 5)
                {
                    lblMessage.Text = "Please choose a star rating from 1 to 5.";
                    lblMessage.Visible = true;
                    BindService(orderId);
                    return;
                }
                bool saved = DatabaseHelper.SubmitServiceRating(orderId, Convert.ToInt32(Session["UserId"]), rating, txtServiceComment.Text);
                lblMessage.Visible = !saved;
                if (!saved) lblMessage.Text = "We couldn't save that rating - this order may already be rated or isn't complete yet.";
                BindService(orderId);
            }
            catch (Exception ex)
            {
                Logger.LogError("OrderReview.SubmitServiceRating", ex);
                lblMessage.Text = "We couldn't save your rating just now. Please try again shortly.";
                lblMessage.Visible = true;
            }
        }
    }
}