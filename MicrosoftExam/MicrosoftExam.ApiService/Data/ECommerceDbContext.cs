using Microsoft.EntityFrameworkCore;

namespace MicrosoftExam.ApiService.Data;

public class ECommerceDbContext : DbContext
{
    public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options) : base(options)
    {
    }

    public DbSet<ProductEntity> Products { get; set; }
    public DbSet<PromoCodeEntity> PromoCodes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductEntity>().HasData(
            new ProductEntity { Id = 1, Name = "Ordinateur Portable", Price = 899.99m, Stock = 15 },
            new ProductEntity { Id = 2, Name = "Souris Sans Fil", Price = 29.99m, Stock = 50 },
            new ProductEntity { Id = 3, Name = "Clavier Mécanique", Price = 79.99m, Stock = 30 },
            new ProductEntity { Id = 4, Name = "Écran 27 pouces", Price = 349.99m, Stock = 10 },
            new ProductEntity { Id = 5, Name = "Webcam HD", Price = 59.99m, Stock = 25 }
        );

        modelBuilder.Entity<PromoCodeEntity>().HasData(
            new PromoCodeEntity { Id = 1, Code = "DISCOUNT20", DiscountRate = 0.20m },
            new PromoCodeEntity { Id = 2, Code = "DISCOUNT10", DiscountRate = 0.10m }
        );
    }
}
