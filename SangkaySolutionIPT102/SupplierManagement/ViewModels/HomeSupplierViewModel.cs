using System.Collections.ObjectModel;
using Domain.Models;
using Framework.Services;
using SupplierManagement.Commands;

namespace SupplierManagement.ViewModels
{
    public class HomeSupplierViewModel : BaseViewModel
    {
        private readonly ISupplierService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<Supplier> Suppliers { get; set; }
        public Supplier SelectedSupplier { get; set; }
        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddSupplierCommand { get; }

        public HomeSupplierViewModel(ISupplierService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            Suppliers = new ObservableCollection<Supplier>(_service.GetSuppliers());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());
            OpenAddSupplierCommand = new RelayCommand(_ => _main.OpenAddSupplierCommand.Execute(null));
        }

        private void Search()
        {
            Suppliers.Clear();
            foreach (var supplier in _service.SearchSuppliers(SearchText))
                Suppliers.Add(supplier);
        }

        private void Delete()
        {
            if (SelectedSupplier == null) return;

            _service.RemoveSupplier(SelectedSupplier.SupplierId);
            Suppliers.Remove(SelectedSupplier);
        }

        private void Update()
        {
            if (SelectedSupplier == null) return;

            _service.EditSupplier(SelectedSupplier);
        }
    }
}