using System;
using System.Web.UI;

namespace Cafe101Website.Code
{
    // Centralised access control so every private page enforces the
    // same rule set, rather than each page re-implementing its own
    // check (a common source of accidental unauthorised-access bugs).
    public static class AccessControl
    {
        // Call at the top of Page_Load on every restricted page.
        // allowedRoles is the set of Session["Role"] values permitted.
        public static bool Require(Page page, params string[] allowedRoles)
        {
            var session = page.Session;
            if (session["Role"] == null)
            {
                page.Response.Redirect("~/Login.aspx?returnUrl=" + page.Request.Url.AbsolutePath);
                return false;
            }

            string role = session["Role"].ToString();
            foreach (var r in allowedRoles)
                if (r == role) return true;

            // Logged in, but wrong role \u2014 do not reveal page content
            page.Response.Redirect("~/AccessDenied.aspx");
            return false;
        }
    }
}
