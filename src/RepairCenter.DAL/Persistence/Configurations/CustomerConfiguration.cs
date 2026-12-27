using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairCenter.DAL.Persistence.Records;

namespace RepairCenter.DAL.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<CustomerRecord>
{
    public void Configure(EntityTypeBuilder<CustomerRecord> builder)
    {
        builder.ToTable("Customers", table =>
            table.HasCheckConstraint("CK_Customers_CustomerType", "[CustomerType] IN (1, 2)"));
        builder.HasKey(x => x.CustomerId);
        builder.Property(x => x.CustomerId).UseIdentityColumn();

        // Mã tự sinh từ ID ở SQL Server, không xung đột khi thêm đồng thời.
        builder.Property(x => x.CustomerCode)
            .HasMaxLength(12).IsUnicode(false)
            .HasComputedColumnSql(
                "'KH' + CASE WHEN [CustomerId] < 1000000 " +
                "THEN RIGHT('000000' + CONVERT(varchar(10), [CustomerId]), 6) " +
                "ELSE CONVERT(varchar(10), [CustomerId]) END", stored: true);
        builder.HasIndex(x => x.CustomerCode).IsUnique();

        builder.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.Address).HasMaxLength(255);
        builder.Property(x => x.Note).HasMaxLength(500);
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.HasIndex(x => x.Phone); // Không UNIQUE vì nghiệp vụ chỉ cảnh báo trùng.
    }
}
