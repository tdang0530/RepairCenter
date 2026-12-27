using System.Drawing;
using System.Windows.Forms;
using System.Data;
using RepairCenter.BUS.Customers;
using RepairCenter.BUS.Entities;
using RepairCenter.BUS.Enums;
using RepairCenter.GUI.Customers;
using RepairCenter.GUI.Dialogs;

namespace RepairCenter.GUI.Controls;

public partial class UCCustomerList : UserControl
{
    private CustomerService? _service;
    private bool _ready;
    private bool _binding;

    public UCCustomerList()
    {
        InitializeComponent();
    }

    public UCCustomerList(CustomerService service) : this()
        => _service = service;

    private CustomerService Service => _service ??= CustomerModule.CreateService();

    private void UCCustomerList_Load(object? sender, EventArgs e)
    {
        if (CustomerModule.IsDesigner(this) || _ready) return;
        cboCustomerType.SelectedIndex = 0;
        cboStatus.SelectedIndex = 0;
        _ready = true;
        LoadCustomers();
    }

    public void LoadCustomers(int selectId = 0)
    {
        if (!_ready) return;
        _binding = true;

        try
        {
            CustomerType? type = cboCustomerType.SelectedIndex switch
            {
                1 => CustomerType.Individual,
                2 => CustomerType.Business,
                _ => null
            };

            bool? active = cboStatus.SelectedIndex switch
            {
                1 => true,
                2 => false,
                _ => null
            };

            var customers = Service.GetAll(txtSearch.Text, type, active);
            // DataTable/DataView hỗ trợ sắp xếp trực tiếp bằng tiêu đề cột.
            var table = new DataTable();
            table.Columns.Add("CustomerId", typeof(int));
            table.Columns.Add("CustomerCode", typeof(string));
            table.Columns.Add("CustomerName", typeof(string));
            table.Columns.Add("CustomerTypeText", typeof(string));
            table.Columns.Add("Phone", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("StatusText", typeof(string));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var c in customers)
            {
                table.Rows.Add(c.CustomerId, c.CustomerCode, c.CustomerName,
                    CustomerModule.TypeText(c.CustomerType), c.Phone, c.Email,
                    c.IsActive ? "Hoạt động" : "Ngừng hoạt động", c.IsActive);
            }

            dgvCustomers.DataSource = table;
            lblTotal.Text = $"Hiển thị: {customers.Count} khách hàng";

            if (selectId > 0)
                SelectCustomer(selectId);
        }
        catch (Exception ex)
        {
            dgvCustomers.DataSource = null;
            lblTotal.Text = "Không tải được dữ liệu.";
            MessageBox.Show(this, ex.Message, "Lỗi tải khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _binding = false;
            UpdateActions();
        }
    }

    private DataRowView? SelectedCustomerRow
        => dgvCustomers.SelectedRows.Count == 1
            ? dgvCustomers.SelectedRows[0].DataBoundItem as DataRowView
            : null;

    private int SelectedCustomerId
        => SelectedCustomerRow is { } row ? (int)row["CustomerId"] : 0;

    private void SelectCustomer(int id)
    {
        foreach (DataGridViewRow row in dgvCustomers.Rows)
        {
            if (row.DataBoundItem is DataRowView view && (int)view["CustomerId"] == id)
            {
                dgvCustomers.ClearSelection();
                dgvCustomers.CurrentCell = row.Cells["colCode"];
                row.Selected = true;
                break;
            }
        }
    }

    private void UpdateActions()
    {
        if (_binding) return;
        var row = SelectedCustomerRow;
        btnEdit.Enabled = btnDetail.Enabled = btnChangeStatus.Enabled = row != null;
        btnChangeStatus.Text = row != null && !(bool)row["IsActive"]
            ? "Khôi phục" : "Ngừng hoạt động";
    }

    private void btnSearch_Click(object? sender, EventArgs e) => LoadCustomers();

    private void FilterChanged(object? sender, EventArgs e) => LoadCustomers();

    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        LoadCustomers();
    }

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        ResetFilters();
        LoadCustomers();
    }

    private void ResetFilters()
    {
        _ready = false;
        txtSearch.Clear();
        cboCustomerType.SelectedIndex = 0;
        cboStatus.SelectedIndex = 0;
        _ready = true;
    }

    private void OpenEditor(int id, bool viewOnly)
    {
        try
        {
            using var dialog = new DlgCustomerEdit(Service, id, viewOnly);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                // Đảm bảo hồ sơ vừa lưu không bị ẩn do bộ lọc cũ.
                ResetFilters();
                LoadCustomers(dialog.SavedCustomerId);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể mở hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAdd_Click(object? sender, EventArgs e) => OpenEditor(0, false);
    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (SelectedCustomerId > 0) OpenEditor(SelectedCustomerId, false);
    }

    private void btnDetail_Click(object? sender, EventArgs e)
    {
        if (SelectedCustomerId > 0) OpenEditor(SelectedCustomerId, true);
    }

    private void dgvCustomers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvCustomers.Rows[e.RowIndex].DataBoundItem is DataRowView row)
            OpenEditor((int)row["CustomerId"], true);
    }

    private void dgvCustomers_SelectionChanged(object? sender, EventArgs e) => UpdateActions();

    private void dgvCustomers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvCustomers.Columns[e.ColumnIndex].Name != "colStatus") return;
        if (e.Value is string status)
            e.CellStyle.ForeColor = status == "Hoạt động" ? Color.SeaGreen : Color.Firebrick;
    }

    private void btnChangeStatus_Click(object? sender, EventArgs e)
    {
        int id = SelectedCustomerId;
        if (id == 0) return;
        try
        {
            var customer = Service.GetById(id)
                ?? throw new InvalidOperationException("Không tìm thấy khách hàng.");
            bool newStatus = !customer.IsActive;
            string action = newStatus ? "khôi phục" : "ngừng hoạt động";
            if (MessageBox.Show(this, $"Bạn muốn {action} hồ sơ {customer.CustomerCode}?\nLịch sử giao dịch vẫn được giữ nguyên.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            Service.SetActive(id, newStatus);
            ResetFilters();
            LoadCustomers(id);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể đổi trạng thái", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
