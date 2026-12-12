namespace Project01.ViewModels
{
    public class CartVM
    {
        public List<CartProductVM> Items { get; set; } = [];
        public double Total => Items.Sum(i => i.Sum);
    }
}
