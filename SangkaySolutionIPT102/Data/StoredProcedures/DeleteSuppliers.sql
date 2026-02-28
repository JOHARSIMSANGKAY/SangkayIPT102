CREATE PROCEDURE [dbo].[DeleteSuppliers]
	@SupplierId NVARCHAR(50)
AS
BEGIN
    DELETE FROM Suppliers
    WHERE SupplierId = @SupplierId
END
