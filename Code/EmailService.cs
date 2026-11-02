using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace Cafe101Website.Code
{
    // Sends real emails over HTTPS (port 443), which - unlike raw SMTP - is not blocked on university networks.
    //
    //   BREVO (used when Brevo:ApiKey is set - recommended): free plan, 300 emails/day. You verify ONE sender
    //     address by clicking a link in an email - no domain needed - and can then email ANY recipient.
    //   RESEND (fallback when no Brevo key is set): its free "onboarding@resend.dev" sender can only deliver to
    //     the email address of the Resend account owner, so it cannot reach other customers unless you own and
    //     verify a domain.
    //
    // Keys live in secrets.config (git-ignored) or in Azure "Application settings" - never in GitHub:
    //   Brevo:ApiKey       your Brevo API key
    //   Email:FromAddress  the sender address you verified in Brevo
    //   Email:FromName     shown to customers (default "Cafe101")
    public static class EmailService
    {
        static string Setting(string key) { return ConfigurationManager.AppSettings[key]; }
        static bool Real(string v) { return !string.IsNullOrWhiteSpace(v) && !v.StartsWith("PASTE", StringComparison.OrdinalIgnoreCase) && !v.StartsWith("your-", StringComparison.OrdinalIgnoreCase); }

        static string BrevoKey { get { return Setting("Brevo:ApiKey"); } }
        static string FromAddress { get { return Setting("Email:FromAddress"); } }
        static string FromName { get { return Setting("Email:FromName") ?? "Cafe101"; } }
        static string ResendKey { get { return Setting("Resend:ApiKey"); } }
        static string ResendFrom { get { return Setting("Resend:FromAddress") ?? "Cafe101 <onboarding@resend.dev>"; } }

        public static void SendStaffWelcomeEmail(string toAddress, string toName, string tempPassword)
        {
            string html =
                "<div style=\"font-family:Arial,sans-serif;max-width:480px;margin:0 auto;\">" +
                "<h2 style=\"color:#58301A;\">Café101</h2>" +
                "<p>Hi " + WebUtility.HtmlEncode(toName) + ",</p>" +
                "<p>Your staff account has been created.</p>" +
                "<p>Email: <b>" + WebUtility.HtmlEncode(toAddress) + "</b><br/>" +
                "Temporary password: <b style=\"font-family:monospace;font-size:16px;\">" +
                WebUtility.HtmlEncode(tempPassword) + "</b></p>" +
                "<p>Please log in and change your password right away.</p>" +
                "</div>";

            Send(toAddress, "Your Café101 staff account", html);
        }
        public static void SendPasswordResetEmail(string toAddress, string toName, string resetUrl)
        {
            string html =
                "<div style=\"font-family:Arial,sans-serif;max-width:480px;margin:0 auto;\">" +
                "<h2 style=\"color:#58301A;\">Cafe101</h2>" +
                "<p>Hi " + WebUtility.HtmlEncode(toName) + ",</p>" +
                "<p>We received a request to reset your Cafe101 password. Click the button below to choose a new one. " +
                "This link expires in 30 minutes.</p>" +
                "<p style=\"margin:28px 0;\"><a href=\"" + resetUrl + "\" " +
                "style=\"background:#C49A52;color:#120B05;padding:12px 28px;border-radius:30px;" +
                "text-decoration:none;font-weight:bold;\">Reset password</a></p>" +
                "<p style=\"color:#8A6F52;font-size:13px;\">If you didn't request this, you can safely ignore this email - " +
                "your password will not be changed.</p>" +
                "</div>";

            Send(toAddress, "Reset your Cafe101 password", html);
        }

        public static void SendCustomerWelcomeEmail(string toAddress, string toName, string tempPassword)
        {
            string baseUrl = ConfigurationManager.AppSettings["Site:BaseUrl"] ?? "";
            string html =
                "<div style=\"font-family:Arial,sans-serif;max-width:480px;margin:0 auto;\">" +
                "<h2 style=\"color:#58301A;\">Cafe101</h2>" +
                "<p>Hi " + WebUtility.HtmlEncode(toName) + ",</p>" +
                "<p>An account has been created for you at Cafe101. Use these details to log in:</p>" +
                "<p><strong>Email:</strong> " + WebUtility.HtmlEncode(toAddress) + "<br />" +
                "<strong>Temporary password:</strong> " + WebUtility.HtmlEncode(tempPassword) + "</p>" +
                "<p style=\"margin:28px 0;\"><a href=\"" + baseUrl.TrimEnd('/') + "/Login.aspx\" " +
                "style=\"background:#C49A52;color:#120B05;padding:12px 28px;border-radius:30px;" +
                "text-decoration:none;font-weight:bold;\">Log in</a></p>" +
                "<p style=\"color:#8A6F52;font-size:13px;\">For your security, please change your password " +
                "after you log in. If you weren't expecting this email, you can ignore it.</p>" +
                "</div>";

            Send(toAddress, "Your Cafe101 account", html);
        }

        public static void SendOrderStatusEmail(string toAddress, string toName, int orderId, string friendlyStatus)
        {
            if (string.IsNullOrWhiteSpace(toAddress)) return;

            string baseUrl = ConfigurationManager.AppSettings["Site:BaseUrl"] ?? "";
            string fl = (friendlyStatus ?? "").ToLowerInvariant();
            bool done = fl.Contains("delivered") || fl.Contains("collected");
            string html =
                "<div style=\"font-family:Arial,sans-serif;max-width:480px;margin:0 auto;\">" +
                "<h2 style=\"color:#58301A;\">Cafe101</h2>" +
                "<p>Hi " + WebUtility.HtmlEncode(toName) + ",</p>" +
                "<p>Your order <strong>#" + orderId + "</strong> is now: <strong>" +
                WebUtility.HtmlEncode(friendlyStatus) + "</strong>.</p>" +
                "<p style=\"margin:28px 0;\"><a href=\"" + baseUrl.TrimEnd('/') + "/TrackOrder.aspx?id=" + orderId + "\" " +
                "style=\"background:#C49A52;color:#120B05;padding:12px 28px;border-radius:30px;" +
                "text-decoration:none;font-weight:bold;\">Track your order</a></p>" +
                (done ? "<p>How was our service? <a href=\"" + baseUrl.TrimEnd('/') + "/OrderReview.aspx?id=" + orderId + "\">Rate your order</a> &mdash; it takes ten seconds.</p>" : "") +
                "</div>";

            Send(toAddress, "Your Cafe101 order #" + orderId + " is " + friendlyStatus, html);
        }

        // Throws on failure, so every caller's existing try/catch + Logger.LogError keeps working.
        static void Send(string toAddress, string subject, string html)
        {
            // .NET Framework 4.7.2 may not default to TLS 1.2 for outbound HTTPS.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            if (Real(BrevoKey))
            {
                if (!Real(FromAddress))
                    throw new InvalidOperationException("Email:FromAddress is not set. Put the sender address you verified in Brevo into secrets.config.");
                var brevo = new
                {
                    sender = new { name = FromName, email = FromAddress },
                    to = new[] { new { email = toAddress } },
                    subject = subject,
                    htmlContent = html
                };
                PostJson("https://api.brevo.com/v3/smtp/email", "api-key", BrevoKey, brevo, "Brevo");
                return;
            }

            if (Real(ResendKey))
            {
                var resend = new { from = ResendFrom, to = new[] { toAddress }, subject = subject, html = html };
                PostJson("https://api.resend.com/emails", "Authorization", "Bearer " + ResendKey, resend, "Resend");
                return;
            }

            throw new InvalidOperationException("No email provider is configured. Add Brevo:ApiKey and Email:FromAddress to secrets.config (see secrets.config.example).");
        }

        static void PostJson(string url, string authHeader, string authValue, object payload, string provider)
        {
            byte[] body = Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(payload));
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.Headers[authHeader] = authValue;
            request.ContentLength = body.Length;
            request.Timeout = 15000;

            using (var stream = request.GetRequestStream())
                stream.Write(body, 0, body.Length);

            try
            {
                using (request.GetResponse()) { } // 2xx = accepted; anything else throws below
            }
            catch (WebException wex)
            {
                string details = "";
                if (wex.Response != null)
                    using (var reader = new StreamReader(wex.Response.GetResponseStream()))
                        details = reader.ReadToEnd();
                throw new Exception(provider + " email request failed: " + wex.Message + (string.IsNullOrEmpty(details) ? "" : " | Response: " + details), wex);
            }
        }
    }
}
