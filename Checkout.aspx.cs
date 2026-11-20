using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class Checkout : System.Web.UI.Page
    {
        protected string WelcomeBanner = "";
        protected string SavingsText = "";

        const decimal DeliveryFee = 35.00m;   // added only when the customer chooses Delivery
        const int ScheduleLeadMinutes = 45;   // earliest a scheduled order can be, from now
        const int ScheduleMaxDaysAhead = 7;
        const string PaymentMethod = "Online Payment";   // online (PayFast) is the only payment method
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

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
            // Delivery fee line is only shown for Delivery - on every request, including postbacks
            divFee.Visible = ddlFulfilment.SelectedValue == "Delivery";

            // Earliest / latest date the browser's date picker allows
            DateTime today = DatabaseHelper.SouthAfricaNow().Date;
            txtScheduleDate.Attributes["min"] = today.ToString("yyyy-MM-dd", Inv);
            txtScheduleDate.Attributes["max"] = today.AddDays(ScheduleMaxDaysAhead).ToString("yyyy-MM-dd", Inv);

            if (!IsPostBack)
            {
                // Pick-up / delivery slots 07:30 - 16:30 (cafe closes at 17:00)
                for (int h = 7; h <= 16; h++)
                {
                    if (h > 7) ddlScheduleTime.Items.Add(h.ToString("00") + ":00");
                    ddlScheduleTime.Items.Add(h.ToString("00") + ":30");
                }
                txtName.Text = Session["FullName"]?.ToString();
                if (Session["UserId"] != null)
                    txtAddress.Text = DatabaseHelper.GetUserAddress((int)Session["UserId"]);

                // Arriving from the "Schedule for later" button on the cart
                if (Request.QueryString["when"] == "later")
                {
                    rblWhen.SelectedValue = "Later";
                    pnlSchedule.Visible = true;
                }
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

            decimal items = total - birthdayDiscount;
            decimal fee = CurrentDeliveryFee;
            lblItemsTotal.Text = items.ToString("0.00");
            lblFee.Text = "R" + fee.ToString("0.00");
            divFee.Visible = ddlFulfilment.SelectedValue == "Delivery";   // "Delivery fee" line only for Delivery
            lblTotal.Text = (items + fee).ToString("0.00");

        }

        protected void rblWhen_Changed(object sender, EventArgs e)
        {
            pnlSchedule.Visible = rblWhen.SelectedValue == "Later";
            BindSummary();
        }

        // Validates the chosen date/time; returns null (and an error message) if it can't be used.
        DateTime? ParseSchedule(out string error)
        {
            error = null;
            DateTime now = DatabaseHelper.SouthAfricaNow();

            DateTime date;
            if (!DateTime.TryParseExact(txtScheduleDate.Text.Trim(), "yyyy-MM-dd", Inv, DateTimeStyles.None, out date))
            {
                error = "Please choose the date you want your order.";
                return null;
            }
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                error = "We're closed on weekends. Please choose a weekday (Monday to Friday).";
                return null;
            }
            if (date.Date > now.Date.AddDays(ScheduleMaxDaysAhead))
            {
                error = "You can schedule an order up to " + ScheduleMaxDaysAhead + " days ahead.";
                return null;
            }

            DateTime when = date.Date + TimeSpan.Parse(ddlScheduleTime.SelectedValue, Inv);
            if (when < now.AddMinutes(ScheduleLeadMinutes))
            {
                error = "Please choose a time at least " + ScheduleLeadMinutes + " minutes from now.";
                return null;
            }
            return when;
        }

        protected void ddlFulfilment_Changed(object sender, EventArgs e)
        {
            if (ddlFulfilment.SelectedValue == "Delivery"
                && string.IsNullOrWhiteSpace(txtAddress.Text)
                && Session["UserId"] != null)
            {
                txtAddress.Text = DatabaseHelper.GetUserAddress((int)Session["UserId"]);
            }
            pnlDelivery.Visible = ddlFulfilment.SelectedValue == "Delivery";
            BindSummary();
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Card must have passed the on-page check (number / expiry / security code)
            if (hfCardVerified.Value != "1")
            {
                lblError.Visible = true;
                lblError.Text = "Please add a valid card (number, expiry date and security code) before placing your order.";
                BindSummary();
                return;
            }

            if (ddlFulfilment.SelectedValue == "Delivery" && string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                lblError.Visible = true;
                lblError.Text = "Please enter a delivery address, or choose collection instead.";
                BindSummary();
                return;
            }

            // We only deliver within 5 km of the campus (distance isn't calculated - the customer confirms it)
            if (ddlFulfilment.SelectedValue == "Delivery" && !chkWithinRadius.Checked)
            {
                lblError.Visible = true;
                lblError.Text = "We only deliver to addresses within 5 km of the campus. Please confirm your address is within this area, or choose collection instead.";
                BindSummary();
                return;
            }

            // Scheduled order: validate the requested date/time before anything else happens
            DateTime? scheduledFor = null;
            if (rblWhen.SelectedValue == "Later")
            {
                string scheduleError;
                scheduledFor = ParseSchedule(out scheduleError);
                if (scheduledFor == null)
                {
                    lblError.Visible = true;
                    lblError.Text = scheduleError;
                    BindSummary();
                    return;
                }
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

                // R35 delivery fee (delivery orders only) is part of the total, so PayFast charges it too.
                decimal total = subtotal - discountAmount + CurrentDeliveryFee;
                decimal vat = Math.Round(total * 15m / 115m, 2);




                int orderId = DatabaseHelper.CreateOnlineOrder(
                    txtName.Text.Trim(), customerId, ddlFulfilment.SelectedValue,
                    ddlFulfilment.SelectedValue == "Delivery" ? txtAddress.Text.Trim() : null,
                    PaymentMethod, subtotal, vat, total, discountAmount,
                    string.IsNullOrWhiteSpace(txtSpecial.Text) ? null : txtSpecial.Text.Trim(),
                    scheduledFor);


                foreach (var line in lines)
                    DatabaseHelper.AddOnlineOrderItem(orderId, line.ItemID, line.Name, line.Quantity, line.Price);

                // Delivery orders get a one-time code the driver must collect on arrival
                // (shown + emailed to the customer on the confirmation page; Collection orders get none).
                if (ddlFulfilment.SelectedValue == "Delivery")
                    DeliveryOtp.Assign(orderId);

                // Tell the managers' mailbox about scheduled orders (never fails checkout).
                if (scheduledFor.HasValue)
                {
                    bool isDelivery = ddlFulfilment.SelectedValue == "Delivery";
                    string due = scheduledFor.Value.ToString("ddd d MMM, HH:mm", Inv);
                    DatabaseHelper.PostManagerMail("Scheduled order",
                        "Scheduled order #" + orderId + ": " + (isDelivery ? "deliver " : "collect ") + due,
                        "Customer: " + txtName.Text.Trim() + "\n" +
                        "Contact: " + txtPhone.Text.Trim() + "\n" +
                        (isDelivery ? "Deliver to: " + txtAddress.Text.Trim() + "\n" : "Collection at the counter\n") +
                        "When: " + scheduledFor.Value.ToString("dddd d MMMM yyyy, HH:mm", Inv) + "\n" +
                        "Payment: " + PaymentMethod + "\n" +
                        "Total: R" + total.ToString("0.00") + "\n" +
                        "Notes: " + (string.IsNullOrWhiteSpace(txtSpecial.Text) ? "(none)" : txtSpecial.Text.Trim()),
                        "~/Account/ManagerDashboard.aspx");
                }

                Session["Cart"] = null;

                // The card was already verified on this page, so the order is treated as paid straight
                // away - no redirect to PayFast. Mark it Paid and send the confirmation email.
                DatabaseHelper.TryMarkOrderPaid(orderId);
                EmailService.SendOrderConfirmation(orderId);

                // Remember which order was just placed so the confirmation pop-up only works for it.
                Session["JustPlacedOrderId"] = orderId;
                Response.Redirect("~/PaymentReturn.aspx?orderId=" + orderId, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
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