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

        static string StarText(int n) { return new string('\u2605', n) + new string('\u2606', 5 - n); }

        // Shows the rating form (plus the delivery stars for delivery orders), the "thank you", or nothing.
        void BindService(int orderId)
        {
            pnlService.Visible = false;
            pnlServiceDone.Visible = false;
            switch (DatabaseHelper.GetServiceRatingEligibility(orderId, Convert.ToInt32(Session["UserId"])))
            {
                case "ok":
                    pnlService.Visible = true;
                    litDeliveryHint.Text = "";
                    pnlDeliveryStars.Visible = DatabaseHelper.GetOrderType(orderId) == "Delivery";
                    break;
                case "done":
                    pnlServiceDone.Visible = true;
                    DataTable d = DatabaseHelper.GetServiceRatingDetails(orderId);
                    string html = "";
                    if (d.Rows.Count > 0)
                    {
                        html = "<span class='stars-static' title='Service'>Service " + StarText(Convert.ToInt32(d.Rows[0]["Rating"])) + "</span>";
                        if (d.Rows[0]["DeliveryRating"] != DBNull.Value)
                            html += " &nbsp;<span class='stars-static' title='Delivery'>Delivery " + StarText(Convert.ToInt32(d.Rows[0]["DeliveryRating"])) + "</span>";
                    }
                    litServiceStars.Text = html;
                    break;
            }
        }

        protected void btnServiceRating_Click(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Customer")) return;
            int orderId;
            if (!int.TryParse(Request.QueryString["id"], out orderId) || orderId <= 0) return;
            try
            {
                int rating;
                if (!int.TryParse(Request.Form["svcRating"], out rating) || rating < 1 || rating > 5)
                {
                    lblMessage.Text = "Please choose a star rating from 1 to 5 for our service.";
                    lblMessage.Visible = true;
                    BindService(orderId);
                    return;
                }

                int? deliveryRating = null;
                if (DatabaseHelper.GetOrderType(orderId) == "Delivery")
                {
                    int dr;
                    if (!int.TryParse(Request.Form["dlvRating"], out dr) || dr < 1 || dr > 5)
                    {
                        lblMessage.Text = "Please also choose a star rating from 1 to 5 for the delivery.";
                        lblMessage.Visible = true;
                        BindService(orderId);
                        return;
                    }
                    deliveryRating = dr;
                }

                bool saved = DatabaseHelper.SubmitServiceRating(orderId, Convert.ToInt32(Session["UserId"]), rating, txtServiceComment.Text, deliveryRating);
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
