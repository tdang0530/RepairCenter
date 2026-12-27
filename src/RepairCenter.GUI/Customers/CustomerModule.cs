using System.Windows.Forms;
using System.Text.Json;
using RepairCenter.BUS.Customers;
using RepairCenter.BUS.Enums;
using System.ComponentModel;

namespace RepairCenter.GUI.Customers;

// GUI đọc cấu hình môi trường, gọi BUS; không gọi DbContext hay DAL.
internal static class CustomerModule
{
    internal static CustomerService CreateService()
    {
        var connectionString = Environment.GetEnvironmentVariable("REPAIRCENTER_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(connectionString))
            return new CustomerService(connectionString);

        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (File.Exists(path))
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path));
            if (json.RootElement.TryGetProperty("ConnectionStrings", out var strings) &&
                strings.TryGetProperty("RepairCenter", out var connection) &&
                !string.IsNullOrWhiteSpace(connection.GetString()))
                return new CustomerService(connection.GetString()!);
        }

        throw new InvalidOperationException(
            "Chưa cấu hình REPAIRCENTER_CONNECTION_STRING hoặc appsettings.json (ConnectionStrings:RepairCenter).");
    }

    internal static bool IsDesigner(Control control)
        => LicenseManager.UsageMode == LicenseUsageMode.Designtime || control.Site?.DesignMode == true;

    internal static string TypeText(CustomerType type)
        => type == CustomerType.Business ? "Doanh nghiệp" : "Cá nhân";
}
