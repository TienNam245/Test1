using Microsoft.EntityFrameworkCore;
using Test1.Models;

namespace Test1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<NganhHoc> NganhHocs { get; set; }
        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<HocPhan> HocPhans { get; set; }
        public DbSet<DangKy> DangKys { get; set; }
        public DbSet<ChiTietDangKy> ChiTietDangKys { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chỉ định đúng tên bảng trong database
            modelBuilder.Entity<NganhHoc>().ToTable("NganhHoc");
            modelBuilder.Entity<SinhVien>().ToTable("SinhVien");
            modelBuilder.Entity<HocPhan>().ToTable("HocPhan");
            modelBuilder.Entity<DangKy>().ToTable("DangKy");
            modelBuilder.Entity<ChiTietDangKy>().ToTable("ChiTietDangKy");

            // Cấu hình khóa chính composite cho ChiTietDangKy
            modelBuilder.Entity<ChiTietDangKy>()
                .HasKey(ct => new { ct.MaDK, ct.MaHP });
        }
    }
}