namespace RepairCenter.BUS.Customers;

public sealed class DuplicatePhoneException()
    : Exception("Số điện thoại này đã tồn tại trong hệ thống.")
{
}
