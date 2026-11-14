using System;

namespace Cafe101Website
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Creates the ServiceRating table / delivery-tracking columns if missing (additive, never drops data).
            // Runs in the background so start-up never waits on the database.
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try { Cafe101Website.Code.DatabaseHelper.EnsureSchema(); } catch { /* never block start-up */ }
            });

            // Watches for orders the FES has marked Ready and tells the customer (email + bell).
            Cafe101Website.Code.OrderNotifier.Start();
        }
        protected void Session_Start(object sender, EventArgs e) { }
        protected void Application_BeginRequest(object sender, EventArgs e) { }
        protected void Application_AuthenticateRequest(object sender, EventArgs e) { }
        protected void Application_Error(object sender, EventArgs e) { }
        protected void Session_End(object sender, EventArgs e) { }
        protected void Application_End(object sender, EventArgs e) { Cafe101Website.Code.OrderNotifier.Stop(); }
    }
}
