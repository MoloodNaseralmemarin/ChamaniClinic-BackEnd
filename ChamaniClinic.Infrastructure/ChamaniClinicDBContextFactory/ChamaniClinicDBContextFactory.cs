using ChamaniClinic.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ChamaniClinic.Infrastructure.Context;

public sealed class ChamaniClinicDBContextFactory : IDesignTimeDbContextFactory<ChamaniClinicDBContext>
{
    public ChamaniClinicDBContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection is not configured. Set the ConnectionStrings__DefaultConnection environment variable before running EF Core design-time commands.");
        }

        var options = new DbContextOptionsBuilder<ChamaniClinicDBContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ChamaniClinicDBContext(options);
    }
}
