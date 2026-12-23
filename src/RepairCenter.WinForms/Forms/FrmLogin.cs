using System.Drawing.Drawing2D;

namespace RepairCenter.WinForms.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            if (tenDangNhap == "")
            {
                lblLoi.Text = "Vui lòng nhập tên đăng nhập.";
                txtTenDangNhap.Focus();
                return;
            }

            if (txtMatKhau.Text == "")
            {
                lblLoi.Text = "Vui lòng nhập mật khẩu.";
                txtMatKhau.Focus();
                return;
            }

            // Sẽ gọi dịch vụ xác thực khi có dữ liệu tài khoản.
            lblLoi.Text = "Chưa kết nối dữ liệu tài khoản.";
        }

        private void txtThongTin_TextChanged(object? sender, EventArgs e)
        {
            lblLoi.Text = "";
        }

        private void btnHienMatKhau_Click(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !txtMatKhau.UseSystemPasswordChar;
            btnHienMatKhau.AccessibleName = txtMatKhau.UseSystemPasswordChar ? "Hiện mật khẩu" : "Ẩn mật khẩu";
            btnHienMatKhau.Invalidate();
            txtMatKhau.Focus();
            txtMatKhau.SelectionStart = txtMatKhau.TextLength;
        }

        private void btnHienMatKhau_Paint(object? sender, PaintEventArgs e)
        {
            if (txtMatKhau.UseSystemPasswordChar) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int le = LogicalToDeviceUnits(10);
            using Pen but = new Pen(lblHuongDan.ForeColor, 1.6F * DeviceDpi / 96);
            e.Graphics.DrawLine(but, le, le, btnHienMatKhau.Width - le, btnHienMatKhau.Height - le);
        }

        private void pnlNhapLieu_Click(object? sender, EventArgs e)
        {
            if (sender == pnlMatKhau) txtMatKhau.Focus();
            else txtTenDangNhap.Focus();
        }

        private void pnlNhapLieu_DoiTieuDiem(object? sender, EventArgs e)
        {
            if (sender is Panel pnl) pnl.Invalidate();
        }

        private void pnlNhapLieu_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl) return;

            Color mauVien = pnl.ContainsFocus ? btnDangNhap.BackColor : Color.FromArgb(163, 182, 190);
            using Pen but = new Pen(mauVien, DeviceDpi / 96F);
            int duongKinh = LogicalToDeviceUnits(10);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawRoundedRectangle(but, new Rectangle(1, 1, pnl.Width - 2, pnl.Height - 2),
                new Size(duongKinh, duongKinh));
        }

        private void BoGoc(Control control, int banKinh)
        {
            int duongKinh = LogicalToDeviceUnits(2 * banKinh);
            using GraphicsPath duongVien = new GraphicsPath();
            duongVien.AddRoundedRectangle(control.ClientRectangle, new Size(duongKinh, duongKinh));
            control.Region = new Region(duongVien);
        }

        private void FrmLogin_Load(object? sender, EventArgs e)
        {
            // Designer dùng viền có sẵn để dễ chọn ô nhập. Khi chạy, vẽ viền bo góc.
            pnlTenDangNhap.BorderStyle = BorderStyle.None;
            pnlMatKhau.BorderStyle = BorderStyle.None;
            BoGoc(pnlKhung, 16);
            BoGoc(btnDangNhap, 6);
        }
    }
}
