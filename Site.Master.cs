using System;
using System.Collections.Generic;
using System.Linq;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        // The badge is filled in PreRender - AFTER any click handler on the page (add, update,
        // remove, reorder) has changed the cart. Doing it in Page_Load meant the number was
        // computed before the click was processed, so it was always one action behind.
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            string role = Session["Role"] as string;
            bool isStaff = role != null && role != "Customer";
            var cart = Session["Cart"] as List<CartItem>;
            int count = (!isStaff && cart != null) ? cart.Sum(c => c.Quantity) : 0;
            lblCartCount.Text = count.ToString();
            lblCartCount.Style["display"] = count > 0 ? "inline-block" : "none";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["Role"] as string;

            // Cart is a Customer-only concept - staff roles (Manager/Owner/
            // HeadChef/Cashier/DeliveryStaff) don't order food through the
            // site, so the Cart link is hidden for anyone logged in as staff.
            bool isStaff = role != null && role != "Customer";
            liCartLink.Visible = !isStaff;

            // Track Order is available only to authenticated customers.
            liTrackOrder.Visible = role == "Customer";

            ApplyRoleBasedNav(role);

            if (role != null)
            {
                phGuestLinks.Visible = false;
                phAccountLinks.Visible = true;

                string fullName = Session["FullName"]?.ToString() ?? "";
                string email = Session["Email"]?.ToString() ?? "";

                lblInitials.Text = GetInitials(fullName);
                lblFullName.Text = fullName;
                lblRoleEmail.Text = role + (string.IsNullOrEmpty(email) ? "" : " &middot; " + email);
                lnkDashboard.Text = "My account";

                switch (role)
                {
                    case "Manager":
                    case "Owner":
                        lnkDashboard.NavigateUrl = "~/Account/ManagerDashboard.aspx"; break;
                    case "DeliveryStaff":
                        lnkDashboard.NavigateUrl = "~/Account/DeliveryDashboard.aspx"; break;
                    case "Customer":
                        lnkDashboard.NavigateUrl = "~/Account/CustomerDashboard.aspx"; break;
                    default: // Cashier, HeadChef - website has nothing for them
                        lnkDashboard.NavigateUrl = "~/StaffUseFES.aspx"; break;
                }
            }
        }

        // Builds the primary nav to match each role's real responsibilities:
        //  - Guest / Customer: full public site (Home, Menu, About, Contact, FAQ)
        //  - Manager / Owner: business tools (adds Employees, Reports; drops
        //    FAQ, which is a customer-support page, not a staff one)
        //  - Delivery Staff: only what they need (Home, Contact, Delivery queue)
        //  - Cashier / HeadChef: same minimal set, plus a link to the FES
        //    notice page, since their real work happens in the desktop app
        void ApplyRoleBasedNav(string role)
        {
            switch (role)
            {
                case "Manager":
                case "Owner":
                    liMenu.Visible = true;
                    liAbout.Visible = true;
                    liFAQ.Visible = false;
                    liEmployees.Visible = true;
                    liReports.Visible = true;
                    liCustomers.Visible = true;
                    liDeliveryQueue.Visible = false;
                    liStaffPortal.Visible = false;
                    break;

                case "DeliveryStaff":
                    liMenu.Visible = false;
                    liAbout.Visible = false;
                    liFAQ.Visible = false;
                    liEmployees.Visible = false;
                    liCustomers.Visible = false;
                    liReports.Visible = false;
                    liDeliveryQueue.Visible = true;
                    liStaffPortal.Visible = false;
                    break;

                case "Cashier":
                case "HeadChef":
                    liMenu.Visible = false;
                    liAbout.Visible = false;
                    liFAQ.Visible = false;
                    liEmployees.Visible = false;
                    liReports.Visible = false;
                    liCustomers.Visible = false;
                    liDeliveryQueue.Visible = false;
                    liStaffPortal.Visible = true;
                    break;

                default: // Guest or Customer
                    liMenu.Visible = true;
                    liAbout.Visible = true;
                    liFAQ.Visible = true;
                    liEmployees.Visible = false;
                    liReports.Visible = false;
                    liCustomers.Visible = false;
                    liDeliveryQueue.Visible = false;
                    liStaffPortal.Visible = false;
                    break;
            }
        }

        // "Lungisani Mnyandu" -> "LM". Falls back to the first letter alone
        // (or "?") if the name is missing or has only one word.
        static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "?";
            var parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpper();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}
