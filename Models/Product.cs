using System;
using System.Collections.ObjectModel;

namespace ProductManager.Models
{
    public class Product
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;

        public ObservableCollection<Variant> Variants { get; set; } = new();
    }
}