using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Menu : System.Web.UI.Page
    {
        // Welcome offer for a newly registered customer (null for everyone else)
        WelcomeOffer _offer;
        protected string WelcomeBanner => _offer == null ? "" : _offer.BannerHtml;

        // Shows "was / now" prices while the welcome offer is active, plain price otherwise
        protected string PriceHtml(object price)
        {
            decimal p = Convert.ToDecimal(price);
            if (_offer == null) return "R" + p.ToString("0.00");
            return "<s style=\"color:var(--sub);font-size:.8em;\">R" + p.ToString("0.00") + "</s> R" +
                   WelcomeDiscount.Apply(p, _offer.Percent).ToString("0.00");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            _offer = WelcomeDiscount.ForSession(Session);
            // NOTE: these must run on every request, not just !IsPostBack \u2014
            // Repeater controls rebuild their child items from DataBind()
            // each time, and that has to happen BEFORE ASP.NET can route a
            // postback event (like "Add to cart") to the right item. Only
            // binding on first load meant clicking Add to Cart silently did
            // nothing, since the button didn't exist in the postback's
            // control tree yet.
            LoadCategoryPills();
            LoadItems();
        }
        public string RatingStars(object value)
        {
            decimal avg = value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
            int filled = (int)Math.Round(avg, MidpointRounding.AwayFromZero);
            filled = Math.Max(0, Math.Min(5, filled));
            return new string('★', filled) + new string('☆', 5 - filled);
        }
        void LoadCategoryPills()
        {
            try
            {
                var cats = DatabaseHelper.GetCategories();
                rptCategoryPills.DataSource = cats;
                rptCategoryPills.DataBind();
            }
            catch (Exception ex) { Cafe101Website.Code.Logger.LogError("Menu.aspx.cs", ex); /* pills just show "All" if categories can't load */ }
        }

        void LoadItems()
        {
            // Full menu loaded once \u2014 category and search filtering happen
            // client-side (see the script in Menu.aspx) so switching
            // category or typing a search term is instant, no postback.
            try
            {
                var dt = DatabaseHelper.GetMenuItems();
                rptMenu.DataSource = dt;
                rptMenu.DataBind();
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Menu.aspx.cs", ex);
                rptMenu.DataSource = null;
                rptMenu.DataBind();
                lblEmpty.Visible = true;
                lblEmpty.Text = "The menu is temporarily unavailable. Please try again shortly.";
            }
        }

        // Units of this item already in the signed-in customer's cart, so each menu card opens in
        // the right state ("Add to cart" vs quantity box + Update cart / Remove).
        protected int CartQty(int itemId)
        {
            var cart = Session["Cart"] as List<CartItem>;
            var line = cart?.FirstOrDefault(c => c.ItemID == itemId);
            return line?.Quantity ?? 0;
        }
    }
}
