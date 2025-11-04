using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Data
{
    /// <summary>
    /// Contexto de base de datos para el catálogo de productos
    /// </summary>
    public class ProductCatalogContext : DbContext
    {
        public ProductCatalogContext(DbContextOptions<ProductCatalogContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet de productos
        /// </summary>
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración del modelo Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nombre)
                    .IsRequired()
                    .HasMaxLength(200);
            });

            // Datos de semilla (seed data)
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Nombre = "Laptop Dell XPS 15" },
                new Product { Id = 2, Nombre = "Mouse Logitech MX Master" },
                new Product { Id = 3, Nombre = "Teclado Mecánico Corsair" },
                new Product { Id = 4, Nombre = "Monitor Samsung 27\"" },
                new Product { Id = 5, Nombre = "Webcam Logitech C920" }
            );
        }
    }
}
