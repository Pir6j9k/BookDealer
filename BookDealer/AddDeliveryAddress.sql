USE [BookShop];
GO

IF COL_LENGTH(N'dbo.Purchases', N'DeliveryAddress') IS NULL
BEGIN
    ALTER TABLE dbo.Purchases
    ADD DeliveryAddress nvarchar(500) NULL;
END;
GO
