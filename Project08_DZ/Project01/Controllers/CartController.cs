using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project01.Repositories;
using Project01.Services;
using Project01.ViewModels;

namespace Project01.Controllers
{
    public class CartController : Controller
    {
        private readonly ProductRepository _productRepository;

        public CartController(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IActionResult> Index()
        {
            var items = CartService.GetItems(HttpContext.Session);
            var ids = items.Select(i => i.ProductId).ToList();

            var products = await _productRepository.Products
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();

            var vm = new CartVM();

            foreach (var item in items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);

                if (product == null)
                {
                    CartService.RemoveFromCart(HttpContext.Session, item.ProductId);
                    continue;
                }

                vm.Items.Add(new CartProductVM
                {
                    Product = product,
                    Count = Math.Min(item.Count, product.Amount)
                });
            }

            return View(vm);
        }

        public IActionResult AddToCart(int productId)
        {
            CartService.AddToCart(HttpContext.Session, productId);
            return RedirectToAction("Index", "Product");
        }

        public IActionResult RemoveFromCart(int productId)
        {
            CartService.RemoveFromCart(HttpContext.Session, productId);
            return RedirectToAction("Index", "Product");
        }

        public async Task<IActionResult> Increase(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            if (product != null)
            {
                CartService.Increase(HttpContext.Session, productId, product.Amount);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Decrease(int productId)
        {
            CartService.Decrease(HttpContext.Session, productId);
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int productId)
        {
            CartService.RemoveFromCart(HttpContext.Session, productId);
            return RedirectToAction("Index");
        }
    }
}
