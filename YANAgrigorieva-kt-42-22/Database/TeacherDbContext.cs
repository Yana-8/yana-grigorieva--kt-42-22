using Microsoft.EntityFrameworkCore;
using YANAgrigorieva_kt_42_22.Models;
using YANAgrigorieva_kt_42_22.Database.Configurations;

namespace YANAgrigorieva_kt_42_22.Database
{
    public class TeacherDbContext : DbContext
    {
        public TeacherDbContext(DbContextOptions<TeacherDbContext> options)
            : base(options) { }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<AcademicDegree> AcademicDegrees { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Load> Loads { get; set; }
        public DbSet<Discipline> Disciplines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Регистрация конфигураций
            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            modelBuilder.ApplyConfiguration(new TeacherConfiguration());
            
            // Добавьте остальные конфигурации...
        }
    }
}