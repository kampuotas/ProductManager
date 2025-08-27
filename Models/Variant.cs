using System.Collections.ObjectModel;

namespace ProductManager.Models
{
    public class Variant
    {
        public string Name { get; set; } = string.Empty;
        public ObservableCollection<VariantOption> Options { get; set; } = new();
    }
}