using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1.Models
{
    internal class DatabaseDbContext: DbContext
    {
        public DbSet<Buyer> Buyers { get; set; } // Покупатель
        public DbSet<Sale> Sales { get; set; } // Продажа
        public DbSet<Product> Products { get; set; } // Изделие
        public DbSet<Manufacturing> Manufacturings { get; set; } // Производство
        public DbSet<Component> Components { get; set; }  // Деталь
        public DbSet<Specification> Specifications { get; set; } // Спецификация    
        public DbSet<Supplier> Suppliers { get; set; }  // Поставщик
        public DbSet<Delivery> Deliveries { get; set; } // Поставка
        public DatabaseDbContext(DbContextOptions<DatabaseDbContext> options) : base(options)
        {
        }
    }
}
