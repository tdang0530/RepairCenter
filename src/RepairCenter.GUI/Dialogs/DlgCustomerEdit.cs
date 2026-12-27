using System.Windows.Forms;
using RepairCenter.BUS.Customers;
using RepairCenter.BUS.Entities;
using RepairCenter.BUS.Enums;
using RepairCenter.GUI.Customers;

namespace RepairCenter.GUI.Dialogs;

public partial class DlgCustomerEdit : Form
{
    private CustomerService? _service;
    private readonly int _customerId;
    private readonly bool _viewOnly;

    public int SavedCustomerId { get; private set; }

    // Constructor mặc định cho Visual Studio Designer và chế độ thêm mới.
    public DlgCustomerEdit() : this(null, 0, false) {}

    public DlgCustomerEdit(int customerId, bool viewOnly = false)
        : this(null, customerId, viewOnly) {}

    public DlgCustomerEdit(CustomerService? service, int customerId = 0, bool viewOnly = false)
    {
        InitializeComponent();
        _service = service;
        _customerId = customerId;
        _viewOnly = viewOnly;
    }

    private CustomerService Service => _service ??= CustomerModule.CreateService();

    private void DlgCustomerEdit_Load(object? sender, EventArgs e)
    {
        if (CustomerModule.IsDesigner(this)) return;
        cboCustomerType.SelectedIndex = 0;

        try
        {
            if (_customerId == 0)
            {
                if (_viewOnly) throw new ArgumentException("Cần chọn khách hàng để xem.");
                Text = "Thêm khách hàng";
                lblTitle.Text = Text;
                txtCustomerCode.Text = "Tự động tạo khi lưu";
            }
            else
            {
                Text = _viewOnly ? "Chi tiết khách hàng" : "Chỉnh sửa khách hàng";
                lblTitle.Text = Text;
                var customer = Service.GetById(_customerId)
                    ?? throw new InvalidOperationException("Không tìm thấy khách hàng.");

                txtCustomerCode.Text = customer.CustomerCode;
                cboCustomerType.SelectedIndex = customer.CustomerType == CustomerType.Business ? 1 : 0;
                txtCustomerName.Text = customer.CustomerName;
                txtPhone.Text = customer.Phone;
                txtEmail.Text = customer.Email;
                txtAddress.Text = customer.Address;
                txtNote.Text = customer.Note;
                lblStatus.Text = customer.IsActive ? "Trạng thái: Hoạt động" : "Trạng thái: Ngừng hoạt động";
            }

            if (_viewOnly)
            {
                cboCustomerType.Enabled = false;
                txtCustomerName.ReadOnly = true;
                txtPhone.ReadOnly = true;
                txtEmail.ReadOnly = true;
                txtAddress.ReadOnly = true;
                txtNote.ReadOnly = true;
                btnSave.Visible = false;
                AcceptButton = null;
                btnCancel.Text = "Đóng";
            }
            else ActiveControl = txtCustomerName;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể mở hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    private Customer ReadCustomer() => new()
    {
        CustomerId = _customerId,
        CustomerType = cboCustomerType.SelectedIndex switch
        {
            0 => CustomerType.Individual,
            1 => CustomerType.Business,
            _ => (CustomerType)0
        },
        CustomerName = txtCustomerName.Text,
        Phone = txtPhone.Text,
        Email = txtEmail.Text,
        Address = txtAddress.Text,
        Note = txtNote.Text
    };

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (_viewOnly) return;
        btnSave.Enabled = false;

        try
        {
            var customer = ReadCustomer();
            try
            {
                SavedCustomerId = Service.Save(customer);
            }
            catch (DuplicatePhoneException)
            {
                var answer = MessageBox.Show(this,
                    "Số điện thoại đã tồn tại trong hệ thống.\nBạn có chắc muốn lưu hồ sơ này?",
                    "Cảnh báo trùng điện thoại", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (answer != DialogResult.Yes)
                {
                    txtPhone.Focus();
                    return;
                }
                SavedCustomerId = Service.Save(customer, allowDuplicatePhone: true);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, ex.Message, "Thông tin chưa hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể lưu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnSave.Enabled = true;
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
