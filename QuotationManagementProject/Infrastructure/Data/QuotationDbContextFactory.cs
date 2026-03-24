using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QuotationManagementProject.Infrastructure.Data
{
    public class QuotationDbContextFactory 
        : IDesignTimeDbContextFactory<QuotationDbContext>
    {
        public QuotationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<QuotationDbContext>();

            optionsBuilder.UseSqlServer(
                @"Server=localhost\SQLEXPRESS;
                  Database=QuotationManagementDB;
                  Trusted_Connection=True;
                  TrustServerCertificate=True;");

            return new QuotationDbContext(optionsBuilder.Options);
        }
    }
}