using System.Collections.Generic;
using Domain.Models;

namespace Framework.Services
{
    public interface ISupplierService
    {
        IEnumerable<Supplier> GetSuppliers();
        IEnumerable<Supplier> SearchSuppliers(string keyword);
        void CreateSupplier(Supplier supplier);
        void EditSupplier(Supplier supplier);
        void RemoveSupplier(string supplierId);
    }
}