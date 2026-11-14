<%@ WebHandler Language="C#" Class="Cafe101Website.PayFastNotifyHandler" %>

using System;
using System.Web;
using Cafe101Website.Code;

namespace Cafe101Website
{
    // PayFast calls this URL directly from its own servers after a payment
    // completes - this, not the customer's browser redirect, is the real
    // source of truth for "was this actually paid" in production, since
    // it's validated by signature and can't be triggered by a customer
    // just visiting a URL.
    //
    // Note: this only fires if notify_url is a real, publicly reachable
    // address. Running locally via IIS Express, PayFast's servers can't
    // reach localhost, so this handler won't be hit during a local demo -
    // PaymentReturn.aspx has a documented fallback for that specific case.
    public class PayFastNotifyHandler : IHttpHandler
    {
        public bool IsReusable => true;

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/plain";

            try
            {
                var posted = context.Request.Form;

                if (!PayFastService.ValidateItnSignature(posted))
                {
                    Logger.LogError("PayFastNotifyHandler", new Exception("ITN signature validation failed"));
                    context.Response.StatusCode = 400;
                    context.Response.Write("invalid signature");
                    return;
                }

                string paymentStatus = posted["payment_status"];
                string orderIdRaw = posted["m_payment_id"] ?? posted["custom_str1"];

                if (paymentStatus == "COMPLETE" && int.TryParse(orderIdRaw, out int orderId))
                {
                    if (DatabaseHelper.TryMarkOrderPaid(orderId))
                        EmailService.SendOrderConfirmation(orderId);
                }

                context.Response.Write("ok");
            }
            catch (Exception ex)
            {
                Logger.LogError("PayFastNotifyHandler.ProcessRequest", ex);
                context.Response.StatusCode = 500;
            }
        }
    }
}
