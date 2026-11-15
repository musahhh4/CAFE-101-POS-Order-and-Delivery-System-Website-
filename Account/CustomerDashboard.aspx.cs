using System;
using System.Collections.Generic;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class CustomerDashboard : System.Web.UI.Page
    {
        // "Welcome," for a brand-new customer (no orders yet), "Welcome back," once they have ordered before
        protected string WelcomePrefix = "Welcome,";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Customer")) return;
            lblName.Text = Session["FullName"]?.ToString();
            // Rebind on every request (not just !IsPostBack) \u2014 same reason
            // as Menu.aspx.cs: the Cancel/Track links need the repeater's
            // control tree rebuilt before ItemCommand can route to them.
            BindOrders();
            BindFrequentItems();
        }

        void BindFrequentItems()
        {
            try
            {
                var dt = DatabaseHelper.GetFrequentItemsForCustomer((int)Session["UserId"], 4);
                pnlFrequent.Visible = dt.Rows.Count > 0;
                rptFrequent.DataSource = dt;
                rptFrequent.DataBind();
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.CustomerDashboard.BindFrequentItems", ex);
                pnlFrequent.Visible = false;
            }
        }

        protected void rptFrequent_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "AddToCart") return;

            var parts = e.CommandArgument.ToString().Split('|');
            int itemId = int.Parse(parts[0]);
            string name = parts[1];

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var existing = cart.Find(c => c.ItemID == itemId);
            int currentInCart = existing?.Quantity ?? 0;

            // Same live stock check as Menu.aspx.cs - must apply from the
            // first unit added here too, since this is a second, separate
            // add-to-cart entry point into the same cart. The price is
            // taken from this same lookup (the real, current menu price),
            // not from the CommandArgument, so a stale or corrupted price
            // can never make it into the cart from this entry point.
            var (price, stockQty, isAvailable) = DatabaseHelper.GetItemPricing(itemId);
            if (!isAvailable || stockQty <= 0)
            {
                lblReorderMsg.Visible = true;
                lblReorderMsg.CssClass = "alert alert-danger";
                lblReorderMsg.Text = name + " is no longer available.";
                return;
            }
            if (currentInCart >= stockQty)
            {
                lblReorderMsg.Visible = true;
                lblReorderMsg.CssClass = "alert alert-danger";
                lblReorderMsg.Text = $"Only {stockQty} of {name} left \u2014 that's already in your cart.";
                return;
            }

            if (existing != null) existing.Quantity++;
            else cart.Add(new CartItem { ItemID = itemId, Name = name, Price = price, Quantity = 1 });
            Session["Cart"] = cart;

            lblReorderMsg.Visible = true;
            lblReorderMsg.CssClass = "alert alert-success";
            lblReorderMsg.Text = name + " added to your cart.";
        }

        void BindOrders()
        {
            try
            {
                var dt = DatabaseHelper.GetOrdersForCustomer((int)Session["UserId"]);
                rptOrders.DataSource = dt;
                rptOrders.DataBind();
                lblEmpty.Visible = dt.Rows.Count == 0;
                WelcomePrefix = dt.Rows.Count == 0 ? "Welcome," : "Welcome back,";

                // Prompt for the newest completed order that still needs a service rating or item reviews.
                pnlRate.Visible = false;
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    if (Convert.ToInt32(row["CanReview"]) == 1)
                    {
                        pnlRate.Visible = true;
                        lblRateOrder.Text = row["OrderID"].ToString();
                        lnkRate.NavigateUrl = "~/OrderReview.aspx?id=" + row["OrderID"];
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.CustomerDashboard.aspx.cs", ex);
                lblEmpty.Visible = true;
                lblEmpty.Text = "We couldn't load your order history right now.";
            }
        }

        protected void rptOrders_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "CancelOrder") return;

            int orderId = int.Parse(e.CommandArgument.ToString());
            try
            {
                bool cancelled = DatabaseHelper.CancelOrder(orderId, (int)Session["UserId"], "Customer requested cancellation");
                lblCancelMsg.Visible = true;
                lblCancelMsg.CssClass = cancelled ? "alert alert-success" : "alert alert-danger";
                lblCancelMsg.Text = cancelled
                    ? $"Order #{orderId} has been cancelled."
                    : $"Order #{orderId} could not be cancelled \u2014 it may already be in preparation.";
            }
            catch (Exception ex)
            {
                Logger.LogError("Account.CustomerDashboard.CancelOrder", ex);
                lblCancelMsg.Visible = true;
                lblCancelMsg.CssClass = "alert alert-danger";
                lblCancelMsg.Text = "We couldn't cancel that order right now. Please try again shortly.";
            }
            BindOrders();
        }
    }
}
