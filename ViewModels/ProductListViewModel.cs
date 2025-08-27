using System.Collections.ObjectModel;
using System.Windows.Input;
using ProductManager.Commands;
using ProductManager.Models;
using ProductManager.Services;

namespace ProductManager.ViewModels
{
    public class ProductListViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;

        public ObservableCollection<Product> Products { get; }
        private Product? _selectedProduct;

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                _editCmdRef?.RaiseCanExecuteChanged();
                _deleteCmdRef?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        private RelayCommand? _editCmdRef;
        private RelayCommand? _deleteCmdRef;

        public ProductListViewModel(NavigationService navigationService, ObservableCollection<Product> products)
        {
            _navigationService = navigationService;
            Products = products;

            AddCommand = new RelayCommand(_ => AddProduct());
            _editCmdRef = new RelayCommand(_ => EditProduct(),   _ => SelectedProduct != null);
            _deleteCmdRef = new RelayCommand(_ => DeleteProduct(), _ => SelectedProduct != null);

            EditCommand = _editCmdRef;
            DeleteCommand = _deleteCmdRef;
        }

        private void AddProduct()
        {
            _navigationService.NavigateTo(new ProductDetailViewModel(_navigationService, Products, null));
        }

        private void EditProduct()
        {
            if (SelectedProduct != null)
                _navigationService.NavigateTo(new ProductDetailViewModel(_navigationService, Products, SelectedProduct));
        }

        private async void DeleteProduct()
        {
            if (SelectedProduct == null) return;

            var ok = await _navigationService.ShowConfirmationAsync(
                "Delete product",
                $"Are you sure you want to delete '{SelectedProduct.Name}'?");
            if (ok) Products.Remove(SelectedProduct);
        }
    }
}