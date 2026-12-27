using System.Net.Mail;
using System.Text.RegularExpressions;
using RepairCenter.BUS.Entities;
using RepairCenter.BUS.Enums;
using RepairCenter.DAL.Persistence.Records;
using RepairCenter.DAL.Repositories;

namespace RepairCenter.BUS.Customers;

public sealed class CustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(string connectionString)
        : this(new CustomerRepository(connectionString)) {}

    // Có thể truyền repository giả lập khi kiểm thử hoặc thay đổi tầng DAL.
    public CustomerService(ICustomerRepository repository)
        => _repository = repository ?? throw new ArgumentNullException(nameof(repository));

    public IReadOnlyList<Customer> GetAll(string keyword = "", CustomerType? type = null, bool? active = null)
        => _repository.GetAll((keyword ?? "").Trim(), (int?)type, active)
            .Select(Map).ToList();

    public Customer? GetById(int id)
    {
        var record = _repository.GetById(id);
        return record is null ? null : Map(record);
    }

    public static string NormalizePhone(string phone)
    {
        string value = Regex.Replace(phone ?? "", @"[\s().-]", "");
        if (value.StartsWith("+84", StringComparison.Ordinal))
            value = "0" + value[3..];
        return value;
    }

    public void Validate(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        customer.CustomerName = (customer.CustomerName ?? "").Trim();
        customer.Phone = NormalizePhone(customer.Phone);
        customer.Email = (customer.Email ?? "").Trim();
        customer.Address = (customer.Address ?? "").Trim();
        customer.Note = (customer.Note ?? "").Trim();

        if (customer.CustomerId < 0) throw new ArgumentException("ID khách hàng không hợp lệ.");
        if (!Enum.IsDefined(customer.CustomerType))
            throw new ArgumentException("Vui lòng chọn loại khách hàng.");
        if (customer.CustomerName.Length == 0 || customer.CustomerName.Length > 150)
            throw new ArgumentException("Tên khách hàng bắt buộc, tối đa 150 ký tự.");
        if (!Regex.IsMatch(customer.Phone, @"^0[0-9]{9,10}$"))
            throw new ArgumentException("Vui lòng nhập số điện thoại Việt Nam gồm 10–11 chữ số, bắt đầu bằng 0.");

        if (customer.Email.Length > 150)
            throw new ArgumentException("Email tối đa 150 ký tự.");
        if (customer.Email.Length > 0 &&
            (!MailAddress.TryCreate(customer.Email, out var email)
             || email.Address != customer.Email || !email.Host.Contains('.')))
            throw new ArgumentException("Email không hợp lệ.");

        if (customer.Address.Length > 255)
            throw new ArgumentException("Địa chỉ tối đa 255 ký tự.");
        if (customer.Note.Length > 500)
            throw new ArgumentException("Ghi chú tối đa 500 ký tự.");
    }

    public bool IsPhoneExists(string phone, int excludeId = 0)
        => _repository.IsPhoneExists(NormalizePhone(phone), excludeId);

    public int Save(Customer customer, bool allowDuplicatePhone = false)
    {
        Validate(customer);

        // Số điện thoại trùng chỉ cảnh báo; GUI cần hỏi xác nhận.
        if (!allowDuplicatePhone && IsPhoneExists(customer.Phone, customer.CustomerId))
            throw new DuplicatePhoneException();

        var record = new CustomerRecord
        {
            CustomerId = customer.CustomerId,
            CustomerType = (int)customer.CustomerType,
            CustomerName = customer.CustomerName,
            Phone = customer.Phone,
            Email = Optional(customer.Email),
            Address = Optional(customer.Address),
            Note = Optional(customer.Note)
        };

        if (customer.CustomerId == 0)
            return _repository.Insert(record);

        if (!_repository.Update(record))
            throw new InvalidOperationException("Không tìm thấy khách hàng cần cập nhật.");
        return customer.CustomerId;
    }

    public void SetActive(int id, bool active)
    {
        if (!_repository.SetActive(id, active))
            throw new InvalidOperationException("Không tìm thấy khách hàng.");
    }

    private static string? Optional(string value) => value.Length == 0 ? null : value;

    private static Customer Map(CustomerRecord record) => new()
    {
        CustomerId = record.CustomerId,
        CustomerCode = record.CustomerCode,
        CustomerType = (CustomerType)record.CustomerType,
        CustomerName = record.CustomerName,
        Phone = record.Phone,
        Email = record.Email ?? "",
        Address = record.Address ?? "",
        Note = record.Note ?? "",
        IsActive = record.IsActive,
        CreatedAt = record.CreatedAt,
        UpdatedAt = record.UpdatedAt
    };
}
