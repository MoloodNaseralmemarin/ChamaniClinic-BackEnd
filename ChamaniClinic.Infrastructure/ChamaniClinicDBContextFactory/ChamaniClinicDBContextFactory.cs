using ChamaniClinic.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ChamaniClinic.Infrastructure.Context;

public sealed class ChamaniClinicDBContextFactory : IDesignTimeDbContextFactory<ChamaniClinicDBContext>
{
    private const string ApiUserSecretsId = "ChamaniClinic-Api-Local-Development";

    public ChamaniClinicDBContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(ApiUserSecretsId, typeof(ChamaniClinicDBContextFactory).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection is not configured. Set ConnectionStrings:DefaultConnection in API User Secrets or environment variables.");
        }

        var options = new DbContextOptionsBuilder<ChamaniClinicDBContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ChamaniClinicDBContext(options);
    }
}
