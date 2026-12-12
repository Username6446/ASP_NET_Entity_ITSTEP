using Project01.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Project01.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(e =>
            {
                e.HasKey(c => c.Id);

                e.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(50);

                e.Property(c => c.Description)
                .HasColumnType("text");

                e.Property(c => c.Image)
                .HasMaxLength(50);
            });

            modelBuilder.Entity<Product>(e =>
            {
                e.HasKey(p => p.Id);

                e.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(255);

                e.Property(p => p.Description)
                .HasColumnType("text");

                e.Property(p => p.Image)
                .HasMaxLength(255);
            });

            modelBuilder.Entity<ProductImage>(e =>
            {
                e.HasKey(p => p.Id);

                e.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);
            });

            modelBuilder.Entity<ApplicationUser>(e =>
            {
                e.Property(u => u.FirstName)
                .HasMaxLength(100);

                e.Property(u => u.LastName)
                .HasMaxLength(100);

                e.Property(u => u.Image)
                .HasMaxLength(50);
            });

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Images)
                .WithOne(pi => pi.Product)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();
        }
    }
}
