using Microsoft.EntityFrameworkCore;
using FlightBookingCore.Models;

namespace FlightBookingCore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<SanBay> SanBays { get; set; }
        public DbSet<ChuyenBay> ChuyenBays { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<DatVe> DatVes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình quan hệ ChuyenBay - SanBay (tránh lỗi multiple cascade)
            modelBuilder.Entity<ChuyenBay>()
                .HasOne(c => c.SanBayDi)
                .WithMany(s => s.ChuyenBaysDi)
                .HasForeignKey(c => c.MaSanBayDi)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChuyenBay>()
                .HasOne(c => c.SanBayDen)
                .WithMany(s => s.ChuyenBaysDen)
                .HasForeignKey(c => c.MaSanBayDen)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}