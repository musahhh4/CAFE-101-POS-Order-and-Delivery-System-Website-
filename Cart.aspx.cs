using System;
using System.Collections.Generic;
using System.Linq;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Cart : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Reset first, before the postback event (ItemCommand) below has
            // a chance to set it - ViewState would otherwise keep an old
            // notice showing on the next, unrelated postback.
            lblStockNotice.Visible = false;

            // Must rebind on every request (not just !IsPostBack) so the
            // Remove button's ItemCommand can actually fire \u2014 see the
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

            pnlCart.Visible = true;
            pnlEmpty.Visible = false;
            rptCart.DataSource = cart;
            rptCart.DataBind();
            lblTotal.Text = cart.Sum(c => c.Subtotal).ToString("0.00");
        }

        protected void rptCart_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int itemId = int.Parse(e.CommandArgument.ToString());
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();

            if (e.CommandName == "Remove")
            {
                cart.RemoveAll(c => c.ItemID == itemId);
                Session["Cart"] = cart;
            }
            else if (e.CommandName == "UpdateQty")
            {
                if (!Page.IsValid) { BindCart(); return; }
                var txtQty = (System.Web.UI.WebControls.TextBox)e.Item.FindControl("txtQty");
                if (int.TryParse(txtQty.Text, out int newQty) && newQty >= 1 && newQty <= 99)
                {
                    var (_, stockQty, isAvailable) = DatabaseHelper.GetItemPricing(itemId);
                    if (!isAvailable || stockQty <= 0)
                    {
                        cart.RemoveAll(c => c.ItemID == itemId);
                        lblStockNotice.Visible = true;
                        lblStockNotice.Text = "That item is no longer available and has been removed from your cart.";
                    }
                    else if (newQty > stockQty)
                    {
                        var existing = cart.FirstOrDefault(c => c.ItemID == itemId);
                        if (existing != null) existing.Quantity = stockQty;
                        lblStockNotice.Visible = true;
                        lblStockNotice.Text = $"Only {stockQty} left in stock \u2014 quantity capped at {stockQty}.";
                    }
                    else
                    {
                        var existing = cart.FirstOrDefault(c => c.ItemID == itemId);
                        if (existing != null) existing.Quantity = newQty;
                    }
                    Session["Cart"] = cart;
                }
            }
            BindCart();
        }
    }
}
