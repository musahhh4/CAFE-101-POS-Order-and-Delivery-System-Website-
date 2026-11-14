using System;
using System.Configuration;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail.Text.Trim();

            try
            {
                var token = DatabaseHelper.GeneratePasswordResetToken(email);

                if (token.HasValue)
                {
                    string baseUrl = ConfigurationManager.AppSettings["Site:BaseUrl"];
                    if (string.IsNullOrEmpty(baseUrl))
                        baseUrl = Request.Url.GetLeftPart(UriPartial.Authority) + Request.ApplicationPath.TrimEnd('/') + "/";
                    string resetUrl = baseUrl.TrimEnd('/') + "/ResetPassword.aspx?token=" + token.Value;

                    string name = DatabaseHelper.GetNameForEmail(email) ?? "there";
                    // Background send: the page answers straight away. If it fails, see App_Data/error.log.
                    EmailService.SendPasswordResetEmailInBackground(email, name, resetUrl);
                }
                // If the email isn't recognised, token is null and nothing is
                // sent - but the page shows the exact same success message
                // either way, so this form can't be used to probe which
                // emails have an account.
            }
            catch (Exception ex)
            {
                // Covers both DB errors AND SMTP failures (wrong credentials,
                // host unreachable, etc.) - the person still sees a normal
                // "check your inbox" message; the real cause goes to the log
                // for whoever is maintaining the site.
                Logger.LogError("ForgotPassword.aspx.cs", ex);

                // TEMPORARY: while getting SMTP working, also show the exact
                // exception right on the page instead of requiring a trip
                // into App_Data/error.log. Controlled by a Web.config switch
                // so it's a one-line change to turn off once email works -
                // this should NEVER be left on for a real deployment, since
                // exception details can leak sensitive info to a visitor.
                if (ConfigurationManager.AppSettings["Debug:ShowEmailErrors"] == "true")
                {
                    pnlDebug.Visible = true;
                    lblDebugError.Text = ex.GetType().Name + ": " + ex.Message +
                        (ex.InnerException != null ? " -- Inner: " + ex.InnerException.Message : "");
                }
            }

            pnlRequest.Visible = false;
            pnlResult.Visible = true;
        }
    }
}
