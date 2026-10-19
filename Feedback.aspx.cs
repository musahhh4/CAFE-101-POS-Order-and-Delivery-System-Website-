using System;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Feedback : System.Web.UI.Page
    {
        int OrderId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Customer")) return;

            if (!int.TryParse(Request.QueryString["id"], out OrderId))
            {
                Response.Redirect("~/Account/CustomerDashboard.aspx");
                return;
            }
            lblOrderId.Text = OrderId.ToString();

            if (!IsPostBack)
            {
                try
                {
                    if (DatabaseHelper.HasFeedback(OrderId))
                    {
                        pnlForm.Visible = false;
                        pnlThanks.Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError("Feedback.aspx.cs", ex);
                }
            }
        }
        //my name is Musa Im the lead Developer here ngenkani
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                int rating = int.Parse(rblRating.SelectedValue);
                DatabaseHelper.SubmitFeedback(OrderId, rating, txtComment.Text.Trim());
                pnlForm.Visible = false;
                pnlThanks.Visible = true;
            }
            catch (Exception ex)
            {
                Logger.LogError("Feedback.btnSubmit_Click", ex);
                lblError.Visible = true;
                lblError.Text = "We couldn't submit your feedback just now. Please try again shortly.";
            }
        }
    }
}
