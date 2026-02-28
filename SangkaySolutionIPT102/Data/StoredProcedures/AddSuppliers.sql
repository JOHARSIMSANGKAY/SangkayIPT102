CREATE PROCEDURE [dbo].[AddSuppliers]
	 @SupplierId NVARCHAR(50),
    @SupplierCode NVARCHAR(50),
    @SupplierTitle NVARCHAR(100),
    @SupplierCredit FLOAT
AS
BEGIN
    INSERT INTO Suppliers (SupplierId, SupplierCode, SupplierTitle, SupplierCredit)
    VALUES (@SupplierId, @SupplierCode, @SupplierTitle, @SupplierCredit)
END
