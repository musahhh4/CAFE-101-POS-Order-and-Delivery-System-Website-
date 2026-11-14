using System;
using Cafe101Website.Code;

namespace Cafe101Website.Account
{
    public partial class ManagerDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControl.Require(this, "Manager", "Owner")) return;
            // Must rebind every request \u2014 see the note in Menu.aspx.cs for why
            // this can't be guarded by !IsPostBack (breaks the Advance buttons).
            LoadDashboard();
        }

        void LoadDashboard()
        {
            try
            {
                lblSales.Text = DatabaseHelper.GetTodaySales().ToString("0.00");
                lblOrders.Text = DatabaseHelper.GetTodayOrderCount().ToString();
                lblActive.Text = DatabaseHelper.GetActiveOrderCount().ToString();

                var lowStock = DatabaseHelper.GetLowStockItems();
                lblLowStockCount.Text = lowStock.Rows.Count.ToString();
                rptLowStock.DataSource = lowStock;
                rptLowStock.DataBind();
                lblNoLowStock.Visible = lowStock.Rows.Count == 0;

                var top = DatabaseHelper.GetTopSellersToday();
                rptTopSellers.DataSource = top;
                rptTopSellers.DataBind();
                lblNoSales.Visible = top.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("Account.ManagerDashboard.aspx.cs", ex);
                lblSales.Text = "\u2014"; lblOrders.Text = "\u2014"; lblActive.Text = "\u2014"; lblLowStockCount.Text = "\u2014";
            }
        }
    }
}