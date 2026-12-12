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
            .Include(p => p.Images)
            .AsNoTracking();

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);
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

        public static string? GetPreview(Product product)
        {
            string? name = product.Images.FirstOrDefault(i => i.IsPreview)?.Name;
            return name != null ? $"{product.Id}/{name}" : null;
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

        private async Task SaveImagesAsync(Product model, IFormFile? preview, List<IFormFile> images)
        {
            string folderPath = Path.Combine(_imagesPath, model.Id.ToString());

            if (preview != null)
            {
                string? previewName = await _imageService.SaveImageAsync(preview, folderPath);

                if (!string.IsNullOrEmpty(previewName))
                {
                    var oldPreview = model.Images.FirstOrDefault(i => i.IsPreview);

                    if (oldPreview != null)
                    {
                        _imageService.DeleteImage(Path.Combine(folderPath, oldPreview.Name));
                        _context.ProductImages.Remove(oldPreview);
                    }

                    model.Images.Add(new ProductImage { Name = previewName, IsPreview = true });
                }
            }

            if (images.Count > 0)
            {
                var names = await _imageService.SaveImagesAsync(images, folderPath);

                var newImages = names
                    .Where(n => n != null)
                    .Select(n => new ProductImage { Name = n!, IsPreview = false });

                model.Images.AddRange(newImages);
            }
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

            await _context.Products.AddAsync(model);
            await _context.SaveChangesAsync();

            await SaveImagesAsync(model, vm.Preview, vm.Images);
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

            await SaveImagesAsync(model, vm.Preview, vm.Images);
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

            _context.ProductImages.RemoveRange(model.Images);
            _context.Products.Remove(model);
            int res = await _context.SaveChangesAsync();

            if (res != 0)
            {
                _imageService.DeleteDirectory(Path.Combine(_imagesPath, id.ToString()));
            }

            return null;
        }
    }
}
