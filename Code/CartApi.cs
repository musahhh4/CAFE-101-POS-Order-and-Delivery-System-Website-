using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using Cafe101Website.Code;

namespace Cafe101Website
{
    // Add / change / remove a cart line WITHOUT reloading the page.
    //   POST action=set   itemId=<id> qty=<0..99>   (qty 0 removes the line)
    //   POST action=get                              (current cart summary)
    // The price and name always come from the database, never from the browser.
    public class CartApi : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable => false;

        public void ProcessRequest(HttpContext ctx)
        {
            ctx.Response.ContentType = "application/json";
            ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            try
            {
                // Only our own pages can call this: browsers cannot add a custom header
                // to a cross-site request, which blocks cross-site request forgery.
                if (ctx.Request.HttpMethod != "POST" || ctx.Request.Headers["X-Requested-With"] != "XMLHttpRequest")
                { Reply(ctx, new { ok = false, message = "Bad request." }, 400); return; }

                string role = ctx.Session["Role"] as string;
                if (role == null)
                { Reply(ctx, new { ok = false, login = true, message = "Please log in to add items to your cart." }); return; }
                if (role != "Customer")
                { Reply(ctx, new { ok = false, message = "Please log in with a customer account to place an order." }); return; }

                var cart = ctx.Session["Cart"] as List<CartItem> ?? new List<CartItem>();
                string message = "";
                int finalQty = 0;
                int itemId = 0;

                if (ctx.Request.Form["action"] == "set")
                {
                    if (!int.TryParse(ctx.Request.Form["itemId"], out itemId) || !int.TryParse(ctx.Request.Form["qty"], out int qty))
                    { Reply(ctx, new { ok = false, message = "Invalid request." }, 400); return; }
                    qty = Math.Max(0, Math.Min(99, qty));

                    var line = cart.FirstOrDefault(c => c.ItemID == itemId);
                    if (qty == 0)
                    {
                        cart.RemoveAll(c => c.ItemID == itemId);
                        message = "Removed from your cart.";
                    }
                    else
                    {
                        var (price, stockQty, isAvailable) = DatabaseHelper.GetItemPricing(itemId);
                        if (!isAvailable || stockQty <= 0)
                        {
                            cart.RemoveAll(c => c.ItemID == itemId);
                            ctx.Session["Cart"] = cart;
                            Reply(ctx, Summary(cart, itemId, 0, false, "Sorry, that item is no longer available.")); return;
                        }
                        if (qty > stockQty) { qty = stockQty; message = "Only " + stockQty + " left in stock - quantity set to " + stockQty + "."; }
                        else message = line == null ? "Added to your cart." : "Cart updated.";

                        if (line == null)
                            cart.Add(new CartItem { ItemID = itemId, Name = DatabaseHelper.GetItemName(itemId), Price = price, Quantity = qty });
                        else { line.Quantity = qty; line.Price = price; }
                        finalQty = qty;
                    }
                    ctx.Session["Cart"] = cart;
                }
                Reply(ctx, Summary(cart, itemId, finalQty, true, message));
            }
            catch (Exception ex)
            {
                Logger.LogError("CartApi.ashx", ex);
                Reply(ctx, new { ok = false, message = "Something went wrong updating your cart. Please try again." }, 500);
            }
        }

        static object Summary(List<CartItem> cart, int itemId, int qty, bool ok, string message) => new
        {
            ok = ok,
            message = message,
            itemId = itemId,
            qty = qty,
            count = cart.Sum(c => c.Quantity),
            total = cart.Sum(c => c.Subtotal).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
        };

        static void Reply(HttpContext ctx, object payload, int status = 200)
        {
            ctx.Response.StatusCode = status;
            ctx.Response.Write(new JavaScriptSerializer().Serialize(payload));
        }
    }
}
