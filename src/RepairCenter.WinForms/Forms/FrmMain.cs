using System.Drawing.Drawing2D;
using System.Resources;

namespace RepairCenter.WinForms.Forms
{
    public partial class FrmMain : Form
    {
        private readonly ResourceManager hinhMenu = new ResourceManager(
            "RepairCenter.WinForms.Resources.MenuDaChon", typeof(FrmMain).Assembly);
        private readonly Dictionary<Button, UserControl> cacTrang = new Dictionary<Button, UserControl>();
        private Button? nutDangChon;
        private Image? hinhBanDau;
        public bool DaDangXuat { get; private set; }

        public FrmMain()
        {
            InitializeComponent();
        }

        public FrmMain(string hoTen, string vaiTro, params ChucNang[] quyen) : this()
        {
            HienThiNhanVien(hoTen, vaiTro);
            PhanQuyen(quyen);
        }

        private void FrmMain_Load(object? sender, EventArgs e)
        {
            BoGoc(lblVietTat, lblVietTat.Width / 2);
            BoGoc(pnlGoiY, LogicalToDeviceUnits(6));
            pnlGoiY.SizeChanged += pnlGoiY_SizeChanged;

            foreach (Control control in pnlMenu.Controls)
            {
                if (control is Button nut) BoGoc(nut, LogicalToDeviceUnits(7));
            }

            foreach (Control control in tblChucNang.Controls)
            {
                if (control is Panel pnl) pnl.BorderStyle = BorderStyle.None;
            }
        }

        private void HienThiNhanVien(string hoTen, string vaiTro)
        {
            string[] ten = hoTen.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string tenGoi = string.Join(" ", ten.TakeLast(2));
            lblHoTen.Text = hoTen.Trim();
            lblVaiTro.Text = vaiTro;
            lblLoiChao.Text = "Chào " + tenGoi + "!";
            lblVietTat.Text = string.Concat(ten.TakeLast(2).Select(t => t[0])).ToUpper();
        }

        private void PhanQuyen(ChucNang[] quyen)
        {
            var danhSach = new[]
            {
                (ChucNang.KhachHang, btnKhachHang, pnlKhachHang),
                (ChucNang.ThietBi, btnThietBi, pnlThietBi),
                (ChucNang.PhieuDichVu, btnPhieuDichVu, pnlPhieuDichVu),
                (ChucNang.PhanCong, btnPhanCong, pnlPhanCong),
                (ChucNang.ViecCuaToi, btnViecCuaToi, pnlViecCuaToi)
            };

            int viTri = 0;
            int top = btnKhachHang.Top;
            int khoangCach = btnThietBi.Top - top;
            tblChucNang.SuspendLayout();
            foreach (var (chucNang, nut, the) in danhSach)
            {
                bool coQuyen = quyen.Contains(chucNang);
                nut.Visible = the.Visible = coQuyen;
                if (!coQuyen) continue;

                nut.Top = top + viTri * khoangCach;
                tblChucNang.SetCellPosition(the, new TableLayoutPanelCellPosition(viTri % 2, viTri / 2));
                viTri++;
            }
            tblChucNang.ResumeLayout();
            if (viTri == 0) lblChonCongViec.Text = "Tài khoản chưa được cấp quyền sử dụng chức năng nào.";
            pnlGoiY.Visible = quyen.Contains(ChucNang.PhieuDichVu);
        }

        private void ChonMenu(Button? nut)
        {
            if (nutDangChon != null)
            {
                nutDangChon.Image = hinhBanDau;
                nutDangChon.BackColor = pnlMenu.BackColor;
                nutDangChon.ForeColor = Color.White;
                nutDangChon.FlatAppearance.MouseOverBackColor = pnlMenu.BackColor;
                nutDangChon.FlatAppearance.MouseDownBackColor = pnlMenu.BackColor;
            }

            nutDangChon = nut;
            if (nut == null) return;

            hinhBanDau = nut.Image;
            nut.Image = (Image?)hinhMenu.GetObject(nut.Name);
            nut.BackColor = Color.White;
            nut.ForeColor = pnlMenu.BackColor;
            nut.FlatAppearance.MouseOverBackColor = Color.White;
            nut.FlatAppearance.MouseDownBackColor = Color.White;
        }

