CREATE PROCEDURE [dbo].[SearchSuppliers]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SELECT SupplierId, SupplierCode, SupplierTitle, SupplierCredit
    FROM Suppliers
    WHERE SupplierCode LIKE '%' + @Keyword + '%'
       OR SupplierTitle LIKE '%' + @Keyword + '%'
END
