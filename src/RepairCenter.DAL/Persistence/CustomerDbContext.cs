using Microsoft.EntityFrameworkCore;
using RepairCenter.DAL.Persistence.Configurations;
using RepairCenter.DAL.Persistence.Records;

namespace RepairCenter.DAL.Persistence;

// Context riêng cho module MVP. Thống nhất với team trước khi hợp nhất vào context chung.
public sealed class CustomerDbContext(DbContextOptions<CustomerDbContext> options)
    : DbContext(options)
{
    public DbSet<CustomerRecord> Customers => Set<CustomerRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
    }
}
