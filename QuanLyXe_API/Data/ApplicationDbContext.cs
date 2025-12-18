using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_Shared.Models;

namespace QuanLyDoAn_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<PackageItem> PackageItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<CartPackage> CartPackages { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderPackage> OrderPackages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<PackageItem>()
                .HasKey(pi => new { pi.PackageId, pi.ItemId });

            //modelBuilder.Entity<CartItem>()
            //    .HasKey(ci => new { ci.CartId, ci.ItemId });

            //modelBuilder.Entity<CartPackage>()
            //    .HasKey(cp => new { cp.CartId, cp.PackageId });

            // CartItem

            modelBuilder.Entity<CartItem>()
                .HasKey(ci => ci.CartItemId); // Explicit PK

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Item)
                .WithMany()
                .HasForeignKey(ci => ci.ItemId);

            // CartPackage

            modelBuilder.Entity<CartPackage>()
                .HasKey(ci => ci.CartPackageId); // Explicit PK

            modelBuilder.Entity<CartPackage>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartPackages)
                .HasForeignKey(ci => ci.CartId);

            modelBuilder.Entity<CartPackage>()
                .HasOne(ci => ci.Package)
                .WithMany()
                .HasForeignKey(ci => ci.PackageId);

            modelBuilder.Entity<OrderItem>()
                .HasKey(oi => new { oi.OrderId, oi.ItemId });

            modelBuilder.Entity<OrderPackage>()
                .HasKey(op => new { op.OrderId, op.PackageId });

            // Seed Data
            modelBuilder.Entity<User>().HasData(
                new User 
                { 
                    Id = 1,
                    Username = "admin",
                    Email = "admin@vfstore.com",
                    PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", // "123456"
                    FirstName = "System",
                    LastName = "Admin",
                    PhoneNumber = "0123456789",
                    Address = "123 Admin St",
                    Role = "Admin",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<Item>().HasData(
                new Item
                {
                    Id = 1,
                    Name = "VinFast VF3",
                    Description = "Car,",
                    BasePrice = 299999990,
                    ImageUrl = "/images/VF3.webp",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Item
                {
                    Id = 2,
                    Name = "VinFast VF5",
                    Description = "Car,",
                    BasePrice = 789999990,
                    ImageUrl = "/images/VF5.webp",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Item
                {
                    Id = 3,
                    Name = "Pin 300kWh",
                    Description = "Battery,",
                    BasePrice = 25990000,
                    ImageUrl = "/images/QuanTai.jpg",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<Package>().HasData(
                new Package
                {
                    Id = 1,
                    Name = "Gói đi chợ",
                    Description = "Gói đi chợ dành cho các chị dán hình Labubu",
                    DiscountPercentage = 10,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Package
                {
                    Id = 2,
                    Name = "Gói Luxury",
                    Description = "Gói cao cấp đăng xuất với phong cách",
                    DiscountPercentage = 15,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            modelBuilder.Entity<PackageItem>().HasData(
                new PackageItem
                {
                    PackageId = 1,
                    ItemId = 1,
                    Quantity = 1,
                    IndividualDiscount = 0,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new PackageItem
                {
                    PackageId = 1,
                    ItemId = 3,
                    Quantity = 1,
                    IndividualDiscount = 0,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new PackageItem
                {
                    PackageId = 2,
                    ItemId = 2,
                    Quantity = 1,
                    IndividualDiscount = 0,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new PackageItem
                {
                    PackageId = 2,
                    ItemId = 3,
                    Quantity = 2,
                    IndividualDiscount = 0,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );
        }
    }
}