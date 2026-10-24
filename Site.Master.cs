using System;
using System.Collections.Generic;
using System.Linq;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["Role"] as string;

            SetOpenStatus();

            // Cart is a Customer-only concept - staff roles (Manager/Owner/
            // HeadChef/Cashier/DeliveryStaff) don't order food through the
            // site, so the Cart link is hidden for anyone logged in as staff.
            bool isStaff = role != null && role != "Customer";
            liCartLink.Visible = !isStaff;

            var cart = Session["Cart"] as List<CartItem>;
            if (!isStaff && cart != null && cart.Count > 0)
            {
                lblCartCount.Visible = true;
                lblCartCount.Text = cart.Sum(c => c.Quantity).ToString();
            }

            ApplyRoleBasedNav(role);

            liNotif.Visible = role == "Customer";
            if (role == "Customer") BindNotifications();

            bool isManager = role == "Manager" || role == "Owner";
            liMailbox.Visible = isManager;
            if (isManager) BindMailboxCount();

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
                    liDeliveryQueue.Visible = false;
                    liStaffPortal.Visible = false;
                    break;

                case "DeliveryStaff":
                    liMenu.Visible = false;
                    liAbout.Visible = false;
                    liFAQ.Visible = false;
                    liEmployees.Visible = false;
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
                    liDeliveryQueue.Visible = false;
                    liStaffPortal.Visible = true;
                    break;

                default: // Guest or Customer
                    liMenu.Visible = true;
                    liAbout.Visible = true;
                    liFAQ.Visible = true;
                    liEmployees.Visible = false;
                    liReports.Visible = false;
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

        // Mon-Fri 07:00-17:00 (South African time), closed weekends - matches the Contact page
        void SetOpenStatus()
        {
            DateTime now;
            try { now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("South Africa Standard Time")); }
            catch { now = DateTime.Now; }

            bool weekday = now.DayOfWeek != DayOfWeek.Saturday && now.DayOfWeek != DayOfWeek.Sunday;
            bool open = weekday && now.TimeOfDay >= TimeSpan.FromHours(7) && now.TimeOfDay < TimeSpan.FromHours(17);

            brandLiveText.InnerText = open ? "Open now" : "Closed";
            if (!open) brandLive.Attributes["class"] = "brand-live closed";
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

        void BindNotifications()
        {
            try
            {
                int uid = (int)Session["UserId"];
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

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}