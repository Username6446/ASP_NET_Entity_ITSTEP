using Microsoft.EntityFrameworkCore;
using Project01.Data;
using Project01.Models;
using Project01.Services;
using Project01.ViewModels;

namespace Project01.Repositories
{
    public class ProductRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ImageService _imageService;
        private readonly string _imagesPath;

        public ProductRepository(ApplicationDbContext context, IWebHostEnvironment environment, ImageService imageService)
        {
            _context = context;
            _imageService = imageService;
            _imagesPath = Path.Combine(environment.WebRootPath, "images", "products");
        }

        public IQueryable<Product> Products => _context.Products
            .Include(p => p.Category)
            .AsNoTracking();

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product?> GetByNameAsync(string name)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> IsExistsAsync(string name)
        {
            return await GetByNameAsync(name) != null;
        }

        public IQueryable<Product> SearchByName(string name)
        {
            return Products.Where(p => p.Name.ToLower().Contains(name.ToLower()));
        }

        public IQueryable<Product> GetByCategory(string categoryName)
        {
            return Products.Where(p => p.Category!.Name.ToLower() == categoryName.ToLower());
        }

        public IQueryable<Product> GetByPriceRange(double from, double to)
        {
            return Products.Where(p => p.Price >= from && p.Price <= to);
        }

        private async Task<string?> CheckAsync(string? name, double? price, int? amount, int? categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Назва товару є обов'язковою";
            }

            if (price == null || price < 0)
            {
                return "Ціна має бути 0 або більше";
            }

            if (amount == null || amount < 0)
            {
                return "Кількість має бути 0 або більше";
            }

            if (categoryId == null)
            {
                return "Категорія є обов'язковою";
            }

            if (!await _context.Categories.AnyAsync(c => c.Id == categoryId))
            {
                return $"Категорію за id '{categoryId}' не знайдено";
            }

            return null;
        }

        private void DeleteImage(string? imageName)
        {
            if (string.IsNullOrEmpty(imageName) || imageName.StartsWith("http"))
            {
                return;
            }

            _imageService.DeleteImage(Path.Combine(_imagesPath, imageName));
        }

        public async Task<string?> CreateAsync(ProductCreateVM vm)
        {
            var error = await CheckAsync(vm.Name, vm.Price, vm.Amount, vm.CategoryId);
            if (error != null)
            {
                return error;
            }

            if (await IsExistsAsync(vm.Name!))
            {
                return $"Товар '{vm.Name}' вже існує";
            }

            var model = new Product
            {
                Name = vm.Name!,
                Description = vm.Description,
                Price = vm.Price!.Value,
                Amount = vm.Amount!.Value,
                CategoryId = vm.CategoryId!.Value
            };

            if (vm.Image != null)
            {
                model.Image = await _imageService.SaveImageAsync(vm.Image, _imagesPath);
            }

            await _context.Products.AddAsync(model);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> UpdateAsync(ProductUpdateVM vm)
        {
            var error = await CheckAsync(vm.Name, vm.Price, vm.Amount, vm.CategoryId);
            if (error != null)
            {
                return error;
            }

            if (await Products.AnyAsync(p => p.Name.ToLower() == vm.Name!.ToLower() && p.Id != vm.Id))
            {
                return $"Товар '{vm.Name}' вже існує";
            }

            var model = await GetByIdAsync(vm.Id);

            if (model == null)
            {
                return $"Товар за id '{vm.Id}' не знайдено";
            }

            model.Name = vm.Name!;
            model.Description = vm.Description;
            model.Price = vm.Price!.Value;
            model.Amount = vm.Amount!.Value;
            model.CategoryId = vm.CategoryId!.Value;

            if (vm.Image != null)
            {
                var newImage = await _imageService.SaveImageAsync(vm.Image, _imagesPath);

                if (newImage != null)
                {
                    DeleteImage(model.Image);
                    model.Image = newImage;
                }
            }

            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> DeleteAsync(int id)
        {
            var model = await GetByIdAsync(id);

            if (model == null)
            {
                return $"Товар за id '{id}' не знайдено";
            }

            string? modelImage = model.Image;

            _context.Products.Remove(model);
            int res = await _context.SaveChangesAsync();

            if (res != 0)
            {
                DeleteImage(modelImage);
            }

            return null;
        }
    }
}
