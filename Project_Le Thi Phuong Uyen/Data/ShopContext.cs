using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Project_Le_Thi_Phuong_Uyen.Models;

namespace Project_Le_Thi_Phuong_Uyen.Data
{
    public class ShopContext : DbContext
    {
        public ShopContext(DbContextOptions<ShopContext> options)
            : base(options)
        {
        }

        public DbSet<Project_Le_Thi_Phuong_Uyen.Models.Product> Product { get; set; } = default!;
        public DbSet<Project_Le_Thi_Phuong_Uyen.Models.Category> Category { get; set; } = default!;
        public DbSet<Project_Le_Thi_Phuong_Uyen.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Project_Le_Thi_Phuong_Uyen.Models.Order> Order { get; set; } = default!;
        public DbSet<Project_Le_Thi_Phuong_Uyen.Models.OrderDetail> OrderDetail { get; set; } = default!;
        public DbSet<Review> Review { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Gọi base để đảm bảo các cấu hình mặc định của Identity (nếu sau này dùng) vẫn chạy
            base.OnModelCreating(modelBuilder);

            // --- Cấu hình định dạng tiền tệ (Decimal) ---
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            // Bổ sung thêm cho OrderDetail (bạn thiếu cái này ở code cũ)
            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.UnitPrice)
                .HasColumnType("decimal(18,2)");

            // --- CẤU HÌNH QUAN TRỌNG: XỬ LÝ XÓA CUSTOMER ---
            // Khi xóa Customer -> Giữ lại Review, set CustomerID trong Review thành NULL
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CustomerID)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}