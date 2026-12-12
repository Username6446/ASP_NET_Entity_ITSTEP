using Project01.Services;
using Microsoft.AspNetCore.Mvc;

namespace Project01.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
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
    }
}
