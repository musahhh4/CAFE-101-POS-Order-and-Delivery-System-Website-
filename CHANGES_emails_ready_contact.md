# Emails, order-ready notifications, Contact -> mailbox, delivery rating (built on master c12deb7)

## What changed
* **Emails (all branded - dark coffee header, gold accents, cream body):** password reset, staff/customer welcome,
  order confirmation, order ready, out for delivery, delivered (with "Rate your order" button).
* **Reaches any address:** Gmail SMTP (App Password) first, Brevo as automatic fallback. Keys live in
  secrets.config (git-ignored) / Azure Application settings. The old Resend key was removed from Web.config.
* **Order confirmation email:** sent at checkout (cash/card) or once PayFast confirms payment; lists items,
  discount, delivery fee, total, when and where.
* **"Your order is ready" notification:** the FES marks orders Ready; a watcher on the website (OrderNotifier)
  notices within ~30 s and sends the email + the in-app bell notification, exactly once per order.
* **Contact Us -> manager's Mailbox** (category "Customer messages"; "Open" starts a reply email).
* **Rate the delivery:** delivery orders now ask for a separate delivery rating (stars); Reports > Delivery
  performance uses it per driver. Service rating unchanged.
* **Manager no longer manages web orders:** Kitchen and Collection queues removed from the Manager dashboard
  (orders are run in the FES). Delivery staff still move deliveries; the manager sees the performance.

## Set up email (each person who runs the site, and Azure)
1. Copy secrets.config.example -> secrets.config (never commit it) and fill in Smtp:User / Smtp:Password
   (Gmail address + 16-character App Password). Optionally the Brevo lines as a fallback.
2. On Azure put the same names under Configuration > Application settings, and turn **Always on** ON so the
   ready-notification watcher keeps running.

## Database
Added automatically at start-up (additive, nothing dropped): ServiceRating.DeliveryRating, Orders.ReadyNotifiedAt.
Manual copy: Database/add_ready_notifications_and_delivery_rating.sql
(Earlier scripts - fix_orders_delivery_constraints.sql - must already have been run.)

## Test
1. Forgot password for an account whose email is not yours -> branded email arrives (check Spam).
2. Place an order -> confirmation email. Mark it Ready in the FES -> within ~30 s "ready" email + bell.
3. Contact page -> message appears in Manager > Mailbox > Customer messages.
4. Deliver an order -> customer rates service AND delivery -> Reports shows the driver's delivery rating.
5. Manager dashboard shows no order queues.
