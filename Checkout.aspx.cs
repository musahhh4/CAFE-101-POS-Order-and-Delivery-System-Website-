using System;
using System.Collections.Generic;
using System.Linq;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Checkout : System.Web.UI.Page
    {
        const decimal DeliveryFee = 35.00m;

        // R35 is added only when the customer chooses Delivery
        decimal CurrentDeliveryFee => ddlFulfilment.SelectedValue == "Delivery" ? DeliveryFee : 0m;

        List<CartItem> Cart => Session["Cart"] as List<CartItem> ?? new List<CartItem>();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Ordering is a Customer-only action. This is a second line of
            // defense - Menu.aspx already stops staff from adding items to
            // the cart - but Checkout enforces it independently too, so
            // there's no path to placing an order without a Customer login.
            if (Session["Role"] == null)
            {
                Response.Redirect("~/Login.aspx?returnUrl=" + Server.UrlEncode(Request.Url.PathAndQuery));
                return;
            }
            if (Session["Role"].ToString() != "Customer")
            {
                Session["Cart"] = null;
                Response.Redirect("~/Default.aspx");
                return;
            }

            if (Cart.Count == 0)
            {
                Response.Redirect("~/Cart.aspx");
                return;
            }
            if (!IsPostBack)
            {
                txtName.Text = Session["FullName"]?.ToString();
                BindSummary();
            }
        }

        void BindSummary()
        {
            var cart = Cart;
            rptSummary.DataSource = cart;
            rptSummary.DataBind();
            // South African pricing: menu prices already include 15% VAT,
            // so the total is simply the sum of the item prices.
            decimal items = cart.Sum(c => c.Subtotal);
            decimal fee = CurrentDeliveryFee;
            lblItemsTotal.Text = items.ToString("0.00");
            lblFee.Text = fee > 0 ? "R" + fee.ToString("0.00") : "R0.00 (collection)";
            lblTotal.Text = (items + fee).ToString("0.00");
        }

        protected void ddlFulfilment_Changed(object sender, EventArgs e)
        {
            pnlDelivery.Visible = ddlFulfilment.SelectedValue == "Delivery";
            BindSummary();
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (ddlFulfilment.SelectedValue == "Delivery" && string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                lblError.Visible = true;
                lblError.Text = "Please enter a delivery address, or choose collection instead.";
                BindSummary();
                return;
            }

            var cart = Cart;
            if (cart.Count == 0) { Response.Redirect("~/Cart.aspx"); return; }

            // Final, authoritative stock + price check right before the
            // order is created - stock (and price) can change between
            // adding to cart and checking out, so this is the last real
            // gate before anything is charged. Each line's price is also
            // overwritten with the real current menu price here, so a
            // stale or corrupted price sitting in the session cart can
            // never be what the customer actually gets charged.
            var shortages = new List<string>();
            foreach (var item in cart)
            {
                var (price, stockQty, isAvailable) = DatabaseHelper.GetItemPricing(item.ItemID);
                if (!isAvailable || stockQty <= 0)
                    shortages.Add($"{item.Name} is no longer available.");
                else if (item.Quantity > stockQty)
                    shortages.Add($"Only {stockQty} of {item.Name} left (you have {item.Quantity} in your cart).");
                else
                    item.Price = price;
            }
            if (shortages.Count > 0)
            {
                lblError.Visible = true;
                lblError.Text = "We couldn't place your order: " + string.Join(" ", shortages) + " Please update your cart and try again.";
                BindSummary();
                return;
            }

            try
            {
                // Prices are VAT-inclusive (South African way): nothing is added on top.
                // The VAT column stores the VAT portion already contained in the total
                // (15/115 of it) for record keeping only.
                // The R35 delivery fee (delivery orders only) is part of the total,
                // so PayFast charges it too.
                decimal total = cart.Sum(c => c.Subtotal) + CurrentDeliveryFee;
                decimal subtotal = total;
                decimal vat = Math.Round(total * 15m / 115m, 2);

                int? customerId = null;
                if (Session["Role"] != null && Session["Role"].ToString() == "Customer")
                    customerId = (int)Session["UserId"];

                int orderId = DatabaseHelper.CreateOnlineOrder(
                    txtName.Text.Trim(), customerId, ddlFulfilment.SelectedValue,
                    ddlFulfilment.SelectedValue == "Delivery" ? txtAddress.Text.Trim() : null,
                    ddlPayment.SelectedValue, subtotal, vat, total,
                    string.IsNullOrWhiteSpace(txtSpecial.Text) ? null : txtSpecial.Text.Trim());

                foreach (var item in cart)
                    DatabaseHelper.AddOnlineOrderItem(orderId, item.ItemID, item.Name, item.Quantity, item.Price);

                Session["Cart"] = null;

                if (ddlPayment.SelectedValue == "Online Payment")
                    Response.Redirect("~/PayFastRedirect.aspx?orderId=" + orderId);
                else
                    Response.Redirect("~/OrderConfirmation.aspx?id=" + orderId);
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Checkout.aspx.cs", ex);
                lblError.Visible = true;
                lblError.Text = "We couldn't place your order just now. Please try again in a moment.";
                BindSummary();
            }
        }
    }
}