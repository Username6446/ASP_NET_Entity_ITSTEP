using Project01.Models;

namespace Project01.ViewModels
{
    public class CatalogVM
    {
        public IEnumerable<Product> Products { get; set; } = [];
        public IEnumerable<Category> Categories { get; set; } = [];
        public string? Category { get; set; }
        public int Page { get; set; } = 1;
        public int Pages { get; set; } = 1;
    }
}
