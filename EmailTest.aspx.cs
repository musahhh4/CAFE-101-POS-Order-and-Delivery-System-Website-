using System;
using System.Net.Mail;
using System.Web;
using Cafe101Website.Code;

namespace Cafe101Website
{
    // Localhost-only helper for checking the email setup without the database.
    public partial class EmailTest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Never reachable on Azure or from another computer.
            if (!Request.IsLocal) throw new HttpException(404, "Not found");
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string to = (txtTo.Text ?? "").Trim();
            string result;
            try
            {
                new MailAddress(to);   // throws if it isn't a valid address
                result = EmailService.SendDiagnostics(to);
            }
            catch (FormatException) { result = "Please enter a valid email address."; }
            catch (Exception ex) { result = "Unexpected error: " + ex.Message; }
            litResult.Text = "<pre>" + HttpUtility.HtmlEncode(result) + "</pre>";
        }
    }
}
