using System;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Default : System.Web.UI.Page
    {
        protected string WelcomeBanner = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            var offer = WelcomeDiscount.ForSession(Session);
            if (offer != null) WelcomeBanner = offer.BannerHtml;

            // "My order history" button is only for logged-in customers
            lnkOrderHistory.Visible = (Session["Role"] as string) == "Customer";

            if (!IsPostBack)
            {
                try
                {
                    rptFeatured.DataSource = DatabaseHelper.GetFeaturedItems(4);
                    rptFeatured.DataBind();
                }
                catch (Exception ex)
                {
                    Cafe101Website.Code.Logger.LogError("Default.aspx.cs", ex);
                    // Fail gracefully \u2014 home page should never crash if the DB is briefly unreachable
                    rptFeatured.DataSource = null;
                    rptFeatured.DataBind();
                }

                BindTestimonials();
            }
        }

        public string RatingStars(object value)
        {
            decimal avg = value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
            int filled = (int)Math.Round(avg, MidpointRounding.AwayFromZero);
            filled = Math.Max(0, Math.Min(5, filled));
            return new string('★', filled) + new string('☆', 5 - filled);
        }

        void BindTestimonials()
        {
            try
            {
                var testimonials = DatabaseHelper.GetPublicTestimonials(3);
                if (testimonials.Rows.Count == 0)
                {
                    pnlTestimonials.Visible = false;
                    lblNoTestimonials.Visible = true;
                    lblRatingSummary.Visible = false;
                    return;
                }

                rptTestimonials.DataSource = testimonials;
                rptTestimonials.DataBind();

                var summary = DatabaseHelper.GetFeedbackSummary();
                if (summary.Rows.Count > 0 && summary.Rows[0]["AvgRating"] != DBNull.Value)
                {
                    decimal avg = Convert.ToDecimal(summary.Rows[0]["AvgRating"]);
                    int count = Convert.ToInt32(summary.Rows[0]["TotalReviews"]);
                    lblRatingSummary.Text = avg.ToString("0.0") + " average rating from " + count + " review" + (count == 1 ? "" : "s");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Default.aspx.BindTestimonials", ex);
                pnlTestimonials.Visible = false;
                lblRatingSummary.Visible = false;
            }
        }
    }
}