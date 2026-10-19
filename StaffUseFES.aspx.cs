using System;

namespace Cafe101Website
{
    public partial class StaffUseFES : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblRole.Text = Session["Role"]?.ToString() ?? "staff";
            // Clear the session \u2014 this page is informational, not a dashboard,
            // so there's nothing for this role to "stay logged into".
            Session.Clear();
        }
    }
}
