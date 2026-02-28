using SupplierManagement.Commands;
using Framework.Services;

namespace SupplierManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddSupplierCommand { get; }

        private readonly ISupplierService _supplierService;

        public MainViewModel(ISupplierService supplierService)
        {
            _supplierService = supplierService;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());
            OpenAddSupplierCommand = new RelayCommand(_ => OpenAddSupplier());

            OpenHome();
        }

        private void OpenHome() => CurrentView = new HomeSupplierViewModel(_supplierService, this);

        private void OpenAddSupplier() => CurrentView = new AddSupplierViewModel(_supplierService, this);
    }
}