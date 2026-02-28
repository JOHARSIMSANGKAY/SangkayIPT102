CREATE TABLE [dbo].[Suppliers]
(
    SupplierId NVARCHAR(50) PRIMARY KEY,
    SupplierCode NVARCHAR(50) NOT NULL,
    SupplierTitle NVARCHAR(100) NOT NULL,
    SupplierCredit FLOAT NOT NULL DEFAULT 0
)