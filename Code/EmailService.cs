using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace Cafe101Website.Code
{
    // ------------------------------------------------------------------------------------------
    //  EMAIL
    //  Every email uses one branded layout (dark coffee header, gold accents, cream body) so
    //  the messages look like the website.
    //
    //  PROVIDERS - tried in this order, falling back automatically if one fails:
    //    1. SMTP  (Email:Provider = Smtp)   Gmail's own server + an App Password. Best deliverability
    //             without owning a domain, because the mail really is sent by Gmail from that address.
    //             NOTE: many campus networks block SMTP ports, so on campus Wi-Fi this can time out;
    //             Azure allows port 587, so it works for the hosted demo.
    //    2. BREVO   HTTPS API (port 443, never blocked). Free plan. With a free @gmail.com sender,
    //             Outlook/Yahoo recipients may reject or spam it - best with a domain you authenticate.
    //    3. RESEND  only when Email:Provider = Resend (its free sender only reaches its owner).
    //
    //  Keys live in secrets.config (git-ignored) or Azure "Application settings" - never in GitHub.
    // ------------------------------------------------------------------------------------------
    public static class EmailService
    {
        // ---------- settings ----------
        static string Setting(string key) { return ConfigurationManager.AppSettings[key]; }
        static bool Real(string v)
        {
            return !string.IsNullOrWhiteSpace(v)
                && !v.StartsWith("PASTE", StringComparison.OrdinalIgnoreCase)
                && !v.StartsWith("your-", StringComparison.OrdinalIgnoreCase);
        }
        static string FromName { get { return Real(Setting("Email:FromName")) ? Setting("Email:FromName") : "Caf\u00e9101"; } }
        static string BaseUrl() { return (Setting("Site:BaseUrl") ?? "").TrimEnd('/'); }

        static bool Configured(string provider)
        {
            switch (provider)
            {
                case "smtp": return Real(Setting("Smtp:User")) && Real(Setting("Smtp:Password"));
                case "brevo": return Real(Setting("Brevo:ApiKey")) && Real(Setting("Email:FromAddress"));
                case "resend": return Real(Setting("Resend:ApiKey"));
                default: return false;
            }
        }

        public static bool IsConfigured { get { return ProviderOrder().Count > 0; } }

        static List<string> ProviderOrder()
        {
            var order = new List<string>();
            string primary = (Setting("Email:Provider") ?? "").Trim().ToLowerInvariant();
            if ((primary == "smtp" || primary == "brevo" || primary == "resend") && Configured(primary)) order.Add(primary);
            if (!order.Contains("smtp") && Configured("smtp")) order.Add("smtp");
            if (!order.Contains("brevo") && Configured("brevo")) order.Add("brevo");
            return order;
        }

        // ---------- sending (throws if every configured provider fails) ----------
        static void Send(string toAddress, string subject, string html)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var providers = ProviderOrder();
            if (providers.Count == 0)
                throw new InvalidOperationException("No email provider is configured. Copy secrets.config.example to secrets.config and fill it in (or set the same names in Azure Application settings).");

            var errors = new List<string>();
            foreach (string p in providers)
            {
                try
                {
                    if (p == "smtp") SendSmtp(toAddress, subject, html);
                    else if (p == "brevo") SendBrevo(toAddress, subject, html);
                    else SendResend(toAddress, subject, html);
                    return;
                }
                catch (Exception ex) { errors.Add(p + ": " + ex.Message); }
            }
            throw new Exception("Email could not be sent. " + string.Join(" | ", errors.ToArray()));
        }

        // When the mail port turns out to be blocked (campus Wi-Fi), remember it for a minute so the
        // next emails skip straight to the fallback instead of each waiting for a timeout.
        static DateTime _smtpBlockedUntil = DateTime.MinValue;

        // Windows waits ~20 seconds to give up on a blocked port, and SmtpClient.Timeout does not cover
        // that connect step - so test the port ourselves first, with a short limit.
        static bool CanReach(string host, int port, int milliseconds)
        {
            try
            {
                using (var tcp = new TcpClient())
                {
                    IAsyncResult ar = tcp.BeginConnect(host, port, null, null);
                    if (!ar.AsyncWaitHandle.WaitOne(milliseconds)) return false;
                    tcp.EndConnect(ar);
                    return true;
                }
            }
            catch { return false; }
        }

        static void SendSmtp(string to, string subject, string html)
        {
            string user = Setting("Smtp:User");
            string pass = Setting("Smtp:Password");
            int port;
            if (!int.TryParse(Setting("Smtp:Port"), out port)) port = 587;
            string host = Real(Setting("Smtp:Host")) ? Setting("Smtp:Host") : "smtp.gmail.com";

            if (DateTime.Now < _smtpBlockedUntil)
                throw new Exception("Cannot reach " + host + ":" + port + " (this network blocks outgoing mail - try a phone hotspot, or run it on Azure).");
            if (!CanReach(host, port, 3000))
            {
                _smtpBlockedUntil = DateTime.Now.AddMinutes(1);
                throw new Exception("Cannot reach " + host + ":" + port + " (this network blocks outgoing mail - try a phone hotspot, or run it on Azure).");
            }

            using (var client = new SmtpClient(host, port))
            using (var msg = new MailMessage())
            {
                client.EnableSsl = true;
                client.Timeout = 8000;   // a blocked port should fail fast so the next provider can take over
                client.Credentials = new NetworkCredential(user, pass.Replace(" ", ""));   // app passwords are displayed in 4 groups
                msg.From = new MailAddress(user, FromName, Encoding.UTF8);                  // Gmail only sends as the signed-in account
                msg.To.Add(new MailAddress(to));
                msg.Subject = subject;
                msg.SubjectEncoding = Encoding.UTF8;
                msg.Body = html;
                msg.BodyEncoding = Encoding.UTF8;
                msg.IsBodyHtml = true;
                client.Send(msg);
            }
        }

        static void SendBrevo(string to, string subject, string html)
        {
            var payload = new
            {
                sender = new { name = FromName, email = Setting("Email:FromAddress") },
                to = new[] { new { email = to } },
                subject = subject,
                htmlContent = html
            };
            PostJson("https://api.brevo.com/v3/smtp/email", "api-key", Setting("Brevo:ApiKey"), payload, "Brevo");
        }

        static void SendResend(string to, string subject, string html)
        {
            string from = Real(Setting("Resend:FromAddress")) ? Setting("Resend:FromAddress") : "Cafe101 <onboarding@resend.dev>";
            var payload = new { from = from, to = new[] { to }, subject = subject, html = html };
            PostJson("https://api.resend.com/emails", "Authorization", "Bearer " + Setting("Resend:ApiKey"), payload, "Resend");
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
                throw new Exception(provider + " request failed: " + wex.Message + (string.IsNullOrEmpty(details) ? "" : " - " + details), wex);
            }
        }

        // Used by EmailTest.aspx (localhost only): tries EACH configured provider on its own and reports
        // exactly what happened, so "email doesn't work" turns into a specific, fixable reason.
        public static string SendDiagnostics(string to)
        {
            _smtpBlockedUntil = DateTime.MinValue;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var sb = new StringBuilder();
            var all = new[] { "smtp", "brevo", "resend" };
            var configured = new List<string>();
            foreach (string p in all) if (Configured(p)) configured.Add(p);

            sb.AppendLine("Providers configured: " + (configured.Count == 0 ? "NONE" : string.Join(", ", configured.ToArray())));
            sb.AppendLine("Email:Provider setting: " + (Setting("Email:Provider") ?? "(not set)"));
            if (Real(Setting("Smtp:User"))) sb.AppendLine("Gmail account in use: " + Setting("Smtp:User"));
            sb.AppendLine();
            if (configured.Count == 0)
            {
                sb.AppendLine("Nothing to try. secrets.config must sit next to Web.config (not secrets.config.txt) with the");
                sb.AppendLine("Smtp:User and Smtp:Password lines filled in (or the Brevo ones).");
                return sb.ToString();
            }

            string subject = "Caf\u00e9101 email test";
            foreach (string p in configured)
            {
                string html = Layout("Email test", "Email is working",
                    P("If you can read this, the <strong>" + Enc(p.ToUpperInvariant()) + "</strong> email setup works.") +
                    Small("Sent from EmailTest.aspx on your own computer."), "Test message.");
                DateTime started = DateTime.Now;
                try
                {
                    if (p == "smtp") SendSmtp(to, subject, html);
                    else if (p == "brevo") SendBrevo(to, subject, html);
                    else SendResend(to, subject, html);
                    sb.AppendLine(p.ToUpperInvariant() + ": SENT OK (" + (int)(DateTime.Now - started).TotalMilliseconds + " ms) - check the inbox and Spam folder of " + to);
                }
                catch (Exception ex)
                {
                    sb.AppendLine(p.ToUpperInvariant() + ": FAILED (" + (int)(DateTime.Now - started).TotalMilliseconds + " ms)");
                    sb.AppendLine("    " + ex.Message);
                }
            }
            return sb.ToString();
        }

        // Runs slow work (the network call to the mail server) off the page's thread so a customer
        // is never kept waiting on an email. Failures go to App_Data/error.log.
        static void RunInBackground(string what, Action work)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { work(); }
                catch (Exception ex) { Logger.LogError("EmailService." + what, ex); }
            });
        }

        // =====================================================================================
        //  BRANDED LAYOUT
        // =====================================================================================
        const string Gold = "#C49A52", GoldBright = "#E8C077", Dark = "#1C1410", Ink = "#2B1A0E",
                     Muted = "#7A634B", Paper = "#FBF7F0", PageBg = "#EFE7DA", BoxBg = "#F3EADB";

        static string Enc(string s) { return WebUtility.HtmlEncode(s ?? ""); }

        static string P(string html)
        {
            return "<p style=\"margin:0 0 14px;font-size:15px;line-height:1.65;color:" + Ink + ";\">" + html + "</p>";
        }

        static string Small(string html)
        {
            return "<p style=\"margin:0 0 12px;font-size:12.5px;line-height:1.6;color:" + Muted + ";\">" + html + "</p>";
        }

        static string Box(string html)
        {
            return "<div style=\"background:" + BoxBg + ";border-left:4px solid " + Gold + ";border-radius:6px;padding:14px 16px;margin:0 0 18px;font-size:14px;line-height:1.75;color:" + Ink + ";\">" + html + "</div>";
        }

        static string Pill(string text)
        {
            return "<span style=\"display:inline-block;background:" + Gold + ";color:#120B05;font-size:12px;font-weight:bold;letter-spacing:1px;text-transform:uppercase;padding:5px 14px;border-radius:30px;\">" + Enc(text) + "</span>";
        }

        static string Button(string url, string text)
        {
            if (string.IsNullOrEmpty(url)) return "";
            return "<table role=\"presentation\" cellpadding=\"0\" cellspacing=\"0\" style=\"margin:22px 0 26px;\"><tr>" +
                   "<td align=\"center\" bgcolor=\"" + Gold + "\" style=\"border-radius:30px;\">" +
                   "<a href=\"" + Enc(url) + "\" style=\"display:inline-block;padding:14px 36px;font-size:15px;font-weight:bold;color:#120B05;text-decoration:none;border-radius:30px;\">" + Enc(text) + "</a>" +
                   "</td></tr></table>";
        }

        static string Layout(string preheader, string heading, string inner, string footNote)
        {
            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"></head>");
            sb.Append("<body style=\"margin:0;padding:0;background:" + PageBg + ";\">");
            sb.Append("<div style=\"display:none;max-height:0;overflow:hidden;opacity:0;color:" + PageBg + ";\">" + Enc(preheader) + "</div>");
            sb.Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"background:" + PageBg + ";\"><tr><td align=\"center\" style=\"padding:26px 12px;\">");
            sb.Append("<table role=\"presentation\" width=\"600\" cellpadding=\"0\" cellspacing=\"0\" style=\"width:100%;max-width:600px;background:" + Paper + ";border-radius:14px;overflow:hidden;font-family:'Segoe UI',Arial,sans-serif;\">");

            // header: dark coffee band + gold rule
            sb.Append("<tr><td align=\"center\" style=\"background:" + Dark + ";padding:32px 20px 26px;border-bottom:3px solid " + Gold + ";\">");
            sb.Append("<div style=\"font-family:Georgia,'Times New Roman',serif;font-size:30px;font-weight:bold;letter-spacing:7px;color:" + GoldBright + ";\">CAF&Eacute; 101</div>");
            sb.Append("<div style=\"font-size:11px;letter-spacing:3px;color:#B6A088;margin-top:8px;text-transform:uppercase;\">UKZN Westville Campus</div>");
            sb.Append("</td></tr>");

            // body
            sb.Append("<tr><td style=\"padding:34px 36px 12px;\">");
            sb.Append("<h1 style=\"margin:0 0 16px;font-size:24px;line-height:1.3;font-weight:600;color:" + Ink + ";\">" + heading + "</h1>");
            sb.Append(inner);
            sb.Append("</td></tr>");

            // footer
            sb.Append("<tr><td align=\"center\" style=\"background:" + Dark + ";padding:22px 24px;font-size:12px;line-height:1.7;color:#B6A088;\">");
            sb.Append("<div style=\"color:" + GoldBright + ";font-weight:bold;letter-spacing:2px;\">CAF&Eacute; 101</div>");
            sb.Append("UKZN Westville Campus, Durban &middot; Mon&ndash;Fri 07:00&ndash;17:00 &middot; 031 123 4567");
            if (!string.IsNullOrEmpty(footNote)) sb.Append("<div style=\"margin-top:8px;color:#8F7B66;\">" + footNote + "</div>");
            sb.Append("</td></tr>");

            sb.Append("</table></td></tr></table></body></html>");
            return sb.ToString();
        }

        static string Money(decimal v) { return "R" + v.ToString("0.00", CultureInfo.InvariantCulture); }

        static string FirstName(string name)
        {
            string n = (name ?? "").Trim();
            int i = n.IndexOf(' ');
            return i > 0 ? n.Substring(0, i) : (n.Length > 0 ? n : "there");
        }

        // =====================================================================================
        //  ACCOUNT EMAILS
        // =====================================================================================
        public static void SendPasswordResetEmail(string toAddress, string toName, string resetUrl)
        {
            string inner =
                P("Hi " + Enc(FirstName(toName)) + ",") +
                P("We received a request to reset your Caf&eacute;101 password. Choose a new one with the button below &mdash; the link works for <strong>30 minutes</strong>.") +
                Button(resetUrl, "Choose a new password") +
                Small("Button not working? Copy this link into your browser:<br/><a href=\"" + Enc(resetUrl) + "\" style=\"color:" + Muted + ";word-break:break-all;\">" + Enc(resetUrl) + "</a>") +
                Small("If you didn't ask for this, you can safely ignore this email &mdash; your password won't change.");
            Send(toAddress, "Reset your Caf\u00e9101 password",
                Layout("Choose a new password - the link works for 30 minutes.", "Reset your password", inner, "You received this because a password reset was requested for your account."));
        }

        // The "forgot password" page shows the same message whatever happens, so there is no reason to make
        // the visitor wait for the mail server. Sent in the background; a failure goes to App_Data/error.log.
        public static void SendPasswordResetEmailInBackground(string toAddress, string toName, string resetUrl)
        {
            RunInBackground("PasswordReset", delegate { SendPasswordResetEmail(toAddress, toName, resetUrl); });
        }

        public static void SendStaffWelcomeEmail(string toAddress, string toName, string tempPassword)
        {
            string login = BaseUrl().Length > 0 ? BaseUrl() + "/Login.aspx" : "";
            string inner =
                P("Hi " + Enc(FirstName(toName)) + ",") +
                P("Your Caf&eacute;101 staff account is ready. Sign in with these details:") +
                Box("<strong>Email:</strong> " + Enc(toAddress) + "<br/><strong>Temporary password:</strong> <span style=\"font-family:Consolas,monospace;font-size:16px;background:#fff;padding:2px 8px;border-radius:4px;\">" + Enc(tempPassword) + "</span>") +
                Button(login, "Sign in") +
                Small("For your security, please change this password as soon as you sign in.");
            Send(toAddress, "Your Caf\u00e9101 staff account",
                Layout("Your staff account is ready.", "Welcome to the team", inner, "You received this because a staff account was created for you."));
        }

        public static void SendCustomerWelcomeEmail(string toAddress, string toName, string tempPassword)
        {
            string login = BaseUrl().Length > 0 ? BaseUrl() + "/Login.aspx" : "";
            string inner =
                P("Hi " + Enc(FirstName(toName)) + ",") +
                P("An account has been created for you at Caf&eacute;101. Use these details to sign in and start ordering:") +
                Box("<strong>Email:</strong> " + Enc(toAddress) + "<br/><strong>Temporary password:</strong> <span style=\"font-family:Consolas,monospace;font-size:16px;background:#fff;padding:2px 8px;border-radius:4px;\">" + Enc(tempPassword) + "</span>") +
                Button(login, "Sign in") +
                Small("For your security, please change your password after you sign in. If you weren't expecting this email, you can ignore it.");
            Send(toAddress, "Welcome to Caf\u00e9101",
                Layout("Your account is ready.", "Welcome to Caf&eacute;101", inner, "You received this because an account was created for you."));
        }

        // =====================================================================================
        //  ORDER EMAILS
        // =====================================================================================
        // Order summary: fulfilment details, items and totals.
        static string OrderSummary(DataRow o, int orderId)
        {
            bool delivery = o["OrderType"].ToString() == "Delivery";
            decimal subtotal = Convert.ToDecimal(o["Subtotal"]);
            decimal discount = Convert.ToDecimal(o["DiscountAmount"]);
            decimal total = Convert.ToDecimal(o["TotalAmount"]);
            decimal fee = delivery ? total - (subtotal - discount) : 0m;
            if (fee < 0.005m) fee = 0m;
            bool paid = o["PaymentStatus"].ToString() == "Paid";
            string payment = o["PaymentMethod"].ToString();

            string when = "As soon as possible";
            if (o["ScheduledFor"] != DBNull.Value)
                when = Convert.ToDateTime(o["ScheduledFor"]).ToString("dddd d MMMM, HH:mm", CultureInfo.InvariantCulture);

            string address = o["DeliveryAddress"].ToString();
            string details =
                "<strong>" + (delivery ? "Delivery" : "Collection at the counter") + "</strong><br/>" +
                "When: " + Enc(when) +
                (delivery && address.Length > 0 ? "<br/>To: " + Enc(address) : "") +
                "<br/>Payment: " + Enc(payment) + (paid ? " &mdash; paid" : (payment == "Online Payment" ? "" : " &mdash; pay on " + (delivery ? "delivery" : "collection")));

            var rows = new StringBuilder();
            foreach (DataRow it in DatabaseHelper.GetOrderHistoryItems(orderId).Rows)
                rows.Append("<tr><td style=\"padding:9px 0;border-bottom:1px solid #E6DAC6;font-size:14px;color:" + Ink + ";\">" + Enc(it["ItemName"].ToString()) + " <span style=\"color:" + Muted + ";\">&times; " + it["Quantity"] + "</span></td>" +
                            "<td align=\"right\" style=\"padding:9px 0;border-bottom:1px solid #E6DAC6;font-size:14px;color:" + Ink + ";\">" + Money(Convert.ToDecimal(it["LineTotal"])) + "</td></tr>");
            if (discount > 0)
                rows.Append("<tr><td style=\"padding:9px 0;font-size:14px;color:#2F7A3D;\">Discount</td><td align=\"right\" style=\"padding:9px 0;font-size:14px;color:#2F7A3D;\">-" + Money(discount) + "</td></tr>");
            if (fee > 0)
                rows.Append("<tr><td style=\"padding:9px 0;font-size:14px;color:" + Ink + ";\">Delivery fee</td><td align=\"right\" style=\"padding:9px 0;font-size:14px;color:" + Ink + ";\">" + Money(fee) + "</td></tr>");
            rows.Append("<tr><td style=\"padding:14px 0 4px;font-size:17px;font-weight:bold;color:" + Ink + ";\">Total <span style=\"font-size:11px;font-weight:normal;color:" + Muted + ";\">(VAT included)</span></td>" +
                        "<td align=\"right\" style=\"padding:14px 0 4px;font-size:17px;font-weight:bold;color:" + Ink + ";\">" + Money(total) + "</td></tr>");

            return Box(details) +
                   "<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"margin:0 0 6px;\">" + rows + "</table>";
        }

        // Sent when an order is placed (cash/card) or when its online payment is confirmed.
        // Runs in the background and never throws - a failed email must never affect an order.
        public static void SendOrderConfirmation(int orderId)
        {
            RunInBackground("OrderConfirmation", delegate { SendOrderConfirmationNow(orderId); });
        }

        static void SendOrderConfirmationNow(int orderId)
        {
            DataTable t = DatabaseHelper.GetOrderConfirmationData(orderId);
            if (t.Rows.Count == 0) return;
            DataRow o = t.Rows[0];
            string email = o["CustomerEmail"].ToString();
            if (string.IsNullOrWhiteSpace(email)) return;

            bool paid = o["PaymentStatus"].ToString() == "Paid";
            string track = BaseUrl().Length > 0 ? BaseUrl() + "/TrackOrder.aspx?id=" + orderId : "";
            string inner =
                P("Hi " + Enc(FirstName(o["CustomerName"].ToString())) + ",") +
                P("Thank you &mdash; we've received your order <strong>#" + orderId + "</strong>" + (paid ? " and your payment" : "") + ". Here's a summary:") +
                OrderSummary(o, orderId) +
                Button(track, "Track your order") +
                Small("We'll email you again as soon as it's ready. Please keep this email as your receipt.");
            Send(email, "Order #" + orderId + " confirmed \u2013 Caf\u00e9101",
                Layout("We've received your order #" + orderId + ".", "Your order is confirmed", inner, "You received this because you placed an order at Caf&eacute;101."));
        }

        // Sent when the kitchen marks an order Ready (the order watcher calls this).
        // Synchronous and never throws, because it is only called from a background thread.
        public static void SendOrderReady(int orderId)
        {
            try
            {
                DataTable t = DatabaseHelper.GetOrderConfirmationData(orderId);
                if (t.Rows.Count == 0) return;
                DataRow o = t.Rows[0];
                string email = o["CustomerEmail"].ToString();
                if (string.IsNullOrWhiteSpace(email)) return;

                bool delivery = o["OrderType"].ToString() == "Delivery";
                string track = BaseUrl().Length > 0 ? BaseUrl() + "/TrackOrder.aspx?id=" + orderId : "";
                string lead = delivery
                    ? "Your order <strong>#" + orderId + "</strong> is freshly prepared and ready. A driver will collect it shortly &mdash; we'll email you again when it's on its way."
                    : "Your order <strong>#" + orderId + "</strong> is ready and waiting for you at the Caf&eacute;101 counter. Please show your order number when you collect it.";
                string inner =
                    P("Hi " + Enc(FirstName(o["CustomerName"].ToString())) + ",") +
                    "<p style=\"margin:0 0 16px;\">" + Pill(delivery ? "Ready for dispatch" : "Ready for collection") + "</p>" +
                    P(lead) +
                    OrderSummary(o, orderId) +
                    Button(track, "View your order");
                Send(email, "Order #" + orderId + " is ready \u2013 Caf\u00e9101",
                    Layout("Your order #" + orderId + " is ready.", delivery ? "Your order is ready" : "Your order is ready for collection", inner, "You received this because you placed an order at Caf&eacute;101."));
            }
            catch (Exception ex) { Logger.LogError("EmailService.SendOrderReady", ex); }
        }

        // "Out for delivery" / "Delivered" / "Collected" updates from the delivery dashboard.
        public static void SendOrderStatusEmail(string toAddress, string toName, int orderId, string friendlyStatus)
        {
            if (string.IsNullOrWhiteSpace(toAddress)) return;

            string fl = (friendlyStatus ?? "").ToLowerInvariant();
            string baseUrl = BaseUrl();
            string track = baseUrl.Length > 0 ? baseUrl + "/TrackOrder.aspx?id=" + orderId : "";
            string rate = baseUrl.Length > 0 ? baseUrl + "/OrderReview.aspx?id=" + orderId : "";
            string address = "";
            try
            {
                DataTable t = DatabaseHelper.GetOrderConfirmationData(orderId);
                if (t.Rows.Count > 0) address = t.Rows[0]["DeliveryAddress"].ToString();
            }
            catch { /* the email still goes out without the address line */ }

            string heading, pre, subject, body, button;
            if (fl.Contains("out for delivery"))
            {
                heading = "Your order is on its way"; pre = "Your order #" + orderId + " is out for delivery.";
                subject = "Order #" + orderId + " is on its way \u2013 Caf\u00e9101";
                body = "<p style=\"margin:0 0 16px;\">" + Pill("Out for delivery") + "</p>" +
                       P("Great news &mdash; our driver has your order <strong>#" + orderId + "</strong> and is heading to you now." ) +
                       (address.Length > 0 ? Box("<strong>Delivering to:</strong> " + Enc(address)) : "") +
                       Small("Please keep your phone nearby in case the driver needs to reach you.");
                button = Button(track, "Track your order");
            }
            else if (fl.Contains("delivered"))
            {
                heading = "Delivered &mdash; enjoy!"; pre = "Your order #" + orderId + " has been delivered.";
                subject = "Order #" + orderId + " delivered \u2013 Caf\u00e9101";
                body = "<p style=\"margin:0 0 16px;\">" + Pill("Delivered") + "</p>" +
                       P("Your order <strong>#" + orderId + "</strong> has been delivered. We hope you enjoy it!") +
                       P("How did we do? It takes ten seconds to rate our service and your delivery &mdash; your feedback helps us keep improving.");
                button = Button(rate, "Rate your order");
            }
            else if (fl.Contains("collected"))
            {
                heading = "Thanks for collecting"; pre = "Your order #" + orderId + " has been collected.";
                subject = "Order #" + orderId + " collected \u2013 Caf\u00e9101";
                body = "<p style=\"margin:0 0 16px;\">" + Pill("Collected") + "</p>" +
                       P("Thanks for collecting order <strong>#" + orderId + "</strong>. Enjoy!") +
                       P("How did we do? Rate our service &mdash; it takes ten seconds.");
                button = Button(rate, "Rate your order");
            }
            else
            {
                heading = "An update on your order"; pre = "Your order #" + orderId + " is now " + friendlyStatus + ".";
                subject = "Order #" + orderId + " update \u2013 Caf\u00e9101";
                body = "<p style=\"margin:0 0 16px;\">" + Pill(friendlyStatus) + "</p>" +
                       P("Your order <strong>#" + orderId + "</strong> is now <strong>" + Enc(friendlyStatus) + "</strong>.");
                button = Button(track, "Track your order");
            }

            string inner = P("Hi " + Enc(FirstName(toName)) + ",") + body + button;
            Send(toAddress, subject, Layout(pre, heading, inner, "You received this because you placed an order at Caf&eacute;101."));
        }
    }
}
