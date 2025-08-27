using System.Collections.ObjectModel;
using System.Windows.Input;
using ProductManager.Commands;
using ProductManager.Models;
using ProductManager.Services;

namespace ProductManager.ViewModels
{
    public class ProductDetailViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;
        private readonly ObservableCollection<Product> _products;
        private readonly Product? _original;

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); Validate(); }
        }

        private decimal _price;
        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); Validate(); }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Variant> Variants { get; set; } = new();

        private Variant? _selectedVariant;
        public Variant? SelectedVariant
        {
            get => _selectedVariant;
            set
            {
                _selectedVariant = value;
                OnPropertyChanged();
                RaiseVariantCommandsCanExecute();
            }
        }

        private VariantOption? _selectedVariantOption;
        public VariantOption? SelectedVariantOption
        {
            get => _selectedVariantOption;
            set
            {
                _selectedVariantOption = value;
                OnPropertyChanged();
                RaiseVariantCommandsCanExecute();
            }
        }

        private bool _isValid;
        public bool IsValid
        {
            get => _isValid;
            set
            {
                if (_isValid == value) return;
                _isValid = value;
                OnPropertyChanged();
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AddVariantCommand { get; }
        public ICommand DeleteVariantCommand { get; }
        public ICommand AddVariantOptionCommand { get; }
        public ICommand DeleteVariantOptionCommand { get; }

        public ProductDetailViewModel(NavigationService nav, ObservableCollection<Product> products, Product? existingProduct)
        {
            _navigationService = nav;
            _products = products;
            _original = existingProduct;

            if (existingProduct != null)
            {
                Name = existingProduct.Name;
                Price = existingProduct.Price;
                Description = existingProduct.Description;
                Variants = new ObservableCollection<Variant>(existingProduct.Variants);
            }

            AddVariantCommand          = new RelayCommand(_ => AddVariant());
            DeleteVariantCommand       = new RelayCommand(_ => DeleteVariant(),       _ => SelectedVariant != null);
            AddVariantOptionCommand    = new RelayCommand(_ => AddVariantOption(),    _ => SelectedVariant != null);
            DeleteVariantOptionCommand = new RelayCommand(_ => DeleteVariantOption(), _ => SelectedVariantOption != null);

            SaveCommand   = new RelayCommand(_ => Save(),   _ => IsValid);
            CancelCommand = new RelayCommand(_ => Cancel());

            Validate(); 
        }

        private void Validate()
        {
            IsValid = !string.IsNullOrWhiteSpace(Name) && Price > 0m;
            (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private void RaiseVariantCommandsCanExecute()
        {
            (DeleteVariantCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (AddVariantOptionCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteVariantOptionCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private void AddVariant()
        {
            var v = new Variant { Name = string.Empty };
            Variants.Add(v);
            SelectedVariant = v;
        }

        private void DeleteVariant()
        {
            if (SelectedVariant != null)
            {
                Variants.Remove(SelectedVariant);
                SelectedVariant = null;
            }
        }

        private void AddVariantOption()
        {
            if (SelectedVariant != null)
            {
                var opt = new VariantOption { Value = string.Empty };
                SelectedVariant.Options.Add(opt);
                SelectedVariantOption = opt;
            }
        }

        private void DeleteVariantOption()
        {
            if (SelectedVariant != null && SelectedVariantOption != null)
            {
                SelectedVariant.Options.Remove(SelectedVariantOption);
                SelectedVariantOption = null;
            }
        }

        private void Save()
        {
            if (_original == null)
            {
                _products.Add(new Product
                {
                    Name = Name,
                    Price = Price,
                    Description = Description,
                    Variants = Variants
                });
            }
            else
            {
                _original.Name = Name;
                _original.Price = Price;
                _original.Description = Description;
                _original.Variants = Variants;
            }

            _navigationService.NavigateTo(new ProductListViewModel(_navigationService, _products));
        }

        private void Cancel()
        {
            _navigationService.NavigateTo(new ProductListViewModel(_navigationService, _products));
        }
    }
}
