# Delivery roles + delivery performance + Brevo email (built on the latest repo)

## Delivery roles
* **Delivery person** is the only one who clicks *Out for delivery* and *Mark delivered* (Delivery dashboard now allows only the DeliveryStaff role - Manager/Owner can no longer open it).
* **Manager** marks orders *Ready* in the Kitchen queue and watches the results in **Reports > Delivery performance**.
* A delivery order taken by one driver can only be finished by that driver.

## Delivery performance (Reports page)
* Existing cards kept (total / completed / outstanding / completion rate).
* New: average time order -> delivered, average time on the road, and a table **by delivery person**:
  deliveries, avg on the road, avg order-to-door, customer service rating (average + count).

### One-time database step (needed for the new numbers)
Run `Database/add_delivery_tracking.sql` once in SSMS on every copy of the database (adds 3 nullable columns to Orders:
DeliveryStaffID, DispatchedAt, DeliveredAt). Until it is run the site still works - deliveries just aren't recorded per person.
(`Database/fix_orders_delivery_constraints.sql` from before must already have been run.)

## Email via Brevo (reset password, welcome emails, order status)
* Works for any recipient after verifying ONE sender address in Brevo (no domain needed).
* Existing Resend setup is used only if no Brevo key is set.
* Keys are read from `secrets.config` (git-ignored; copy `secrets.config.example`), or Azure Application settings. Never commit real keys.

## Test
1. Log in as the Manager (marks order Ready in Kitchen queue). The Manager can no longer open the Delivery dashboard.
2. Log in as a Delivery person: Delivery queue -> *Out for delivery* -> *Mark delivered*.
3. Manager > Reports: Delivery performance shows the driver's row.
4. Forgot password for a non-owner customer email -> email arrives.
