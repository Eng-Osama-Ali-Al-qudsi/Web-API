using System.ComponentModel.DataAnnotations;

namespace TestAPI3.DTOs
{
    public class ProductDto
    {
        // اسم المنتج
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // وصف المنتج
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        // سعر المنتج
        [Range(typeof(decimal), "0", "999999999")]
        public decimal Price { get; set; }

        // الكمية المتوفرة
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}