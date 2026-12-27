using RepairCenter.BUS.Enums;

namespace RepairCenter.BUS.Entities;

public sealed class Customer
{
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = "";
    public CustomerType CustomerType { get; set; } = CustomerType.Individual;
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string Note { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
