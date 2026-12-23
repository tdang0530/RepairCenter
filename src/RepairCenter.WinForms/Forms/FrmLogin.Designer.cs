namespace RepairCenter.WinForms.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            pnlKhung = new Panel();
            pnlGioiThieu = new Panel();
            picLogo = new PictureBox();
            lblTenUngDung = new Label();
            picMayTinh = new PictureBox();
            lblGioiThieu = new Label();
            lblNhanVien = new Label();
            pnlDangNhap = new Panel();
            lblTieuDe = new Label();
            lblHuongDan = new Label();
            lblTenDangNhap = new Label();
            pnlTenDangNhap = new Panel();
            txtTenDangNhap = new TextBox();
            picTaiKhoan = new PictureBox();
            lblMatKhau = new Label();
            pnlMatKhau = new Panel();
            txtMatKhau = new TextBox();
            btnHienMatKhau = new Button();
            lblLoi = new Label();
            btnDangNhap = new Button();
            pnlKhung.SuspendLayout();
            pnlGioiThieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMayTinh).BeginInit();
            pnlDangNhap.SuspendLayout();
            pnlTenDangNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTaiKhoan).BeginInit();
            pnlMatKhau.SuspendLayout();
            SuspendLayout();

            // pnlKhung
            pnlKhung.Anchor = AnchorStyles.None;
            pnlKhung.BackColor = Color.White;
            pnlKhung.Controls.Add(pnlDangNhap);
            pnlKhung.Controls.Add(pnlGioiThieu);
            pnlKhung.Location = new Point(142, 84);
            pnlKhung.Name = "pnlKhung";
            pnlKhung.Size = new Size(1036, 572);
            pnlKhung.TabIndex = 0;

            // pnlGioiThieu
            pnlGioiThieu.BackColor = Color.FromArgb(15, 118, 110);
            pnlGioiThieu.Controls.Add(lblNhanVien);
            pnlGioiThieu.Controls.Add(lblGioiThieu);
            pnlGioiThieu.Controls.Add(picMayTinh);
            pnlGioiThieu.Controls.Add(lblTenUngDung);
            pnlGioiThieu.Controls.Add(picLogo);
            pnlGioiThieu.Dock = DockStyle.Left;
            pnlGioiThieu.Location = new Point(0, 0);
            pnlGioiThieu.Name = "pnlGioiThieu";
            pnlGioiThieu.Size = new Size(445, 572);
            pnlGioiThieu.TabIndex = 1;

            // picLogo
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(40, 44);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(40, 40);
            picLogo.TabIndex = 0;
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;

            // lblTenUngDung
            lblTenUngDung.Font = new Font("Segoe UI", 20.5F, FontStyle.Bold);
            lblTenUngDung.ForeColor = Color.White;
            lblTenUngDung.Location = new Point(86, 41);
            lblTenUngDung.Name = "lblTenUngDung";
            lblTenUngDung.Size = new Size(336, 42);
            lblTenUngDung.TabIndex = 1;
            lblTenUngDung.Text = "Repair Center";
            lblTenUngDung.TextAlign = ContentAlignment.MiddleLeft;

            // picMayTinh
            picMayTinh.Image = (Image)resources.GetObject("picMayTinh.Image");
            picMayTinh.Location = new Point(56, 117);
            picMayTinh.Name = "picMayTinh";
            picMayTinh.Size = new Size(336, 296);
            picMayTinh.TabIndex = 2;
            picMayTinh.SizeMode = PictureBoxSizeMode.Zoom;
            picMayTinh.TabStop = false;

            // lblGioiThieu
            lblGioiThieu.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblGioiThieu.ForeColor = Color.White;
            lblGioiThieu.Location = new Point(0, 442);
            lblGioiThieu.Name = "lblGioiThieu";
            lblGioiThieu.Size = new Size(445, 38);
            lblGioiThieu.TabIndex = 3;
            lblGioiThieu.Text = "Quản lý trung tâm sửa chữa";
            lblGioiThieu.TextAlign = ContentAlignment.MiddleCenter;

            // lblNhanVien
            lblNhanVien.Font = new Font("Segoe UI", 14F);
            lblNhanVien.ForeColor = Color.White;
            lblNhanVien.Location = new Point(0, 481);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(445, 32);
            lblNhanVien.TabIndex = 4;
            lblNhanVien.Text = "Dành cho nhân viên";
            lblNhanVien.TextAlign = ContentAlignment.MiddleCenter;

            // pnlDangNhap
            pnlDangNhap.BackColor = Color.White;
            pnlDangNhap.Controls.Add(btnDangNhap);
            pnlDangNhap.Controls.Add(lblLoi);
            pnlDangNhap.Controls.Add(pnlMatKhau);
            pnlDangNhap.Controls.Add(lblMatKhau);
            pnlDangNhap.Controls.Add(pnlTenDangNhap);
            pnlDangNhap.Controls.Add(lblTenDangNhap);
            pnlDangNhap.Controls.Add(lblHuongDan);
            pnlDangNhap.Controls.Add(lblTieuDe);
            pnlDangNhap.Dock = DockStyle.Fill;
            pnlDangNhap.Location = new Point(445, 0);
            pnlDangNhap.Name = "pnlDangNhap";
            pnlDangNhap.Size = new Size(591, 572);
            pnlDangNhap.TabIndex = 0;

            // lblTieuDe
            lblTieuDe.Font = new Font("Segoe UI", 25.5F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(23, 45, 54);
            lblTieuDe.Location = new Point(61, 77);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(464, 50);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Đăng nhập";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // lblHuongDan
            lblHuongDan.Font = new Font("Segoe UI", 14F);
            lblHuongDan.ForeColor = Color.FromArgb(83, 102, 112);
            lblHuongDan.Location = new Point(64, 131);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(462, 30);
            lblHuongDan.TabIndex = 1;
            lblHuongDan.Text = "Dùng tài khoản do trung tâm cấp.";
            lblHuongDan.TextAlign = ContentAlignment.MiddleLeft;

            // lblTenDangNhap
            lblTenDangNhap.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTenDangNhap.ForeColor = Color.FromArgb(23, 45, 54);
            lblTenDangNhap.Location = new Point(64, 196);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(460, 28);
            lblTenDangNhap.TabIndex = 2;
            lblTenDangNhap.Text = "Tên đăng nhập";
            lblTenDangNhap.TextAlign = ContentAlignment.MiddleLeft;

            // pnlTenDangNhap
            pnlTenDangNhap.BackColor = Color.White;
            pnlTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
            pnlTenDangNhap.Controls.Add(picTaiKhoan);
            pnlTenDangNhap.Controls.Add(txtTenDangNhap);
            pnlTenDangNhap.Cursor = Cursors.IBeam;
            pnlTenDangNhap.Location = new Point(67, 231);
            pnlTenDangNhap.Name = "pnlTenDangNhap";
            pnlTenDangNhap.Size = new Size(454, 51);
            pnlTenDangNhap.TabIndex = 3;
            pnlTenDangNhap.Click += pnlNhapLieu_Click;
            pnlTenDangNhap.Enter += pnlNhapLieu_DoiTieuDiem;
            pnlTenDangNhap.Leave += pnlNhapLieu_DoiTieuDiem;
            pnlTenDangNhap.Paint += pnlNhapLieu_Paint;

            // txtTenDangNhap
            txtTenDangNhap.AccessibleName = "Tên đăng nhập";
            txtTenDangNhap.BorderStyle = BorderStyle.None;
            txtTenDangNhap.Font = new Font("Segoe UI", 12F);
            txtTenDangNhap.ForeColor = Color.FromArgb(23, 45, 54);
            txtTenDangNhap.Location = new Point(15, 14);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(392, 22);
            txtTenDangNhap.TabIndex = 0;
            txtTenDangNhap.TextChanged += txtThongTin_TextChanged;

            // picTaiKhoan
            picTaiKhoan.Image = (Image)resources.GetObject("picTaiKhoan.Image");
            picTaiKhoan.Location = new Point(421, 15);
            picTaiKhoan.Name = "picTaiKhoan";
            picTaiKhoan.Size = new Size(22, 22);
            picTaiKhoan.TabIndex = 1;
            picTaiKhoan.SizeMode = PictureBoxSizeMode.Zoom;
            picTaiKhoan.TabStop = false;
            picTaiKhoan.Click += pnlNhapLieu_Click;

            // lblMatKhau
            lblMatKhau.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblMatKhau.ForeColor = Color.FromArgb(23, 45, 54);
            lblMatKhau.Location = new Point(64, 306);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(460, 28);
            lblMatKhau.TabIndex = 4;
            lblMatKhau.Text = "Mật khẩu";
            lblMatKhau.TextAlign = ContentAlignment.MiddleLeft;

            // pnlMatKhau
            pnlMatKhau.BackColor = Color.White;
            pnlMatKhau.BorderStyle = BorderStyle.FixedSingle;
            pnlMatKhau.Controls.Add(btnHienMatKhau);
            pnlMatKhau.Controls.Add(txtMatKhau);
            pnlMatKhau.Cursor = Cursors.IBeam;
            pnlMatKhau.Location = new Point(67, 341);
            pnlMatKhau.Name = "pnlMatKhau";
            pnlMatKhau.Size = new Size(454, 51);
            pnlMatKhau.TabIndex = 5;
            pnlMatKhau.Click += pnlNhapLieu_Click;
            pnlMatKhau.Enter += pnlNhapLieu_DoiTieuDiem;
            pnlMatKhau.Leave += pnlNhapLieu_DoiTieuDiem;
            pnlMatKhau.Paint += pnlNhapLieu_Paint;

            // txtMatKhau
            txtMatKhau.AccessibleName = "Mật khẩu";
            txtMatKhau.BorderStyle = BorderStyle.None;
            txtMatKhau.Font = new Font("Segoe UI", 12F);
            txtMatKhau.ForeColor = Color.FromArgb(23, 45, 54);
            txtMatKhau.Location = new Point(15, 14);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(392, 22);
            txtMatKhau.TabIndex = 0;
            txtMatKhau.UseSystemPasswordChar = true;
            txtMatKhau.TextChanged += txtThongTin_TextChanged;

            // btnHienMatKhau
            btnHienMatKhau.AccessibleName = "Hiện mật khẩu";
            btnHienMatKhau.BackColor = Color.White;
            btnHienMatKhau.BackgroundImage = (Image)resources.GetObject("btnHienMatKhau.BackgroundImage");
            btnHienMatKhau.BackgroundImageLayout = ImageLayout.Zoom;
            btnHienMatKhau.Cursor = Cursors.Hand;
            btnHienMatKhau.FlatAppearance.BorderSize = 0;
            btnHienMatKhau.FlatAppearance.MouseDownBackColor = Color.White;
            btnHienMatKhau.FlatAppearance.MouseOverBackColor = Color.White;
            btnHienMatKhau.FlatStyle = FlatStyle.Flat;
            btnHienMatKhau.Location = new Point(414, 8);
            btnHienMatKhau.Name = "btnHienMatKhau";
            btnHienMatKhau.Size = new Size(36, 36);
            btnHienMatKhau.TabIndex = 1;
            btnHienMatKhau.UseVisualStyleBackColor = false;
            btnHienMatKhau.Click += btnHienMatKhau_Click;
            btnHienMatKhau.Paint += btnHienMatKhau_Paint;

            // lblLoi
            lblLoi.Font = new Font("Segoe UI", 11F);
            lblLoi.ForeColor = Color.Firebrick;
            lblLoi.Location = new Point(64, 396);
            lblLoi.Name = "lblLoi";
            lblLoi.Size = new Size(460, 34);
            lblLoi.TabIndex = 6;
            lblLoi.Text = "";
            lblLoi.TextAlign = ContentAlignment.MiddleLeft;

            // btnDangNhap
            btnDangNhap.BackColor = Color.FromArgb(15, 118, 110);
            btnDangNhap.Cursor = Cursors.Hand;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatAppearance.MouseDownBackColor = Color.FromArgb(13, 80, 76);
            btnDangNhap.FlatAppearance.MouseOverBackColor = Color.FromArgb(12, 100, 94);
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(68, 435);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(452, 52);
            btnDangNhap.TabIndex = 7;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;

            // FrmLogin
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(217, 234, 247);
            ClientSize = new Size(1320, 740);
            Controls.Add(pnlKhung);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1080, 634);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Repair Center";
            Load += FrmLogin_Load;
            pnlKhung.ResumeLayout(false);
            pnlGioiThieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMayTinh).EndInit();
            pnlDangNhap.ResumeLayout(false);
            pnlTenDangNhap.ResumeLayout(false);
            pnlTenDangNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTaiKhoan).EndInit();
            pnlMatKhau.ResumeLayout(false);
            pnlMatKhau.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlKhung;
        private Panel pnlGioiThieu;
        private PictureBox picLogo;
        private Label lblTenUngDung;
        private PictureBox picMayTinh;
        private Label lblGioiThieu;
        private Label lblNhanVien;
        private Panel pnlDangNhap;
        private Label lblTieuDe;
        private Label lblHuongDan;
        private Label lblTenDangNhap;
        private Panel pnlTenDangNhap;
        private TextBox txtTenDangNhap;
        private PictureBox picTaiKhoan;
        private Label lblMatKhau;
        private Panel pnlMatKhau;
        private TextBox txtMatKhau;
        private Button btnHienMatKhau;
        private Label lblLoi;
        private Button btnDangNhap;
    }
}
