using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using YANAgrigorieva_kt_42_22.Database;

namespace YANAgrigorieva_kt_42_22
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TeacherDbContext>
    {
        public TeacherDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TeacherDbContext>();
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=UniversityDb;Trusted_Connection=True;TrustServerCertificate=True;"
            ); return new TeacherDbContext(optionsBuilder.Options);
        }
    }
}