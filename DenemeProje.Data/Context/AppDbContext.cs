using DenemeProje.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DenemeProje.Data.Context
{
    public class AppDbContext : DbContext
    {
        // 1. Constructor: Sadece bu yeterli.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Division> Divisions { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Varsa diğer configuration dosyalarını (Fluent API) yükler
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // 2. SEED DATA (Başlangıç Verileri)

            modelBuilder.Entity<Department>().HasData(
        new Department
        {
            Id = 1,
            Name = "Bilgi İşlem Dairesi Bşk.",
            Description = "BT Altyapı Hizmetleri", 
        },
        new Department
        {
            Id = 2,
            Name = "İnsan Kaynakları Dairesi Bşk.",
            Description = "Personel İşlemleri",  
        }
    );

            modelBuilder.Entity<Division>().HasData(
                new Division { Id = 1, Name = "Yazılım Geliştirme Şb.", Description="Yazılım" , DepartmentId = 1 },
                new Division { Id = 2, Name = "Ağ ve Sistem Yönetimi Şb.", Description="Network", DepartmentId = 1},
                new Division { Id = 3, Name = "Bordro Tahakkuk Şb.", Description = "Network", DepartmentId = 2 }
            );

            // 3. Base metodu en sonda çağırıyoruz.
            base.OnModelCreating(modelBuilder);
        }
    }
}