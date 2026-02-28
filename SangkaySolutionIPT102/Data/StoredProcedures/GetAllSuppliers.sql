CREATE PROCEDURE [dbo].[GetAllSuppliers]
	AS
BEGIN
    SELECT SupplierId, SupplierCode, SupplierTitle, SupplierCredit
    FROM Suppliers
END