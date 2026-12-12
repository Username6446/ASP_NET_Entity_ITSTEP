using Project01.Models;

namespace Project01.ViewModels
{
    public class ProductVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Price { get; set; }
        public string? Preview { get; set; }
        public int Amount { get; set; }
        public Category? Category { get; set; }
    }
}