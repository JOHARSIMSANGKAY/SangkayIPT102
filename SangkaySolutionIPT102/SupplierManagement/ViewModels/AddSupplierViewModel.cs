using System;
using Domain.Models;
using Framework.Services;
using SupplierManagement.Commands;

namespace SupplierManagement.ViewModels
{
    public class AddSupplierViewModel : BaseViewModel
    {
        private readonly ISupplierService _service;
        private readonly MainViewModel _main;

        public string SupplierId { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierTitle { get; set; }
        public double SupplierCredit { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddSupplierViewModel(ISupplierService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var supplier = new Supplier
            {
                SupplierId = SupplierId,
                SupplierCode = SupplierCode,
                SupplierTitle = SupplierTitle,
                SupplierCredit = SupplierCredit
            };

            _service.CreateSupplier(supplier);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}