USE [BookShop];
GO

IF COL_LENGTH(N'dbo.CartItems', N'Quantity') IS NULL
BEGIN
    ALTER TABLE dbo.CartItems
    ADD Quantity int NOT NULL
        CONSTRAINT DF_CartItems_Quantity DEFAULT (1) WITH VALUES;
END;
GO

IF EXISTS
(
    SELECT 1
    FROM dbo.CartItems
    WHERE Quantity < 1
)
BEGIN
    UPDATE dbo.CartItems SET Quantity = 1 WHERE Quantity < 1;
END;
GO
