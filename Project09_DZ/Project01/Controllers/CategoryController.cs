using Project01.Models;
using Project01.Repositories;
using Project01.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Project01.Controllers
{
    [Authorize(Roles = "admin")]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoryController(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index()
        {
            IEnumerable<Category> categories = _categoryRepository.Categories;

            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var result = await _categoryRepository.CreateAsync(viewModel);

            if(result == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            var category = await _categoryRepository.GetByIdAsync((int)id);

            if (category == null)
            {
                return RedirectToAction("Index");
            }

            var viewModel = new CategoryUpdateVM
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CategoryUpdateVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var result = await _categoryRepository.UpdateAsync(viewModel);

            if(result == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return BadRequest(result);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id != null)
            {
                var result =  await _categoryRepository.DeleteAsync((int)id);
                if(result != null)
                {
                    return BadRequest(result);
                }
            }

            return RedirectToAction("Index");
        }
    }
}
