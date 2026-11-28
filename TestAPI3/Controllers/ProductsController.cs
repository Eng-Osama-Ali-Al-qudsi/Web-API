using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestAPI3.Data;
using TestAPI3.DTOs;
using TestAPI3.Models;

namespace TestAPI3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly DataBaseContext _context;

        public ProductsController(DataBaseContext context)
        {
            _context = context;
        }

        // ========================================
        // 1. عرض جميع المنتجات GET
        // ========================================

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .ToListAsync();

            return Ok(products);
        }

        // ========================================
        // 2. عرض منتج محدد بواسطة المعرف GET
        // ========================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            return Ok(product);
        }

        // ========================================
        // 3. إضافة منتج جديد POST
        // ========================================

        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            ProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Products.AddAsync(product);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetProduct),
                new { id = product.Id },
                product);
        }

        // ========================================
        // 4. تعديل بيانات منتج PUT
        // ========================================

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(
            int id, ProductDto dto)
        {
            var product = await _context.Products
                .FindAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Product updated successfully.",
                product
            });
        }

        // ========================================
        // 5. حذف منتج DELETE
        // ========================================

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products
                .FindAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}