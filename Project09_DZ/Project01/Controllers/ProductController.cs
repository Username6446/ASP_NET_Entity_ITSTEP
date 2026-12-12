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

        private int[] GetPages(int page, int count)
        {
            if (count <= 5)
            {
                return Enumerable.Range(1, count).ToArray();
            }

            if (page <= 3)
            {
                return [1, 2, 3, 4, -1, count];
            }

            if (page >= count - 2)
            {
                return [1, -1, count - 3, count - 2, count - 1, count];
            }

            return [1, -1, page - 1, page, page + 1, -1, count];
        }

        public async Task<IActionResult> Index(int page = 1, string? category = null)
        {
            IQueryable<Product> models;

            if (!string.IsNullOrWhiteSpace(category))
            {
                models = _productRepository.GetByCategory(category);
            }
            else
            {
                models = _productRepository.Products;
            }

            int count = await models.CountAsync();
            int pageSize = 18;
            int pages = (int)Math.Ceiling((double)count / pageSize);

            var products = await models
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var viewModels = products.Select(p => new ProductVM
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Amount = p.Amount,
                Category = p.Category,
                Preview = ProductRepository.GetPreview(p)
            });

            var vm = new CatalogVM
            {
                Products = viewModels,
                Categories = await _categoryRepository.Categories.ToListAsync(),
                Category = category,
                Page = page,
                LastPage = pages,
                Pages = GetPages(page, pages)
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
                Amount = product.Amount,
                CategoryId = product.CategoryId,
                CurrentPreview = ProductRepository.GetPreview(product),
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
