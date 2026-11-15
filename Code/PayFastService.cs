using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Cafe101Website.Code
{
    // Real PayFast sandbox integration. PayFast is a South African
    // payment gateway; the sandbox lets a real payment flow be demoed
    // without a live merchant account - see Web.config appSettings for
    // the (publicly documented) sandbox credentials in use.
    //
    // Flow: Checkout creates the order -> PayFastRedirect.aspx builds and
    // auto-submits a signed form to PayFast -> customer pays on PayFast's
    // own sandbox page -> PayFast redirects the browser back to
    // PaymentReturn.aspx AND (if notify_url is publicly reachable) posts
    // an Instant Transaction Notification to PayFastNotify.ashx, which is
    // the authoritative, server-to-server confirmation in production.
    public static class PayFastService
    {
        public static string MerchantId => ConfigurationManager.AppSettings["PayFast:MerchantId"];
        public static string MerchantKey => ConfigurationManager.AppSettings["PayFast:MerchantKey"];
        public static string ProcessUrl => ConfigurationManager.AppSettings["PayFast:ProcessUrl"];
        public static string Passphrase => ConfigurationManager.AppSettings["PayFast:Passphrase"];

        // Builds every field PayFast needs for a payment request, including
        // the signature, ready to render as hidden form fields.
        public static NameValueCollection BuildPaymentFields(int orderId, string itemName, decimal amount,
            string customerName, string customerEmail, string returnUrl, string cancelUrl, string notifyUrl)
        {
            var nameParts = (customerName ?? "Customer").Split(new[] { ' ' }, 2);

            var fields = new NameValueCollection
            {
                { "merchant_id", MerchantId },
                { "merchant_key", MerchantKey },
                { "return_url", returnUrl },
                { "cancel_url", cancelUrl },
                { "notify_url", notifyUrl },
                { "name_first", nameParts[0] },
                { "name_last", nameParts.Length > 1 ? nameParts[1] : "" },
                { "email_address", customerEmail ?? "" },
                { "m_payment_id", orderId.ToString() },
                { "amount", amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) },
                { "item_name", itemName },
                { "custom_str1", orderId.ToString() } // redundant with m_payment_id on purpose - belt and braces for the ITN handler
            };

            fields.Add("signature", GenerateSignature(fields));
            return fields;
        }

        // PayFast's signature algorithm: concatenate every non-blank field
        // (in the exact order they were added, excluding "signature"
        // itself), URL-encode each value the way PayFast expects, append
        // the passphrase if one is configured, then MD5 the result.
        public static string GenerateSignature(NameValueCollection fields)
        {
            var sb = new StringBuilder();
            foreach (string key in fields.Keys)
            {
                if (key == "signature") continue;
                string value = fields[key];
                if (string.IsNullOrEmpty(value)) continue;
                sb.Append(key).Append("=").Append(UrlEncodePayFast(value)).Append("&");
            }

            if (!string.IsNullOrEmpty(Passphrase))
                sb.Append("passphrase=").Append(UrlEncodePayFast(Passphrase)).Append("&");

            string data = sb.ToString().TrimEnd('&');

            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(data));
                var hex = new StringBuilder();
                foreach (byte b in hash) hex.Append(b.ToString("x2"));
                return hex.ToString();
            }
        }

        // PayFast expects '+' for spaces (classic application/x-www-form-urlencoded
        // style), which HttpUtility.UrlEncode already does, and uppercase hex
        // escapes, which .NET's UrlEncode already produces - kept as a
        // named wrapper so the signature logic reads clearly at the call site.
        // IMPORTANT: .NET's HttpUtility.UrlEncode emits LOWER-case hex (%3a, %2f) but PayFast
        // builds its own signature with UPPER-case hex (%3A, %2F). That mismatch is what caused
        // "Generated signature does not match submitted signature". Encode manually instead.
        public static string UrlEncodePayFast(string value)
        {
            if (value == null) return "";
            var sb = new StringBuilder();
            foreach (byte b in Encoding.UTF8.GetBytes(value.Trim()))
            {
                char c = (char)b;
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_' || c == '.')
                    sb.Append(c);
                else if (c == ' ')
                    sb.Append('+');
                else
                    sb.Append('%').Append(b.ToString("X2"));
            }
            return sb.ToString();
        }

        // Re-validates an incoming ITN post the same way: rebuild the
        // signature from the posted fields (excluding "signature") and
        // compare. This confirms the notification genuinely came from
        // PayFast (or at least, from someone who knows the merchant key/
        // passphrase) rather than an arbitrary POST to the notify URL.
        public static bool ValidateItnSignature(NameValueCollection posted)
        {
            string receivedSignature = posted["signature"];
            if (string.IsNullOrEmpty(receivedSignature)) return false;

            var toVerify = new NameValueCollection();
            foreach (string key in posted.Keys)
            {
                if (key == "signature") continue;
                toVerify.Add(key, posted[key]);
            }

            string expected = GenerateSignature(toVerify);
            return string.Equals(expected, receivedSignature, StringComparison.OrdinalIgnoreCase);
        }
    }
}
