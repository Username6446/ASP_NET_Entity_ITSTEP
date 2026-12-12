using Project01.Models;

namespace Project01.ViewModels
{
    public class CartProductVM
    {
        public required Product Product { get; set; }
        public int Count { get; set; }
        public double Sum => Product.Price * Count;
    }
}
