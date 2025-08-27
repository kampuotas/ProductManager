using System.Collections.ObjectModel;
using ProductManager.Models;
using ProductManager.Services;

namespace ProductManager.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
    private readonly ObservableCollection<Product> _products;

        private BaseViewModel? _currentViewModel;
        public BaseViewModel? CurrentViewModel
        {
            get => _currentViewModel;
            set { _currentViewModel = value; OnPropertyChanged(); }
        }

        public MainWindowViewModel(NavigationService nav, ProductStore store)
        {
            _products = store.Products;

            nav.OnViewModelChanged += vm => CurrentViewModel = vm;

            _products.Add(new Product { Name = "T-Shirt", Price = 19.99m, Description = "Cotton tee" });

            nav.NavigateTo(new ProductListViewModel(nav, _products));
        }
    }
}