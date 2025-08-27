using System.Collections.ObjectModel;
using ProductManager.Models;

namespace ProductManager.Services
{
    public class ProductStore
    {
        public ObservableCollection<Product> Products { get; } = new();

        public void Add(Product p) => Products.Add(p);
        public void Remove(Product p) => Products.Remove(p);
    }
}
