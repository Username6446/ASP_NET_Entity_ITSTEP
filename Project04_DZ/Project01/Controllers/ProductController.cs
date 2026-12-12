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

        public IActionResult Index(string? search, string? category, double? minPrice, double? maxPrice)
        {
            IQueryable<Product> products;

            if (!string.IsNullOrWhiteSpace(search))
            {
                products = _productRepository.SearchByName(search);
            }
            else if (!string.IsNullOrWhiteSpace(category))
            {
                products = _productRepository.GetByCategory(category);
            }
            else if (minPrice != null || maxPrice != null)
            {
                products = _productRepository.GetByPriceRange(minPrice ?? 0, maxPrice ?? double.MaxValue);
            }
            else
            {
                products = _productRepository.Products;
            }

            return View(products);
        }

        private async Task<SelectList> GetCategoriesAsync()
        {
            var categories = await _categoryRepository.Categories.ToListAsync();
            return new SelectList(categories, "Id", "Name");
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new ProductCreateVM
            {
                Categories = await GetCategoriesAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVM viewModel)
        {
            var result = await _productRepository.CreateAsync(viewModel);

            if (result == null)
            {
                return RedirectToAction("Index");
            }

            return BadRequest(result);
        }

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
                Image = product.Image,
                Amount = product.Amount,
                CategoryId = product.CategoryId,
                Categories = await GetCategoriesAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProductUpdateVM viewModel)
        {
            var result = await _productRepository.UpdateAsync(viewModel);

            if (result == null)
            {
                return RedirectToAction("Index");
            }

            return BadRequest(result);
        }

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
