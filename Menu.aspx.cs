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

        protected void rptMenu_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "AddToCart") return;

            // Ordering now requires a Customer login \u2014 guests get sent to
            // Login with a returnUrl back to the menu; logged-in staff
            // accounts (Manager/HeadChef/DeliveryStaff/Cashier/Owner) can't
            // place customer orders, since orders link to a real CustomerID.
            if (Session["Role"] == null)
            {
                Response.Redirect("~/Login.aspx?returnUrl=" + Server.UrlEncode(Request.Url.PathAndQuery));
                return;
            }
            if (Session["Role"].ToString() != "Customer")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "staffCartBlocked",
                    "showToast('\\u26a0\\ufe0f','Customer login required','Please log in with a customer account to place an order.');", true);
                return;
            }

            var parts = e.CommandArgument.ToString().Split('|');
            int itemId = int.Parse(parts[0]);
            string name = parts[1];

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var existing = cart.FirstOrDefault(c => c.ItemID == itemId);
            int currentInCart = existing?.Quantity ?? 0;

            // Stock has to be checked every time - including this, the
            // very first unit being added - not only once the cart already
            // holds one. The button's Enabled/Text reflect stock as of the
            // last page load (the menu list is cached for 30s), so this
            // re-checks the live count before actually adding anything.
            // The price also comes from this same lookup - the real,
            // current menu price - rather than from the CommandArgument,
            // so a stale or corrupted price can never make it into the cart.
            var (price, stockQty, isAvailable) = DatabaseHelper.GetItemPricing(itemId);
            if (!isAvailable || stockQty <= 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "outOfStock",
                    $"showToast('\u26a0\ufe0f','Out of stock','{HttpUtility.JavaScriptStringEncode(name)} is no longer available.');", true);
                LoadItems();
                return;
            }
            if (currentInCart >= stockQty)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "stockLimit",
                    $"showToast('\u26a0\ufe0f','Stock limit reached','Only {stockQty} of {HttpUtility.JavaScriptStringEncode(name)} left \u2014 that\\'s already in your cart.');", true);
                LoadItems();
                return;
            }

            if (existing != null) existing.Quantity++;
            else cart.Add(new CartItem { ItemID = itemId, Name = name, Price = price, Quantity = 1 });
            Session["Cart"] = cart;

            ClientScript.RegisterStartupScript(this.GetType(), "cartToast",
                $"showToast('\ud83d\uded2','Added to cart','{HttpUtility.JavaScriptStringEncode(name)} is in your cart.');", true);
            LoadItems();
        }
    }
}
