-- Cafe101: table for customers' SERVICE ratings (the "How was our service?" card after an order).
-- The website creates this automatically at start-up; run this by hand only if you prefer to.
-- Safe to re-run. It does not touch the older OrderFeedback table.

IF OBJECT_ID('dbo.ServiceRating','U') IS NULL
CREATE TABLE dbo.ServiceRating (
    RatingID   INT IDENTITY(1,1) PRIMARY KEY,
    OrderID    INT NOT NULL,
    CustomerID INT NULL,
    Rating     INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment    NVARCHAR(500) NULL,
    CreatedAt  DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_ServiceRating_Order UNIQUE (OrderID),          -- one rating per order
    CONSTRAINT FK_ServiceRating_Order FOREIGN KEY (OrderID) REFERENCES dbo.Orders(OrderID) ON DELETE CASCADE
);
GO
SELECT COUNT(*) AS ServiceRatings FROM dbo.ServiceRating;
