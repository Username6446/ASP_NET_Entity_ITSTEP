using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project01.Models;
using Project01.Repositories;
using Project01.ViewModels;

namespace Project01.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;

        public ProductController(ProductRepository productRepository, CategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index(int page = 1, string? category = null)
        {
            IQueryable<Product> products;

            if (!string.IsNullOrWhiteSpace(category))
            {
                products = _productRepository.GetByCategory(category);
            }
            else
            {
                products = _productRepository.Products;
            }

            int count = await products.CountAsync();
            int pageSize = 18;
            int pages = (int)Math.Ceiling((double)count / pageSize);

            products = products
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            var vm = new CatalogVM
            {
                Products = await products.ToListAsync(),
                Categories = await _categoryRepository.Categories.ToListAsync(),
                Category = category,
                Page = page,
                Pages = pages
            };

            return View(vm);
        }

        private async Task<SelectList> GetCategoriesAsync()
        {
            var categories = await _categoryRepository.Categories.ToListAsync();
            return new SelectList(categories, "Id", "Name");
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new ProductCreateVM
            {
                Categories = await GetCategoriesAsync()
            };

            return View(viewModel);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Categories = await GetCategoriesAsync();
                return View(viewModel);
            }

            var result = await _productRepository.CreateAsync(viewModel);

            if (result == null)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("Name", result);
            viewModel.Categories = await GetCategoriesAsync();
            return View(viewModel);
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var product = await _productRepository.GetByIdAsync(id.Value);
            if (product == null) return RedirectToAction("Index");

            var viewModel = new ProductUpdateVM
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                CurrentImage = product.Image,
                Amount = product.Amount,
                CategoryId = product.CategoryId,
                Categories = await GetCategoriesAsync()
            };

            return View(viewModel);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProductUpdateVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Categories = await GetCategoriesAsync();
                return View(viewModel);
            }

            var result = await _productRepository.UpdateAsync(viewModel);

            if (result == null)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("Name", result);
            viewModel.Categories = await GetCategoriesAsync();
            return View(viewModel);
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var result = await _productRepository.DeleteAsync(id.Value);

            if (result == null)
            {
                return RedirectToAction("Index");
            }

            return BadRequest(result);
        }
    }
}
