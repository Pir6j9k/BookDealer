/*
    Run this script against the BookShop database used by the application.
    Purchases may contain multiple rows for one user and book because one
    cart line can represent multiple copies of the same book.
*/
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF EXISTS
(
    SELECT 1
    FROM sys.key_constraints
    WHERE name = N'UQ_Purchases_UserBook'
      AND parent_object_id = OBJECT_ID(N'dbo.Purchases')
)
BEGIN
    ALTER TABLE dbo.Purchases DROP CONSTRAINT UQ_Purchases_UserBook;
END;

COMMIT TRANSACTION;
GO
