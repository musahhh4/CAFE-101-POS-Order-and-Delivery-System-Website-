# Cart fix + service rating (built on current GitHub master)

15 files. No database/schema changes, no config or connection-string changes.

## 1. Cart
* Add to cart now saves instantly (new `CartApi.ashx`) - no page reload.
* After the first add the card turns into: "In your cart", a quantity box (- / +), **Update cart** and **Remove**.
* Why it needed a second click: the header cart badge was calculated in `Site.Master.cs Page_Load`, before the click was processed, so it was always one action behind. It is now filled in `OnPreRender` (this also fixes the Reorder buttons on the dashboard).
* Stock and price are still checked live on the server; staff and logged-out visitors get the same messages as before.

## 2. Rate our service after the order is complete
* `OrderReview.aspx` now starts with **"How was our service?"** (5 stars + optional comment), then the existing "Rate the items".
* Saved in the existing `OrderFeedback` table, so the manager's feedback summary and the home-page testimonials pick it up automatically.
* Only the customer who placed the order can rate it, only once it is Served/Delivered/Collected, and only once (enforced inside the SQL).
* Fix: collection orders end as `Collected` but reviews only allowed `Served`/`Delivered`, so collection customers could never review. Now they can (items and service).
* My Orders shows a "How was order #N?" banner; "Leave a review" stays available while the service rating or any item review is outstanding.
* The delivered/collected email now includes a "Rate your order" link.

## Test
1. Log in as a customer, open Menu, click **Add to cart** once: card shows qty box + Update cart + Remove, header badge = 1 immediately.
2. Change qty and click **Update cart**: badge and qty update. **Remove**: back to Add to cart.
3. As Manager/Delivery, take that customer's order to Delivered (or Collected).
4. As the customer: My Orders shows the banner, Rate this order, pick stars, submit: thank-you; reloading shows your stars.
5. The Manager dashboard feedback summary includes the new rating.
