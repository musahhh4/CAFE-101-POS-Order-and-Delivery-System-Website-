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

            // Customer notification bell + manager mailbox (also PreRender, so "Mark as read" shows at once)
            liNotif.Visible = role == "Customer";
            if (role == "Customer") BindNotifications();

            bool isManager = role == "Manager" || role == "Owner";
            liMailbox.Visible = isManager;
            if (isManager) BindMailboxCount();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["Role"] as string;

            // Managers/Owners don't use the customer pages (Home, Menu, About, Contact, FAQ, Cart...):
            // if they land on one (old bookmark, logo click) they go to their own dashboard instead.
            if (role == "Manager" || role == "Owner") RedirectManagerFromCustomerPages();

            SetOpenStatus();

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
                        // "My account" opens the editable Manager profile page
                        // (the dashboard itself is reached from the nav / "Home").
                        lnkDashboard.NavigateUrl = "~/Account/ManagerProfile.aspx"; break;
                    case "DeliveryStaff":
                        lnkDashboard.NavigateUrl = "~/Account/DeliveryProfile.aspx"; break;
                    case "Customer":
                        lnkDashboard.NavigateUrl = "~/Account/CustomerDashboard.aspx"; break;
                    default: // Cashier, HeadChef - website has nothing for them
                        lnkDashboard.NavigateUrl = "~/StaffUseFES.aspx"; break;
                }
            }
        }

        // Open Now badge: Mon-Fri 07:00-17:00 South African time (same hours as the Contact page)
        void SetOpenStatus()
        {
            DateTime now = DatabaseHelper.SouthAfricaNow();
            bool weekday = now.DayOfWeek != DayOfWeek.Saturday && now.DayOfWeek != DayOfWeek.Sunday;
            bool open = weekday && now.TimeOfDay >= TimeSpan.FromHours(7) && now.TimeOfDay < TimeSpan.FromHours(17);

            brandLiveText.InnerText = open ? "Open now" : "Closed";
            if (!open) brandLive.Attributes["class"] = "brand-live closed";
        }

        void BindNotifications()
        {
            try
            {
                int uid = (int)Session["UserId"];
                int nid;
                if (int.TryParse(Request.QueryString["nid"], out nid))
                    DatabaseHelper.MarkNotificationRead(nid, uid);
                int unread = DatabaseHelper.GetUnreadNotificationCount(uid);
                lblNotifCount.Visible = unread > 0;
                lblNotifCount.Text = unread.ToString();

                var dt = DatabaseHelper.GetNotifications(uid, 5);
                rptNotifs.DataSource = dt;
                rptNotifs.DataBind();
                lblNotifEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Site.Master.BindNotifications", ex);
                liNotif.Visible = false;
            }
        }

        protected void lnkMarkRead_Click(object sender, EventArgs e)
        {
            DatabaseHelper.MarkNotificationsRead((int)Session["UserId"]);
            BindNotifications();
        }
        void BindMailboxCount()
        {
            try
            {
                int unread = DatabaseHelper.GetUnreadManagerMailCount();
                lblMailCount.Visible = unread > 0;
                lblMailCount.Text = unread.ToString();
            }
            catch (Exception ex)
            {
                Logger.LogError("Site.Master.BindMailboxCount", ex);
                liMailbox.Visible = false;
            }
        }

        // Builds the primary nav to match each role's real responsibilities:
        //  - Guest / Customer: full public site (Home, Menu, About, Contact, FAQ)
        //  - Manager / Owner: business tools (adds Employees, Reports; drops
        //    FAQ, which is a customer-support page, not a staff one)
        //  - Delivery Staff: ONLY the Delivery queue (Home and Contact are removed)
        //  - Cashier / HeadChef: Home, Contact, plus a link to the FES
        //    notice page, since their real work happens in the desktop app
        void ApplyRoleBasedNav(string role)
        {
            switch (role)
            {
                case "Manager":
                case "Owner":
                    // Manager nav: Dashboard, Menu items, Employees, Reports, Customers (+ mailbox icon).
                    // The customer pages (Home, Menu, About, Contact, FAQ) are removed.
                    liDashboard.Visible = true;
                    liMenuItems.Visible = true;
                    liHome.Visible = false;
                    liContact.Visible = false;
                    liMenu.Visible = false;   // managers don't order food, so no Menu tab
                    liAbout.Visible = false;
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
                    HideHomeAndContactLinks();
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

        // Customer-facing pages a manager has no use for. (ItemDetails is deliberately NOT listed:
        // the manager's mailbox "Open" link on older item-review messages points to it.)
        static readonly string[] ManagerBlockedPages =
        {
            "default.aspx", "menu.aspx", "about.aspx", "contact.aspx", "faq.aspx",
            "cart.aspx", "checkout.aspx", "trackorder.aspx", "orderhistory.aspx",
            "orderreview.aspx", "feedback.aspx"
        };

        void RedirectManagerFromCustomerPages()
        {
            string page = System.IO.Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath ?? "").ToLowerInvariant();
            if (Array.IndexOf(ManagerBlockedPages, page) >= 0)
                Response.Redirect("~/Account/ManagerDashboard.aspx");
        }

        // Removes the "Home" and "Contact" items from the top nav for delivery staff.
        // Done with a small script so the Site.Master markup does not need to change:
        // it finds the header/nav links whose text is exactly "Home" or "Contact"
        // and removes them (together with their <li> if they have one).
        void HideHomeAndContactLinks()
        {
            const string script = @"
(function () {
    function run() {
        var links = document.querySelectorAll('header a, nav a');
        for (var i = 0; i < links.length; i++) {
            var t = (links[i].textContent || '').trim().toLowerCase();
            if (t === 'home' || t === 'contact') {
                var li = links[i].closest('li');
                var target = li || links[i];
                target.parentNode.removeChild(target);
            }
        }
    }
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', run);
    else run();
})();";
            Page.ClientScript.RegisterStartupScript(GetType(), "hideHomeContact", script, true);
        }

        // Removes the ordering buttons ("Order now", "View menu", "Order for later") from
        // the page for Managers/Owners, who don't order food. Done with a small script so
        // Default.aspx and Site.Master markup do not need to change.
        void HideOrderingButtons()
        {
            const string script = @"
(function () {
    var unwanted = ['order now', 'view menu', 'order for later'];
    function run() {
        var els = document.querySelectorAll('a, button, input[type=button], input[type=submit]');
        for (var i = 0; i < els.length; i++) {
            var t = (els[i].textContent || els[i].value || '').replace(/\s+/g, ' ').trim().toLowerCase();
            for (var j = 0; j < unwanted.length; j++) {
                if (t.indexOf(unwanted[j]) !== -1 && t.length < 30) {
                    els[i].style.display = 'none';
                    break;
                }
            }
        }
    }
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', run);
    else run();
})();";
            Page.ClientScript.RegisterStartupScript(GetType(), "hideOrderButtons", script, true);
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