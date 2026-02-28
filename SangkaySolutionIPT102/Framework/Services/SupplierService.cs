using System;
using System.Collections.Generic;
using Domain.Models;
using Framework.Repositories;

namespace Framework.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repository;

        public SupplierService(ISupplierRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Supplier> GetSuppliers() => _repository.GetAll();

        public IEnumerable<Supplier> SearchSuppliers(string keyword) => _repository.Search(keyword);

        public void CreateSupplier(Supplier supplier)
        {
            if (supplier == null)
                throw new ArgumentNullException(nameof(supplier));
            if (string.IsNullOrWhiteSpace(supplier.SupplierCode))
                throw new Exception("Supplier code is required.");
            if (string.IsNullOrWhiteSpace(supplier.SupplierTitle))
                throw new Exception("Supplier title is required.");

            _repository.Add(supplier);
        }

        public void EditSupplier(Supplier supplier)
        {
            if (supplier == null)
                throw new ArgumentNullException(nameof(supplier));

            _repository.Update(supplier);
        }

        public void RemoveSupplier(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Invalid supplier ID.");

            _repository.Delete(id);
        }
    }
}