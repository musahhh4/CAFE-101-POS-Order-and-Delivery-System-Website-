-- Cafe101: "order ready" notifications + rating the delivery.
-- The website adds these automatically at start-up; run this by hand only if you prefer to.
-- Safe to re-run. Nothing is deleted.

-- 1) Customers can rate the delivery itself (delivery orders only)
IF COL_LENGTH('dbo.ServiceRating','DeliveryRating') IS NULL
    ALTER TABLE dbo.ServiceRating ADD DeliveryRating INT NULL;
GO

-- 2) When the customer was told "your order is ready". Orders that are ALREADY Ready are marked as
--    notified the first time, so nobody gets an email about an old order.
IF COL_LENGTH('dbo.Orders','ReadyNotifiedAt') IS NULL
BEGIN
    ALTER TABLE dbo.Orders ADD ReadyNotifiedAt DATETIME NULL;
    EXEC('UPDATE dbo.Orders SET ReadyNotifiedAt = GETDATE() WHERE Status IN (''Ready'',''ReadyForCollection'')');
END
GO
