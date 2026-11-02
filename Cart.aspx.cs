using System;
using System.Collections.Generic;
using System.Linq;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Cart : System.Web.UI.Page
    {
        protected string WelcomeBanner = "";
        protected string SavingsText = "";

        protected string UnitPriceHtml(object original, object price, object discounted)
        {
            string now = "R" + Convert.ToDecimal(price).ToString("0.00");
            if (!Convert.ToBoolean(discounted)) return now;
            return "<s style=\"color:var(--sub);\">R" + Convert.ToDecimal(original).ToString("0.00") + "</s> " + now;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Reset first, before the postback event (ItemCommand) below has
            // a chance to set it - ViewState would otherwise keep an old
            // notice showing on the next, unrelated postback.
            lblStockNotice.Visible = false;

            // Must rebind on every request (not just !IsPostBack) so the
            // Remove button's ItemCommand can actually fire - see the
            // note in Menu.aspx.cs for why.
            BindCart();
        }

        void BindCart()
        {
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            if (cart.Count == 0)
            {
                pnlCart.Visible = false;
                pnlEmpty.Visible = true;
                return;
            }

            // Re-sync every line against the real menu price on every view,
            // not just at checkout - this is what makes an already-wrong
            // price in an existing session (e.g. from before this fix)
            // self-heal the moment the cart is looked at, instead of the
            // customer having to remove and re-add the item.
            foreach (var item in cart)
            {
                var (price, stockQty, isAvailable) = DatabaseHelper.GetItemPricing(item.ItemID);
                if (isAvailable && stockQty > 0) item.Price = price;
            }
            Session["Cart"] = cart;

            // Welcome offer (new customers, first 2 days). Discounted prices are
            // calculated for display only - the session cart keeps real menu prices.
            var offer = WelcomeDiscount.ForSession(Session);
            var lines = WelcomeDiscount.PriceLines(cart, offer?.Percent ?? 0);
            WelcomeBanner = offer == null ? "" : offer.BannerHtml;
            decimal saved = lines.Sum(l => (l.OriginalPrice - l.Price) * l.Quantity);
            SavingsText = saved > 0 ? "You save R" + saved.ToString("0.00") + " with your welcome offer" : "";

            pnlCart.Visible = true;
            pnlEmpty.Visible = false;
            rptCart.DataSource = lines;
            rptCart.DataBind();


            decimal subtotal = lines.Sum(l => l.Subtotal);

            object userId = Session["UserID"];
            DateTime? dob = DiscountHelper.GetUserDob(userId);

            decimal birthdayDiscount =
                DiscountHelper.GetBirthdayDiscount(dob, subtotal);

            lblSubtotal.Text = subtotal.ToString("0.00");
            lblBirthdayDiscount.Text = birthdayDiscount.ToString("0.00");
            pnlBirthday.Visible = birthdayDiscount > 0;
            lblTotal.Text = (subtotal - birthdayDiscount).ToString("0.00");


        }

        protected void rptCart_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                int itemId = int.Parse(e.CommandArgument.ToString());
                var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();

                cart.RemoveAll(c => c.ItemID == itemId);
                Session["Cart"] = cart;
            }
            BindCart();
        }
    }
}