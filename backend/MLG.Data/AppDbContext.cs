using Microsoft.EntityFrameworkCore;
using MLG.Entities;

namespace MLG.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Store> Stores => Set<Store>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductStore> ProductStores => Set<ProductStore>();
        public DbSet<CustomerProduct> CustomerProducts => Set<CustomerProduct>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Customer

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers", "dbo");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.FirstName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(c => c.LastName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(c => c.Address)
                    .HasMaxLength(250)
                    .IsRequired();

                entity.Property(c => c.Email)
                    .HasMaxLength(254)
                    .IsRequired();

                entity.Property(c => c.PasswordHash)
                    .HasMaxLength(512)
                    .IsRequired();

                entity.HasIndex(c => c.Email).IsUnique();
            });

            // Store
            modelBuilder.Entity<Store>(entity =>
            {
                entity.ToTable("Stores", "dbo");
                entity.HasKey(s => s.Id);

                entity.Property(s => s.BranchName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(s => s.Address)
                    .HasMaxLength(250)
                    .IsRequired();
            });



            // Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products", "dbo");
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Code)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(p => p.Description)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(p => p.Price)
                    .HasPrecision(18, 2)
                    .IsRequired();

                entity.Property(p => p.ImageUrl)
                    .HasMaxLength(2048)
                    .IsRequired();

                entity.Property(p => p.Stock)
                    .IsRequired();

                entity.HasIndex(p => p.Code).IsUnique();
            });


            // ProductStore
            modelBuilder.Entity<ProductStore>(entity =>
            {
                entity.ToTable("ProductStores", "dbo");

                entity.HasKey(ps => new
                {
                    ps.ProductId,
                    ps.StoreId
                });

                entity.Property(ps => ps.AssignedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()")
                    .IsRequired();

                entity.HasOne(ps => ps.Product)
                    .WithMany(p => p.ProductStores)
                    .HasForeignKey(ps => ps.ProductId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(ps => ps.Store)
                    .WithMany(s => s.ProductStores)
                    .HasForeignKey(ps => ps.StoreId)
                    .OnDelete(DeleteBehavior.NoAction);
            });


            // CustomerProduct
            modelBuilder.Entity<CustomerProduct>(entity =>
            {
                entity.ToTable("CustomerProducts", "dbo");
                entity.HasKey(cp => cp.Id);

                entity.Property(cp => cp.Quantity)
                    .IsRequired();

                entity.Property(cp => cp.PurchasedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()")
                    .IsRequired();

                entity.HasOne(cp => cp.Customer)
                    .WithMany(c => c.CustomerProducts)
                    .HasForeignKey(cp => cp.CustomerId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(cp => cp.Product)
                    .WithMany(p => p.CustomerProducts)
                    .HasForeignKey(cp => cp.ProductId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}


