using System;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class About : System.Web.UI.Page
    {
        protected int MenuItemCount = 0;
        protected int CompletedOrders = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                MenuItemCount = DatabaseHelper.GetMenuItemCount();
                CompletedOrders = DatabaseHelper.GetCompletedOrderCount();
            }
            catch (Exception ex)
            {
                Cafe101Website.Code.Logger.LogError("About.aspx.cs", ex);
                // Stats are a nice-to-have on this page \u2014 fail quietly and show 0
                MenuItemCount = 0;
                CompletedOrders = 0;
            }
        }
    }
}
