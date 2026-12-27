namespace RepairCenter.DAL.Persistence.Records;

// Kiểu lưu trữ độc lập với tầng BUS.
public sealed class CustomerRecord
{
    public int CustomerId { get; set; }
    public string CustomerCode { get; private set; } = "";
    public int CustomerType { get; set; }
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Note { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
