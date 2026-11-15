using System;
using System.Text;
using System.Web.UI;
using Cafe101Website.Code;

namespace Cafe101Website
{
    public partial class PayFastRedirect : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["orderId"], out int orderId))
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            try
            {
                var order = DatabaseHelper.GetOrderForPayment(orderId);
                if (order.Rows.Count == 0)
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                var row = order.Rows[0];
                if (row["PaymentStatus"].ToString() == "Paid")
                {
                    // Already paid (e.g. the customer hit back/refresh) -
                    // no need to pay again, just go straight to confirmation.
                    Response.Redirect("~/OrderConfirmation.aspx?id=" + orderId);
                    return;
                }

                string baseUrl = System.Configuration.ConfigurationManager.AppSettings["Site:BaseUrl"];
                if (string.IsNullOrEmpty(baseUrl))
                    baseUrl = Request.Url.GetLeftPart(UriPartial.Authority) + Request.ApplicationPath.TrimEnd('/') + "/";
                baseUrl = baseUrl.TrimEnd('/') + "/";

                var fields = PayFastService.BuildPaymentFields(
                    orderId, "Cafe101 order #" + orderId, Convert.ToDecimal(row["TotalAmount"]),
                    row["CustomerName"].ToString(), row["CustomerEmail"].ToString(),
                    baseUrl + "PaymentReturn.aspx?orderId=" + orderId,
                    baseUrl + "PaymentCancel.aspx?orderId=" + orderId,
                    baseUrl + "PayFastNotify.ashx");

                // Built via client-side JS rather than a server-rendered
                // <form> tag - Site.Master already wraps the whole page in
                // its own <form runat="server">, and nesting a second HTML
                // <form> inside it is invalid and has already caused a real
                // parser bug once in this project (see Site.Master history).
                var sb = new StringBuilder();
                sb.Append("<script>\n");
                sb.Append("var pfFields = {\n");
                bool first = true;
                foreach (string key in fields.Keys)
                {
                    // Blank fields are not part of the signature, so don't post them either.
                    if (string.IsNullOrEmpty(fields[key])) continue;
                    if (!first) sb.Append(",\n");
                    sb.Append(JsKey(key)).Append(": ").Append(JsString(fields[key]));
                    first = false;
                }
                sb.Append("\n};\n");
                sb.Append("var pfForm = document.createElement('form');\n");
                sb.Append("pfForm.method = 'POST';\n");
                sb.Append("pfForm.action = ").Append(JsString(PayFastService.ProcessUrl)).Append(";\n");
                sb.Append("for (var key in pfFields) {\n");
                sb.Append("  var input = document.createElement('input');\n");
                sb.Append("  input.type = 'hidden'; input.name = key; input.value = pfFields[key];\n");
                sb.Append("  pfForm.appendChild(input);\n");
                sb.Append("}\n");
                sb.Append("document.body.appendChild(pfForm);\n");
                sb.Append("pfForm.submit();\n");
                sb.Append("</script>\n");
                sb.Append("<noscript><p>JavaScript is required to continue to payment. ");
                sb.Append("<a href=\"Checkout.aspx\">Go back</a></p></noscript>");

                phForm.Controls.Add(new LiteralControl(sb.ToString()));
            }
            catch (Exception ex)
            {
                Logger.LogError("PayFastRedirect.aspx.cs", ex);
                Response.Redirect("~/Checkout.aspx");
            }
        }

        static string JsKey(string key) => "\"" + key + "\"";

        static string JsString(string value)
        {
            if (value == null) return "\"\"";
            return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }
    }
}
