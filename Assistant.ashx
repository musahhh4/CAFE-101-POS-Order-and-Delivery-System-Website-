<%@ WebHandler Language="C#" Class="Cafe101Website.AssistantHandler" %>

using System;
using System.Web;
using System.Data;
using Cafe101Website.Code;

namespace Cafe101Website
{
    // Backs the site-wide chat assistant widget (see Site.Master). Kept as a
    // plain .ashx generic handler, rather than ASP.NET AJAX PageMethods,
    // because PageMethods are tied to a single Page's codebehind class -
    // this needs to answer from every page, since the assistant appears in
    // the shared master.
    public class AssistantHandler : IHttpHandler
    {
        public bool IsReusable => true;

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            string action = context.Request.QueryString["action"];

            try
            {
                if (action == "trackorder")
                {
                    if (!int.TryParse(context.Request.QueryString["orderId"], out int orderId))
                    {
                        WriteJson(context, "{\"found\":false,\"message\":\"That doesn't look like a valid order number.\"}");
                        return;
                    }

                    DataTable dt = DatabaseHelper.GetOrderStatus(orderId);
                    if (dt.Rows.Count == 0)
                    {
                        WriteJson(context, "{\"found\":false,\"message\":\"I couldn't find an order with that number. Please check and try again.\"}");
                        return;
                    }

                    var row = dt.Rows[0];
                    string status = row["Status"] == DBNull.Value ? "" : row["Status"].ToString();
                    string orderType = row["OrderType"] == DBNull.Value ? "" : row["OrderType"].ToString();
                    string total = row["TotalAmount"] == DBNull.Value ? "0.00" : Convert.ToDecimal(row["TotalAmount"]).ToString("0.00");
                    string friendlyStatus = FriendlyStatus(status);

                    string message = $"Order #{orderId} ({orderType}) is currently: {friendlyStatus}. Total: R{total}.";
                    WriteJson(context, "{\"found\":true,\"message\":" + JsonEscape(message) + ",\"status\":" + JsonEscape(status) + "}");
                    return;
                }

                WriteJson(context, "{\"found\":false,\"message\":\"Sorry, I didn't understand that request.\"}");
            }
            catch (Exception ex)
            {
                Logger.LogError("AssistantHandler.ProcessRequest", ex);
                WriteJson(context, "{\"found\":false,\"message\":\"Something went wrong looking that up. Please try again shortly.\"}");
            }
        }

        static string FriendlyStatus(string status)
        {
            switch (status)
            {
                case "Pending": return "received, waiting to be confirmed";
                case "Preparing": return "being prepared in the kitchen";
                case "Ready": return "ready";
                case "ReadyForCollection": return "ready for collection";
                case "OutForDelivery": return "out for delivery";
                case "Delivered": return "delivered";
                case "Collected": return "collected";
                case "Served": return "served";
                case "Cancelled": return "cancelled";
                default: return status;
            }
        }

        static void WriteJson(HttpContext context, string json) => context.Response.Write(json);

        // Minimal JSON string escaping - avoids taking a JSON library
        // dependency for a handful of short, server-generated messages.
        static string JsonEscape(string value)
        {
            if (value == null) return "null";
            var sb = new System.Text.StringBuilder("\"");
            foreach (char c in value)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append("\"");
            return sb.ToString();
        }
    }
}
