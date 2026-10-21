using System;
using System.Data;
using System.Web;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class ItemDetails : System.Web.UI.Page
    {
        private int itemId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out itemId) || itemId <= 0)
            {
                ShowPageError("That menu item could not be found.");
                return;
            }

            if (!IsPostBack) LoadPage();
        }

        void LoadPage()
        {
            try
            {
                DataTable item = DatabaseHelper.GetMenuItemDetails(itemId);
                if (item.Rows.Count == 0) { ShowPageError("That menu item could not be found."); return; }
                DataRow row = item.Rows[0];
                string name = Convert.ToString(row["Name"]);
                lblName.Text = name;
                lblCategory.Text = Convert.ToString(row["Category"]);
                lblPrice.Text = Convert.ToDecimal(row["Price"]).ToString("0.00");
                lblDescription.Text = string.IsNullOrWhiteSpace(Convert.ToString(row["Description"])) ? "Freshly prepared by Cafe101." : Convert.ToString(row["Description"]);
                string dbImage = Convert.ToString(row["ImagePath"]);
                imgItem.ImageUrl = DatabaseHelper.ResolveItemPhoto(name, dbImage) ?? ("~/Content/Images/menu/" + dbImage);
                imgItem.AlternateText = name;
                bool available = Convert.ToBoolean(row["IsAvailable"]) && Convert.ToInt32(row["StockQty"]) > 0;
                lblAvailability.Text = available ? "Available to order" : "Currently unavailable";
                lblAvailability.CssClass = available ? "item-availability available" : "item-availability unavailable";
                lnkOrder.Visible = available;

                decimal avg = Convert.ToDecimal(row["AvgRating"]);
                int count = Convert.ToInt32(row["ReviewCount"]);
                litStars.Text = RatingStars(avg);
                litReviewStars.Text = RatingStars(avg);
                lblAverage.Text = count == 0 ? "No ratings yet" : avg.ToString("0.0") + " / 5";
                lblReviewCount.Text = count.ToString();

                DataTable reviews = DatabaseHelper.GetReviewsForMenuItem(itemId);
                rptReviews.DataSource = reviews;
                rptReviews.DataBind();
                pnlNoReviews.Visible = reviews.Rows.Count == 0;
                ConfigureReviewForm();
                pnlItem.Visible = true;
            }
            catch (Exception ex)
            {
                Logger.LogError("ItemDetails.LoadPage", ex);
                ShowPageError("Item details are temporarily unavailable. Please try again shortly.");
            }
        }

        void ConfigureReviewForm()
        {
            pnlReviewForm.Visible = false;
            pnlReviewSignIn.Visible = false;
            pnlReviewUnavailable.Visible = false;
            pnlReviewThanks.Visible = false;
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {
                pnlReviewSignIn.Visible = true;
                return;
            }
            try
            {
                DataTable eligible = DatabaseHelper.GetEligibleReviewOrders(Convert.ToInt32(Session["UserId"]), itemId);
                if (eligible.Rows.Count == 0)
                {
                    pnlReviewUnavailable.Visible = true;
                    return;
                }
                ddlReviewOrder.DataSource = eligible;
                ddlReviewOrder.DataTextField = "OrderDate";
                ddlReviewOrder.DataValueField = "OrderID";
                ddlReviewOrder.DataBind();
                int requestedOrder;
                if (int.TryParse(Request.QueryString["order"], out requestedOrder) && ddlReviewOrder.Items.FindByValue(requestedOrder.ToString()) != null)
                    ddlReviewOrder.SelectedValue = requestedOrder.ToString();
                for (int i = 0; i < ddlReviewOrder.Items.Count; i++)
                    ddlReviewOrder.Items[i].Text = "Order #" + ddlReviewOrder.Items[i].Value + " - " + ddlReviewOrder.Items[i].Text;
                pnlReviewForm.Visible = true;
            }
            catch (Exception ex)
            {
                // A review/order schema issue should not stop customers from viewing menu item details.
                Logger.LogError("ItemDetails.ConfigureReviewForm", ex);
                pnlReviewUnavailable.Visible = true;
            }
        }

        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {
                pnlReviewSignIn.Visible = true;
                pnlReviewForm.Visible = false;
                return;
            }
            try
            {
                int orderId, rating;
                if (!int.TryParse(ddlReviewOrder.SelectedValue, out orderId) || !int.TryParse(rblRating.SelectedValue, out rating))
                    throw new InvalidOperationException("Please choose a completed order and a star rating.");
                DatabaseHelper.SubmitMenuItemReview(Convert.ToInt32(Session["UserId"]), orderId, itemId, rating, txtReviewComment.Text.Trim());
                LoadPage();
                pnlReviewForm.Visible = false;
                pnlReviewUnavailable.Visible = false;
                pnlReviewThanks.Visible = true;
            }
            catch (Exception ex)
            {
                Logger.LogError("ItemDetails.SubmitReview", ex);
                lblReviewError.Visible = true;
                lblReviewError.Text = ex is InvalidOperationException ? ex.Message : "We couldn't submit your review just now. Please try again shortly.";
                pnlReviewForm.Visible = true;
            }
        }

        public string RatingStars(object value)
        {
            decimal rating = value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
            int filled = (int)Math.Round(rating, MidpointRounding.AwayFromZero);
            filled = Math.Max(0, Math.Min(5, filled));
            return new string('★', filled) + new string('☆', 5 - filled);
        }

        void ShowPageError(string message)
        {
            lblPageError.Text = HttpUtility.HtmlEncode(message);
            lblPageError.Visible = true;
            pnlItem.Visible = false;
        }
    }
}