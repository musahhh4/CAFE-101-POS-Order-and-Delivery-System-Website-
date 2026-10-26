-- Cafe101: allow Delivery orders (and the delivery / collection status steps)
-- Run ONCE in SSMS against the website's database. Safe to re-run; existing orders are untouched.
-- Symptom this fixes: choosing "Delivery" at checkout shows
--   "We couldn't place your order just now" because Orders.OrderType only allowed Takeaway / Dine-In.

BEGIN TRANSACTION;

-- 1. Remove the old narrow rules (OrderType, Status, PaymentMethod only)
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += N'ALTER TABLE dbo.Orders DROP CONSTRAINT ' + QUOTENAME(name) + N';'
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID('dbo.Orders')
  AND (definition LIKE '%[[]OrderType]%'
    OR definition LIKE '%[[]Status]%'
    OR definition LIKE '%[[]PaymentMethod]%');
EXEC sp_executesql @sql;

-- 2. Add the full rules the website and the FES need
ALTER TABLE dbo.Orders WITH NOCHECK ADD CONSTRAINT CK_Orders_OrderType_Web
  CHECK (OrderType IN ('Dine-In','Takeaway','Delivery','Collection'));

ALTER TABLE dbo.Orders WITH NOCHECK ADD CONSTRAINT CK_Orders_Status_Web
  CHECK (Status IN ('Pending','Preparing','Ready','Served','Cancelled',
                    'OutForDelivery','Delivered','ReadyForCollection','Collected'));

ALTER TABLE dbo.Orders WITH NOCHECK ADD CONSTRAINT CK_Orders_PaymentMethod_Web
  CHECK (PaymentMethod IN ('Cash','Card','Mobile Payment','Online Payment') OR PaymentMethod IS NULL);

COMMIT TRANSACTION;

SELECT name, definition FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID('dbo.Orders');
