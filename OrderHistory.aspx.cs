using System;
using System.Data;
using System.Web.UI.WebControls;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class OrderHistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Customers only - and orders are always looked up by the
            // logged-in customer's own UserId from the session, never from
            // the URL, so nobody can view someone else's history.
            if (!AccessControl.Require(this, "Customer")) return;

            // Rebind every request so the repeater's control tree exists
            // (same pattern as CustomerDashboard).
            BindOrders();
        }

        void BindOrders()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetOrdersForCustomer((int)Session["UserId"]);
                rptOrders.DataSource = dt;
                rptOrders.DataBind();

                lblEmpty.Visible = dt.Rows.Count == 0;
                lblSummary.Text = dt.Rows.Count == 0
                    ? "Everything you've ordered will show up here."
                    : dt.Rows.Count + " order" + (dt.Rows.Count == 1 ? "" : "s") + " placed, newest first";
            }
            catch (Exception ex)
            {
                Logger.LogError("OrderHistory.BindOrders", ex);
                if (ex.InnerException != null) Logger.LogError("OrderHistory.BindOrders (inner)", ex.InnerException);
                lblEmpty.Visible = true;
                lblEmpty.Text = "We couldn't load your order history right now.";
            }
        }

        protected void rptOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            var row = (DataRowView)e.Item.DataItem;
            var rptItems = (Repeater)e.Item.FindControl("rptItems");
            try
            {
                rptItems.DataSource = DatabaseHelper.GetOrderHistoryItems(Convert.ToInt32(row["OrderID"]));
                rptItems.DataBind();
            }
            catch (Exception ex)
            {
                // One order's items failing must not hide the whole history.
                Logger.LogError("OrderHistory.LoadItems (order " + row["OrderID"] + ")", ex);
            }
        }
    }
}
