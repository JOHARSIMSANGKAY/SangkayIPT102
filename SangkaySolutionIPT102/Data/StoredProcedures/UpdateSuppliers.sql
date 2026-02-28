CREATE PROCEDURE [dbo].[UpdateSuppliers]
	@SupplierId NVARCHAR(50),
    @SupplierCode NVARCHAR(50),
    @SupplierTitle NVARCHAR(100),
    @SupplierCredit FLOAT
AS
BEGIN
    UPDATE Suppliers
    SET SupplierCode = @SupplierCode,
        SupplierTitle = @SupplierTitle,
        SupplierCredit = @SupplierCredit
    WHERE SupplierId = @SupplierId
END
