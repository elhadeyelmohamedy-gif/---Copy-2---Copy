using System.ComponentModel.DataAnnotations;

namespace BasetWeb.Models
{
    public class Cart
    {
        public int Id { get; set; }
        
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        
        public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
        
        public int TotalItems => Items.Sum(item => item.Quantity);
    }
    
    public class CartItem
    {
        public int Id { get; set; }
        
        public int CartId { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public string ProductName { get; set; } = string.Empty;
        
        [Required]
        public decimal Price { get; set; }
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "الكمية يجب أن تكون أكبر من صفر")]
        public int Quantity { get; set; } = 1;
        
        public string? ImageUrl { get; set; }
        
        public string? Category { get; set; }
        
        public decimal TotalPrice => Price * Quantity;
        
        public DateTime AddedDate { get; set; } = DateTime.Now;
    }
}