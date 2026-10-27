using System;
using System.Collections.Generic;
using System.Linq;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Checkout : System.Web.UI.Page
    {
        protected string WelcomeBanner = "";
        protected string SavingsText = "";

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
            // Welcome offer for new customers (first 2 days) - display only here;
            // the real discount is re-checked on the server when the order is placed.
            var offer = WelcomeDiscount.ForSession(Session);
            var lines = WelcomeDiscount.PriceLines(cart, offer?.Percent ?? 0);
            WelcomeBanner = offer == null ? "" : offer.BannerHtml;
            decimal saved = lines.Sum(l => (l.OriginalPrice - l.Price) * l.Quantity);
            SavingsText = saved > 0 ? "You save R" + saved.ToString("0.00") + " with your welcome offer" : "";

            rptSummary.DataSource = lines;
            rptSummary.DataBind();
            // South African pricing: menu prices already include 15% VAT,
            // so the total is simply the sum of the item prices.

            decimal total = lines.Sum(l => l.Subtotal);

            int? customerId = null;
            if (Session["Role"] != null &&
                Session["Role"].ToString() == "Customer" &&
                Session["UserId"] != null)
            {
                customerId = Convert.ToInt32(Session["UserId"]);
            }

            DateTime? dob = DiscountHelper.GetUserDob(customerId);

            decimal birthdayDiscount =
                DiscountHelper.GetBirthdayDiscount(dob, total);

            lblTotal.Text = (total - birthdayDiscount).ToString("0.00");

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
                // Welcome offer is re-checked here on the server (never trusted
                // from the page): new customers only, first 2 days after signup.
                var offer = WelcomeDiscount.ForSession(Session);
                var lines = WelcomeDiscount.PriceLines(cart, offer?.Percent ?? 0);


                decimal subtotal = lines.Sum(l => l.Subtotal);

                int? customerId = null;
                if (Session["Role"] != null &&
                    Session["Role"].ToString() == "Customer" &&
                    Session["UserId"] != null)
                {
                    customerId = Convert.ToInt32(Session["UserId"]);
                }

                DateTime? dob = DiscountHelper.GetUserDob(customerId);

                decimal discountAmount =
                    DiscountHelper.GetBirthdayDiscount(dob, subtotal);

                decimal total = subtotal - discountAmount;
                decimal vat = Math.Round(total * 15m / 115m, 2);




                int orderId = DatabaseHelper.CreateOnlineOrder(
                    txtName.Text.Trim(), customerId, ddlFulfilment.SelectedValue,
                    ddlFulfilment.SelectedValue == "Delivery" ? txtAddress.Text.Trim() : null,
                    ddlPayment.SelectedValue, subtotal, vat, total, discountAmount,
                    string.IsNullOrWhiteSpace(txtSpecial.Text) ? null : txtSpecial.Text.Trim());


                foreach (var line in lines)
                    DatabaseHelper.AddOnlineOrderItem(orderId, line.ItemID, line.Name, line.Quantity, line.Price);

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