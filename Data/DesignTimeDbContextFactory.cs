using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Contacts.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Используем PostgreSQL для миграций
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=contactappdb;Username=postgres;Password=postgres;");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
