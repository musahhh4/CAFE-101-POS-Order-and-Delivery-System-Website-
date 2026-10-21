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
    }
}