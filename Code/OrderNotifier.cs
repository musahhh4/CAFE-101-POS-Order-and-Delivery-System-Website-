using System;
using System.Data;
using System.Threading;

namespace Cafe101Website.Code
{
    // "Your order is ready" notifications.
    //
    // Staff mark orders Ready in the FES (a separate desktop app that shares the database), so the
    // website cannot be told directly. Instead this watcher checks the database every 30 seconds for
    // customer orders that have just become Ready, and for each one it:
    //   * adds an in-app notification (the bell in the site header), and
    //   * sends the "your order is ready" email.
    // Each order is claimed in the database first (Orders.ReadyNotifiedAt), so a customer is told
    // exactly once even if the site is restarted or runs on two servers.
    //
    // It only runs while the site is running. On Azure, turn on "Always on" (Configuration > General
    // settings) so the site - and this watcher - stays awake when nobody is browsing.
    public static class OrderNotifier
    {
        static Timer _timer;
        static int _busy;
        static DateTime _lastLogged = DateTime.MinValue;

        public static void Start()
        {
            if (_timer != null) return;
            // First run after 25s so the schema check (Global.asax) has finished adding ReadyNotifiedAt.
            _timer = new Timer(delegate { Tick(); }, null, TimeSpan.FromSeconds(25), TimeSpan.FromSeconds(30));
        }

        public static void Stop()
        {
            Timer t = _timer;
            _timer = null;
            if (t != null) t.Dispose();
        }

        static void Tick()
        {
            if (Interlocked.Exchange(ref _busy, 1) == 1) return;   // previous run still going
            try
            {
                DataTable ready = DatabaseHelper.ClaimReadyOrders();
                foreach (DataRow row in ready.Rows)
                    Notify(Convert.ToInt32(row["OrderID"]));
            }
            catch (Exception ex)
            {
                // The database can be unreachable for a while (campus network, Azure restart):
                // log it, but at most every 10 minutes so the log doesn't fill with repeats.
                if ((DateTime.Now - _lastLogged).TotalMinutes >= 10)
                {
                    _lastLogged = DateTime.Now;
                    Logger.LogError("OrderNotifier.Tick", ex);
                }
            }
            finally { Interlocked.Exchange(ref _busy, 0); }
        }

        static void Notify(int orderId)
        {
            try
            {
                bool delivery = DatabaseHelper.GetOrderType(orderId) == "Delivery";
                DatabaseHelper.AddOrderNotification(orderId, delivery
                    ? "Order #" + orderId + " is ready - a driver will collect it shortly."
                    : "Order #" + orderId + " is ready for collection at the counter.");
            }
            catch (Exception ex) { Logger.LogError("OrderNotifier.Notification", ex); }

            EmailService.SendOrderReady(orderId);   // never throws
        }
    }
}