        private void HienThiTrang(Control trang)
        {
            foreach (Control control in pnlContent.Controls)
                control.Visible = false;

            if (trang.Parent != pnlContent)
            {
                trang.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(trang);
            }
            trang.Visible = true;
            trang.BringToFront();
        }

        private void MoTrang(Button nut, Func<UserControl>? taoTrang = null)
        {
            if (!nut.Visible || nutDangChon == nut) return;

            if (!cacTrang.TryGetValue(nut, out UserControl? trang))
            {
                if (taoTrang == null) return;
                trang = taoTrang();
                cacTrang.Add(nut, trang);
            }
            ChonMenu(nut);
            HienThiTrang(trang);
        }

        private void btnTrangChu_Click(object? sender, EventArgs e)
        {
            ChonMenu(null);
            HienThiTrang(pnlTrangChu);
        }

        private void btnKhachHang_Click(object? sender, EventArgs e)
        {
            MoTrang(btnKhachHang);
        }

        private void btnThietBi_Click(object? sender, EventArgs e)
        {
            MoTrang(btnThietBi);
        }

        private void btnPhieuDichVu_Click(object? sender, EventArgs e)
        {
            MoTrang(btnPhieuDichVu);
        }

        private void btnPhanCong_Click(object? sender, EventArgs e)
        {
            MoTrang(btnPhanCong);
        }

        private void btnViecCuaToi_Click(object? sender, EventArgs e)
        {
            MoTrang(btnViecCuaToi);
        }

        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            DaDangXuat = true;
            Close();
        }

        private void FrmMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing || DaDangXuat) return;

            DialogResult dr = MessageBox.Show(this, "Bạn có muốn thoát Repair Center?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            e.Cancel = dr != DialogResult.Yes;
        }

        private void pnlGoiY_SizeChanged(object? sender, EventArgs e)
        {
            BoGoc(pnlGoiY, LogicalToDeviceUnits(6));
        }

        private void BoGoc(Control control, int banKinh)
        {
            using GraphicsPath duongVien = new GraphicsPath();
            duongVien.AddRoundedRectangle(control.ClientRectangle, new Size(2 * banKinh, 2 * banKinh));
            control.Region = new Region(duongVien);
        }

        private void btnMenu_DoiMau(object? sender, EventArgs e)
        {
            if (sender is Button nut) nut.Invalidate();
        }

        private void btnMenu_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Button nut || nut == nutDangChon) return;
            if (!nut.ClientRectangle.Contains(nut.PointToClient(MousePosition))) return;

            VeVien(nut, e.Graphics, pnlDuongTren.BackColor, 7);
        }

        private void pnlChucNang_DoiMau(object? sender, EventArgs e)
        {
            if (sender is Panel pnl) pnl.Invalidate();
        }

        private void pnlChucNang_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl) return;
            bool dangTroChuot = pnl.ClientRectangle.Contains(pnl.PointToClient(MousePosition));
            Color mauVien = dangTroChuot ? pnlMenu.BackColor : Color.FromArgb(206, 218, 223);
            VeVien(pnl, e.Graphics, mauVien, 10);
        }

        private void VeVien(Control control, Graphics g, Color mau, int banKinh)
        {
            int duongKinh = LogicalToDeviceUnits(2 * banKinh);
            using Pen but = new Pen(mau, DeviceDpi / 96F);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawRoundedRectangle(but, new Rectangle(1, 1, control.Width - 3, control.Height - 3),
                new Size(duongKinh, duongKinh));
        }
    }

    public enum ChucNang
    {
        KhachHang, ThietBi, PhieuDichVu, PhanCong, ViecCuaToi
    }
}
