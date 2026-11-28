using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace TestAPI3.Models
{
    public class Product
    {
        // المعرف الأساسي للمنتج
        [Key]
        public int Id { get; set; }

        // اسم المنتج
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // وصف المنتج
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        // سعر المنتج
        [Precision(18, 2)]
        [Range(0, 999999999)]
        public decimal Price { get; set; }

        // الكمية المتوفرة
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        // تاريخ إضافة المنتج
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}