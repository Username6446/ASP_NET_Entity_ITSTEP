using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Project01.ViewModels
{
    public class ProductUpdateVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Обов'язкове поле")]
        [MaxLength(255, ErrorMessage = "Максимальна довжина 255 символів")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Обов'язкове поле")]
        [Range(0, double.MaxValue, ErrorMessage = "Ціна не може бути від'ємною")]
        public double? Price { get; set; }

        public string? Description { get; set; }

        public IFormFile? Preview { get; set; }

        public List<IFormFile> Images { get; set; } = [];

        public string? CurrentPreview { get; set; }

        [Required(ErrorMessage = "Обов'язкове поле")]
        [Range(0, int.MaxValue, ErrorMessage = "Кількість не може бути від'ємною")]
        public int? Amount { get; set; }

        [Required(ErrorMessage = "Оберіть категорію")]
        public int? CategoryId { get; set; }

        public SelectList? Categories { get; set; }
    }
}
