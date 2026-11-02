-- Cafe101: record WHO delivered each order and WHEN (feeds Reports > Delivery performance)
-- Run ONCE in SSMS on every copy of the database (including Azure). Safe to re-run; nothing is deleted
-- and the site keeps working even before this is run (it just can't show the new numbers).

IF COL_LENGTH('dbo.Orders','DeliveryStaffID') IS NULL ALTER TABLE dbo.Orders ADD DeliveryStaffID INT NULL;
IF COL_LENGTH('dbo.Orders','DispatchedAt')    IS NULL ALTER TABLE dbo.Orders ADD DispatchedAt DATETIME NULL;
IF COL_LENGTH('dbo.Orders','DeliveredAt')     IS NULL ALTER TABLE dbo.Orders ADD DeliveredAt DATETIME NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Orders_DeliveryStaff')
    ALTER TABLE dbo.Orders WITH NOCHECK ADD CONSTRAINT FK_Orders_DeliveryStaff
        FOREIGN KEY (DeliveryStaffID) REFERENCES dbo.Users(UserID);
GO

-- Older delivered orders: use the last-updated time as the delivery time (best available estimate)
UPDATE dbo.Orders SET DeliveredAt = UpdatedAt
WHERE OrderType = 'Delivery' AND Status = 'Delivered' AND DeliveredAt IS NULL;
GO

SELECT COUNT(*) AS DeliveredOrdersWithTime FROM dbo.Orders WHERE OrderType='Delivery' AND DeliveredAt IS NOT NULL;
