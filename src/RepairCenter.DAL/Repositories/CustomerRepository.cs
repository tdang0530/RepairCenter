using Microsoft.EntityFrameworkCore;
using RepairCenter.DAL.Persistence;
using RepairCenter.DAL.Persistence.Records;

namespace RepairCenter.DAL.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly DbContextOptions<CustomerDbContext> _options;

    public CustomerRepository(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Chưa cấu hình kết nối SQL Server.", nameof(connectionString));

        _options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseSqlServer(connectionString, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory_Customers"))
            .Options;
    }

    private CustomerDbContext OpenContext() => new(_options);

    public IReadOnlyList<CustomerRecord> GetAll(string keyword, int? type, bool? isActive)
    {
        using var db = OpenContext();
        var query = db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(c => c.CustomerCode.Contains(keyword)
                || c.CustomerName.Contains(keyword) || c.Phone.Contains(keyword));

        if (type.HasValue)
            query = query.Where(c => c.CustomerType == type.Value);

        if (isActive.HasValue)
            query = query.Where(c => c.IsActive == isActive.Value);

        return query.OrderByDescending(c => c.CustomerId).ToList();
    }

    public CustomerRecord? GetById(int id)
    {
        using var db = OpenContext();
        return db.Customers.AsNoTracking().SingleOrDefault(c => c.CustomerId == id);
    }

    public bool IsPhoneExists(string phone, int excludeId)
    {
        using var db = OpenContext();
        return db.Customers.Any(c => c.Phone == phone && c.CustomerId != excludeId);
    }

    public int Insert(CustomerRecord record)
    {
        using var db = OpenContext();
        record.IsActive = true;
        record.CreatedAt = DateTime.UtcNow;
        db.Customers.Add(record);
        db.SaveChanges();
        return record.CustomerId;
    }

    public bool Update(CustomerRecord record)
    {
        using var db = OpenContext();
        var current = db.Customers.Find(record.CustomerId);
        if (current is null) return false;

        current.CustomerName = record.CustomerName;
        current.CustomerType = record.CustomerType;
        current.Phone = record.Phone;
        current.Email = record.Email;
        current.Address = record.Address;
        current.Note = record.Note;
        current.UpdatedAt = DateTime.UtcNow;
        // Không thay đổi mã, trạng thái hoặc ngày tạo từ dialog chỉnh sửa.
        db.SaveChanges();
        return true;
    }

    public bool SetActive(int id, bool active)
    {
        using var db = OpenContext();
        var current = db.Customers.Find(id);
        if (current is null) return false;

        current.IsActive = active;
        current.UpdatedAt = DateTime.UtcNow;
        db.SaveChanges();
        return true;
    }
    // Không cung cấp Delete: bảo toàn lịch sử giao dịch.
}
