using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project01.Data;
using Project01.Models;
using Project01.ViewModels;

namespace Project01.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {
            IQueryable<Product> products = _context.Products;

            int count = products.Count();
            int pageSize = 18;
            int pages = (int)Math.Ceiling((double)count / pageSize);

            products = products.Skip((page - 1) * pageSize).Take(pageSize);

            var vm = new CatalogVM
            {
                Products = products,
                Page = page,
                Pages = pages
            };

            return View(vm);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.ToListAsync();

            var viewModel = new ProductCreateVM
            {
                Categories = new SelectList(categories, "Id", "Name")
            };
            
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVM viewModel)
        {
            var product = new Product
            {
                Name = viewModel.Name ?? "Без назви",
                Price = viewModel.Price ?? 0,
                Description = viewModel.Description,
                Image = viewModel.Image,
                Amount = viewModel.Amount ?? 0,
                CategoryId = viewModel.CategoryId!.Value
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return RedirectToAction("Index");

            var categories = await _context.Categories.ToListAsync();

            var viewModel = new ProductUpdateVM
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Image = product.Image,
                Amount = product.Amount,
                CategoryId = product.CategoryId,
                Categories = new SelectList(categories, "Id", "Name")
            };
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProductUpdateVM viewModel)
        {
            var product = new Product
            {
                Id = viewModel.Id,
                Image = viewModel.Image,
                Name = viewModel.Name!,
                Price = viewModel.Price ?? 0,
                Description = viewModel.Description,
                Amount = viewModel.Amount ?? 0,
                CategoryId = viewModel.CategoryId!.Value
            };

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id != null)
            {
                var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

                if (product != null)
                {
                    _context.Products.Remove(product);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
