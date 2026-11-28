using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TestAPI3.Models;

namespace TestAPI3.Data
{
    public class DataBaseContext : IdentityDbContext
    {
        // تمرير إعدادات الاتصال بقاعدة البيانات
        public DataBaseContext(
            DbContextOptions<DataBaseContext> options)
            : base(options)
        {
        }

        // جدول المنتجات
        public DbSet<Product> Products { get; set; } = null!;
    }
}