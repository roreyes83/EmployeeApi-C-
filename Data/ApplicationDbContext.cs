using Microsoft.EntityFrameworkCore;
using EmployeeApi.Models;
namespace EmployeeApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Position).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Department).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Salary).HasColumnType("decimal(18,2)");
            });

            // Datos de prueba
            /*modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    FirstName = "Juan",
                    LastName = "Pérez",
                    Email = "juan.perez@example.com",
                    Phone = "0999999999",
                    Position = "Desarrollador Senior",
                    Department = "TI",
                    HireDate = new DateTime(2020, 1, 15),
                    Salary = 3500.00m
                },
                new Employee
                {
                    Id = 2,
                    FirstName = "María",
                    LastName = "González",
                    Email = "maria.gonzalez@example.com",
                    Phone = "0988888888",
                    Position = "Gerente de Proyectos",
                    Department = "Administración",
                    HireDate = new DateTime(2019, 5, 20),
                    Salary = 4200.00m
                },
                new Employee
                {
                    Id = 3,
                    FirstName = "Carlos",
                    LastName = "Rodríguez",
                    Email = "carlos.rodriguez@example.com",
                    Phone = "0977777777",
                    Position = "Analista de Datos",
                    Department = "TI",
                    HireDate = new DateTime(2021, 3, 10),
                    Salary = 3000.00m
                }
            );*/

        }


    }
}
