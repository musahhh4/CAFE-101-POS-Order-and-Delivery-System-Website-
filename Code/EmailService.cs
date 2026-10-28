using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace Cafe101Website.Code
{
    // Sends real emails via Resend's HTTP API (api.resend.com) instead of
    // raw SMTP. This project originally used System.Net.Mail.SmtpClient,
    // which works everywhere except one very common environment: a
    // university/campus network that blocks outbound SMTP ports (25, 465,
    // 587) to stop spam - which is exactly the environment this project
    // runs in. Resend's API is a plain HTTPS POST to port 443, the same
    // port ordinary web browsing uses, so it isn't affected by that block.
    //
    // Setup: sign up free at resend.com, copy your API key, and set
    // Resend:ApiKey in Web.config. No domain verification is required to
    // send from onboarding@resend.dev to any real recipient - that's
    // specifically why Resend was chosen over alternatives that restrict
    // free-tier sending to only the account owner's own address.
    public static class EmailService
    {
        static string ApiKey => ConfigurationManager.AppSettings["Resend:ApiKey"];
        static string FromAddress => ConfigurationManager.AppSettings["Resend:FromAddress"] ?? "Cafe101 <onboarding@resend.dev>";
        const string ApiUrl = "https://api.resend.com/emails";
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

        // Does the actual HTTPS POST to Resend. Throws on failure (same
        // contract as the old SmtpClient-based version), so every existing
        // caller's try/catch + Logger.LogError keeps working unchanged.
        static void Send(string toAddress, string subject, string html)
        {
            if (string.IsNullOrWhiteSpace(ApiKey) || ApiKey == "your-resend-api-key")
                throw new InvalidOperationException("Resend:ApiKey is not configured in Web.config - sign up at resend.com and paste your API key in.");

            // .NET Framework 4.7.2 doesn't always default to TLS 1.2 for
            // outbound HTTPS calls depending on OS/registry settings, and
            // modern APIs like Resend require it - forcing it explicitly
            // avoids a confusing "could not establish trust relationship"
            // or connection failure that has nothing to do with the API key.
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var payload = new
            {
                from = FromAddress,
                to = new[] { toAddress },
                subject = subject,
                html = html
            };

            var serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(payload);
            byte[] body = Encoding.UTF8.GetBytes(json);

            var request = (HttpWebRequest)WebRequest.Create(ApiUrl);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers["Authorization"] = "Bearer " + ApiKey;
            request.ContentLength = body.Length;
            request.Timeout = 15000;

            using (var stream = request.GetRequestStream())
                stream.Write(body, 0, body.Length);

            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    // 200/201 = accepted by Resend. Anything else would have
                    // already thrown a WebException, caught below.
                }
            }
            catch (WebException wex)
            {
                string details = "";
                if (wex.Response != null)
                {
                    using (var reader = new StreamReader(wex.Response.GetResponseStream()))
                        details = reader.ReadToEnd();
                }
                throw new Exception("Resend API request failed: " + wex.Message + (string.IsNullOrEmpty(details) ? "" : " | Response: " + details), wex);
            }
        }
    }
}
