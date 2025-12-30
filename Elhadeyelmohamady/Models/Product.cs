using System.ComponentModel.DataAnnotations;

namespace BasetWeb.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [Display(Name = "اسم المنتج")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "الوصف")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "السعر مطلوب")]
        [Display(Name = "السعر")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Display(Name = "الكمية المتاحة")]
        public int AvailableQuantity { get; set; }

        [Display(Name = "صورة المنتج")]
        public string? ImageUrl { get; set; }

        [Display(Name = "رمز المنتج")]
        public string? SKU { get; set; }

        [Display(Name = "الفئة")]
        public string? Category { get; set; }

        // ✅ الجديد (المورد في الإكسل – الشركة في الموقع)
        [Display(Name = "الشركة")]
        public string? Company { get; set; }

        [Display(Name = "نشط")]
        public bool IsActive { get; set; } = true;
    }
}
