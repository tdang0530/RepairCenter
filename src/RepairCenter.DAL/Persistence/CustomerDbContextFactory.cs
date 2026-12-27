using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RepairCenter.DAL.Persistence;

// Dùng khi chạy dotnet ef, không chứa mật khẩu hay connection string cá nhân.
public sealed class CustomerDbContextFactory : IDesignTimeDbContextFactory<CustomerDbContext>
{
    public CustomerDbContext CreateDbContext(string[] args)
    {
        string? connectionString = Environment.GetEnvironmentVariable("REPAIRCENTER_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Hãy đặt REPAIRCENTER_CONNECTION_STRING trước khi chạy dotnet ef.");

        var options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseSqlServer(connectionString, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory_Customers"))
            .Options;
        return new CustomerDbContext(options);
    }
}
