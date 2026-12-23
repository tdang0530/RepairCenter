namespace RepairCenter.WinForms.Forms
{
    partial class FrmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            pnlMenu = new Panel();
            btnDangXuat = new Button();
            pnlDuongDuoi = new Panel();
            lblVaiTro = new Label();
            lblHoTen = new Label();
            lblVietTat = new Label();
            btnViecCuaToi = new Button();
            btnPhanCong = new Button();
            btnPhieuDichVu = new Button();
            btnThietBi = new Button();
            btnKhachHang = new Button();
            pnlDuongTren = new Panel();
            btnTrangChu = new Button();
            pnlContent = new Panel();
            pnlTrangChu = new Panel();
            pnlGoiY = new Panel();
            lblGoiY = new Label();
            picGoiY = new PictureBox();
            tblChucNang = new TableLayoutPanel();
            pnlKhachHang = new Panel();
            picMoKhachHang = new PictureBox();
            lblMoTaKhachHang = new Label();
            lblKhachHang = new Label();
            picKhachHang = new PictureBox();
            pnlThietBi = new Panel();
            picMoThietBi = new PictureBox();
            lblMoTaThietBi = new Label();
            lblThietBi = new Label();
            picThietBi = new PictureBox();
            pnlPhieuDichVu = new Panel();
            picMoPhieuDichVu = new PictureBox();
            lblMoTaPhieuDichVu = new Label();
            lblPhieuDichVu = new Label();
            picPhieuDichVu = new PictureBox();
            pnlPhanCong = new Panel();
            picMoPhanCong = new PictureBox();
            lblMoTaPhanCong = new Label();
            lblPhanCong = new Label();
            picPhanCong = new PictureBox();
            pnlViecCuaToi = new Panel();
            picMoViecCuaToi = new PictureBox();
            lblMoTaViecCuaToi = new Label();
            lblViecCuaToi = new Label();
            picViecCuaToi = new PictureBox();
            lblChonCongViec = new Label();
            lblLoiChao = new Label();
            pnlMenu.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlTrangChu.SuspendLayout();
            pnlGoiY.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picGoiY).BeginInit();
            tblChucNang.SuspendLayout();
            pnlKhachHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMoKhachHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picKhachHang).BeginInit();
            pnlThietBi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMoThietBi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picThietBi).BeginInit();
            pnlPhieuDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMoPhieuDichVu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPhieuDichVu).BeginInit();
            pnlPhanCong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMoPhanCong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPhanCong).BeginInit();
            pnlViecCuaToi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMoViecCuaToi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picViecCuaToi).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(15, 118, 110);
            pnlMenu.Controls.Add(btnDangXuat);
            pnlMenu.Controls.Add(pnlDuongDuoi);
            pnlMenu.Controls.Add(lblVaiTro);
            pnlMenu.Controls.Add(lblHoTen);
            pnlMenu.Controls.Add(lblVietTat);
            pnlMenu.Controls.Add(btnViecCuaToi);
            pnlMenu.Controls.Add(btnPhanCong);
            pnlMenu.Controls.Add(btnPhieuDichVu);
            pnlMenu.Controls.Add(btnThietBi);
            pnlMenu.Controls.Add(btnKhachHang);
            pnlMenu.Controls.Add(pnlDuongTren);
            pnlMenu.Controls.Add(btnTrangChu);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(250, 740);
            pnlMenu.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDangXuat.BackColor = Color.FromArgb(15, 118, 110);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 118, 110);
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 13.5F);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Image = (Image)resources.GetObject("btnDangXuat.Image");
            btnDangXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.Location = new Point(13, 666);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Padding = new Padding(12, 0, 0, 0);
            btnDangXuat.Size = new Size(224, 50);
            btnDangXuat.TabIndex = 11;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            btnDangXuat.Paint += btnMenu_Paint;
            btnDangXuat.MouseEnter += btnMenu_DoiMau;
            btnDangXuat.MouseLeave += btnMenu_DoiMau;
            // 
            // pnlDuongDuoi
            // 
            pnlDuongDuoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlDuongDuoi.BackColor = Color.FromArgb(69, 149, 140);
            pnlDuongDuoi.Location = new Point(20, 646);
            pnlDuongDuoi.Name = "pnlDuongDuoi";
            pnlDuongDuoi.Size = new Size(210, 1);
            pnlDuongDuoi.TabIndex = 10;
            // 
            // lblVaiTro
            // 
            lblVaiTro.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVaiTro.AutoEllipsis = true;
            lblVaiTro.Font = new Font("Segoe UI", 10.5F);
            lblVaiTro.ForeColor = Color.White;
            lblVaiTro.Location = new Point(72, 601);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Size = new Size(174, 22);
            lblVaiTro.TabIndex = 9;
            lblVaiTro.Text = "Tiếp nhận";
            lblVaiTro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHoTen
            // 
            lblHoTen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblHoTen.AutoEllipsis = true;
            lblHoTen.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHoTen.ForeColor = Color.White;
            lblHoTen.Location = new Point(72, 575);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(174, 26);
            lblHoTen.TabIndex = 8;
            lblHoTen.Text = "Trần Minh Anh";
            lblHoTen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVietTat
            // 
            lblVietTat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVietTat.BackColor = Color.White;
            lblVietTat.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblVietTat.ForeColor = Color.FromArgb(15, 118, 110);
            lblVietTat.Location = new Point(21, 580);
            lblVietTat.Name = "lblVietTat";
            lblVietTat.Size = new Size(42, 42);
            lblVietTat.TabIndex = 7;
            lblVietTat.Text = "MA";
            lblVietTat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnViecCuaToi
            // 
            btnViecCuaToi.BackColor = Color.FromArgb(15, 118, 110);
            btnViecCuaToi.Cursor = Cursors.Hand;
            btnViecCuaToi.FlatAppearance.BorderSize = 0;
            btnViecCuaToi.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 118, 110);
            btnViecCuaToi.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnViecCuaToi.FlatStyle = FlatStyle.Flat;
            btnViecCuaToi.Font = new Font("Segoe UI", 13.5F);
            btnViecCuaToi.ForeColor = Color.White;
            btnViecCuaToi.Image = (Image)resources.GetObject("btnViecCuaToi.Image");
            btnViecCuaToi.ImageAlign = ContentAlignment.MiddleLeft;
            btnViecCuaToi.Location = new Point(13, 356);
            btnViecCuaToi.Name = "btnViecCuaToi";
            btnViecCuaToi.Padding = new Padding(12, 0, 0, 0);
            btnViecCuaToi.Size = new Size(224, 50);
            btnViecCuaToi.TabIndex = 6;
            btnViecCuaToi.Text = "Việc của tôi";
            btnViecCuaToi.TextAlign = ContentAlignment.MiddleLeft;
            btnViecCuaToi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnViecCuaToi.UseVisualStyleBackColor = false;
            btnViecCuaToi.Click += btnViecCuaToi_Click;
            btnViecCuaToi.Paint += btnMenu_Paint;
            btnViecCuaToi.MouseEnter += btnMenu_DoiMau;
            btnViecCuaToi.MouseLeave += btnMenu_DoiMau;
            // 
            // btnPhanCong
            // 
            btnPhanCong.BackColor = Color.FromArgb(15, 118, 110);
            btnPhanCong.Cursor = Cursors.Hand;
            btnPhanCong.FlatAppearance.BorderSize = 0;
            btnPhanCong.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 118, 110);
            btnPhanCong.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnPhanCong.FlatStyle = FlatStyle.Flat;
            btnPhanCong.Font = new Font("Segoe UI", 13.5F);
            btnPhanCong.ForeColor = Color.White;
            btnPhanCong.Image = (Image)resources.GetObject("btnPhanCong.Image");
            btnPhanCong.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhanCong.Location = new Point(13, 294);
            btnPhanCong.Name = "btnPhanCong";
            btnPhanCong.Padding = new Padding(12, 0, 0, 0);
            btnPhanCong.Size = new Size(224, 50);
            btnPhanCong.TabIndex = 5;
            btnPhanCong.Text = "Phân công";
            btnPhanCong.TextAlign = ContentAlignment.MiddleLeft;
            btnPhanCong.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhanCong.UseVisualStyleBackColor = false;
            btnPhanCong.Click += btnPhanCong_Click;
            btnPhanCong.Paint += btnMenu_Paint;
            btnPhanCong.MouseEnter += btnMenu_DoiMau;
            btnPhanCong.MouseLeave += btnMenu_DoiMau;
            // 
            // btnPhieuDichVu
            // 
            btnPhieuDichVu.BackColor = Color.FromArgb(15, 118, 110);
            btnPhieuDichVu.Cursor = Cursors.Hand;
            btnPhieuDichVu.FlatAppearance.BorderSize = 0;
            btnPhieuDichVu.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 118, 110);
            btnPhieuDichVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnPhieuDichVu.FlatStyle = FlatStyle.Flat;
            btnPhieuDichVu.Font = new Font("Segoe UI", 13.5F);
            btnPhieuDichVu.ForeColor = Color.White;
            btnPhieuDichVu.Image = (Image)resources.GetObject("btnPhieuDichVu.Image");
            btnPhieuDichVu.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhieuDichVu.Location = new Point(13, 232);
            btnPhieuDichVu.Name = "btnPhieuDichVu";
            btnPhieuDichVu.Padding = new Padding(12, 0, 0, 0);
            btnPhieuDichVu.Size = new Size(224, 50);
            btnPhieuDichVu.TabIndex = 4;
            btnPhieuDichVu.Text = "Phiếu dịch vụ";
            btnPhieuDichVu.TextAlign = ContentAlignment.MiddleLeft;
            btnPhieuDichVu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhieuDichVu.UseVisualStyleBackColor = false;
            btnPhieuDichVu.Click += btnPhieuDichVu_Click;
            btnPhieuDichVu.Paint += btnMenu_Paint;
            btnPhieuDichVu.MouseEnter += btnMenu_DoiMau;
            btnPhieuDichVu.MouseLeave += btnMenu_DoiMau;
            // 
            // btnThietBi
            // 
            btnThietBi.BackColor = Color.FromArgb(15, 118, 110);
            btnThietBi.Cursor = Cursors.Hand;
            btnThietBi.FlatAppearance.BorderSize = 0;
            btnThietBi.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 118, 110);
            btnThietBi.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnThietBi.FlatStyle = FlatStyle.Flat;
            btnThietBi.Font = new Font("Segoe UI", 13.5F);
            btnThietBi.ForeColor = Color.White;
            btnThietBi.Image = (Image)resources.GetObject("btnThietBi.Image");
            btnThietBi.ImageAlign = ContentAlignment.MiddleLeft;
            btnThietBi.Location = new Point(13, 170);
            btnThietBi.Name = "btnThietBi";
            btnThietBi.Padding = new Padding(12, 0, 0, 0);
            btnThietBi.Size = new Size(224, 50);
            btnThietBi.TabIndex = 3;
            btnThietBi.Text = "Thiết bị";
            btnThietBi.TextAlign = ContentAlignment.MiddleLeft;
            btnThietBi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThietBi.UseVisualStyleBackColor = false;
            btnThietBi.Click += btnThietBi_Click;
            btnThietBi.Paint += btnMenu_Paint;
            btnThietBi.MouseEnter += btnMenu_DoiMau;
            btnThietBi.MouseLeave += btnMenu_DoiMau;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.FromArgb(15, 118, 110);
            btnKhachHang.Cursor = Cursors.Hand;
            btnKhachHang.FlatAppearance.BorderSize = 0;
            btnKhachHang.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 118, 110);
            btnKhachHang.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Font = new Font("Segoe UI", 13.5F);
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Image = (Image)resources.GetObject("btnKhachHang.Image");
            btnKhachHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.Location = new Point(13, 108);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Padding = new Padding(12, 0, 0, 0);
            btnKhachHang.Size = new Size(224, 50);
            btnKhachHang.TabIndex = 2;
            btnKhachHang.Text = "Khách hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += btnKhachHang_Click;
            btnKhachHang.Paint += btnMenu_Paint;
            btnKhachHang.MouseEnter += btnMenu_DoiMau;
            btnKhachHang.MouseLeave += btnMenu_DoiMau;
            // 
            // pnlDuongTren
            // 
            pnlDuongTren.BackColor = Color.FromArgb(69, 149, 140);
            pnlDuongTren.Location = new Point(20, 85);
            pnlDuongTren.Name = "pnlDuongTren";
            pnlDuongTren.Size = new Size(210, 1);
            pnlDuongTren.TabIndex = 1;
            // 
            // btnTrangChu
            // 
            btnTrangChu.AccessibleName = "Repair Center, trang chủ";
            btnTrangChu.BackColor = Color.FromArgb(15, 118, 110);
            btnTrangChu.Cursor = Cursors.Hand;
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 118, 110);
            btnTrangChu.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 118, 110);
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            btnTrangChu.ForeColor = Color.White;
            btnTrangChu.Image = (Image)resources.GetObject("btnTrangChu.Image");
            btnTrangChu.ImageAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.Location = new Point(13, 19);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Padding = new Padding(9, 0, 0, 0);
            btnTrangChu.Size = new Size(224, 50);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.Text = "Repair Center";
            btnTrangChu.TextAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTrangChu.UseVisualStyleBackColor = false;
            btnTrangChu.Click += btnTrangChu_Click;
            btnTrangChu.Paint += btnMenu_Paint;
            btnTrangChu.MouseEnter += btnMenu_DoiMau;
            btnTrangChu.MouseLeave += btnMenu_DoiMau;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(pnlTrangChu);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(250, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1070, 740);
            pnlContent.TabIndex = 1;
            // 
            // pnlTrangChu
            // 
            pnlTrangChu.BackColor = Color.White;
            pnlTrangChu.Controls.Add(pnlGoiY);
            pnlTrangChu.Controls.Add(tblChucNang);
            pnlTrangChu.Controls.Add(lblChonCongViec);
            pnlTrangChu.Controls.Add(lblLoiChao);
            pnlTrangChu.Dock = DockStyle.Fill;
            pnlTrangChu.Location = new Point(0, 0);
            pnlTrangChu.Name = "pnlTrangChu";
            pnlTrangChu.Size = new Size(1070, 740);
            pnlTrangChu.TabIndex = 0;
            // 
            // pnlGoiY
            // 
            pnlGoiY.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGoiY.BackColor = Color.FromArgb(254, 243, 199);
            pnlGoiY.Controls.Add(lblGoiY);
            pnlGoiY.Controls.Add(picGoiY);
            pnlGoiY.Location = new Point(36, 642);
            pnlGoiY.Name = "pnlGoiY";
            pnlGoiY.Size = new Size(998, 51);
            pnlGoiY.TabIndex = 3;
            // 
            // lblGoiY
            // 
            lblGoiY.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblGoiY.Font = new Font("Segoe UI", 11.5F);
            lblGoiY.ForeColor = Color.FromArgb(121, 81, 29);
            lblGoiY.Location = new Point(40, 0);
            lblGoiY.Name = "lblGoiY";
            lblGoiY.Size = new Size(947, 51);
            lblGoiY.TabIndex = 1;
            lblGoiY.Text = "Chọn Phiếu dịch vụ để tiếp nhận thiết bị hoặc tìm lại một phiếu đã tạo.";
            lblGoiY.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picGoiY
            // 
            picGoiY.Image = (Image)resources.GetObject("picGoiY.Image");
            picGoiY.Location = new Point(12, 14);
            picGoiY.Name = "picGoiY";
            picGoiY.Size = new Size(22, 22);
            picGoiY.SizeMode = PictureBoxSizeMode.Zoom;
            picGoiY.TabIndex = 0;
            picGoiY.TabStop = false;
            // 
            // tblChucNang
            // 
            tblChucNang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblChucNang.ColumnCount = 2;
            tblChucNang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblChucNang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblChucNang.Controls.Add(pnlKhachHang, 0, 0);
            tblChucNang.Controls.Add(pnlThietBi, 1, 0);
            tblChucNang.Controls.Add(pnlPhieuDichVu, 0, 1);
            tblChucNang.Controls.Add(pnlPhanCong, 1, 1);
            tblChucNang.Controls.Add(pnlViecCuaToi, 0, 2);
            tblChucNang.Location = new Point(24, 170);
            tblChucNang.Name = "tblChucNang";
            tblChucNang.RowCount = 3;
            tblChucNang.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            tblChucNang.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            tblChucNang.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            tblChucNang.Size = new Size(1022, 411);
            tblChucNang.TabIndex = 2;
            // 
            // pnlKhachHang
            // 
            pnlKhachHang.AccessibleName = "Khách hàng";
            pnlKhachHang.AccessibleRole = AccessibleRole.PushButton;
            pnlKhachHang.BackColor = Color.White;
            pnlKhachHang.BorderStyle = BorderStyle.FixedSingle;
            pnlKhachHang.Controls.Add(picMoKhachHang);
            pnlKhachHang.Controls.Add(lblMoTaKhachHang);
            pnlKhachHang.Controls.Add(lblKhachHang);
            pnlKhachHang.Controls.Add(picKhachHang);
            pnlKhachHang.Cursor = Cursors.Hand;
            pnlKhachHang.Dock = DockStyle.Fill;
            pnlKhachHang.Location = new Point(12, 12);
            pnlKhachHang.Margin = new Padding(12);
            pnlKhachHang.Name = "pnlKhachHang";
            pnlKhachHang.Size = new Size(487, 113);
            pnlKhachHang.TabIndex = 0;
            pnlKhachHang.Click += btnKhachHang_Click;
            pnlKhachHang.Paint += pnlChucNang_Paint;
            pnlKhachHang.MouseEnter += pnlChucNang_DoiMau;
            pnlKhachHang.MouseLeave += pnlChucNang_DoiMau;
            // 
            // picMoKhachHang
            // 
            picMoKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picMoKhachHang.Image = (Image)resources.GetObject("picMoKhachHang.Image");
            picMoKhachHang.Location = new Point(445, 46);
            picMoKhachHang.Name = "picMoKhachHang";
            picMoKhachHang.Size = new Size(20, 20);
            picMoKhachHang.SizeMode = PictureBoxSizeMode.Zoom;
            picMoKhachHang.TabIndex = 3;
            picMoKhachHang.TabStop = false;
            picMoKhachHang.Click += btnKhachHang_Click;
            // 
            // lblMoTaKhachHang
            // 
            lblMoTaKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMoTaKhachHang.Font = new Font("Segoe UI", 12F);
            lblMoTaKhachHang.ForeColor = Color.FromArgb(83, 102, 112);
            lblMoTaKhachHang.Location = new Point(99, 54);
            lblMoTaKhachHang.Name = "lblMoTaKhachHang";
            lblMoTaKhachHang.Size = new Size(330, 43);
            lblMoTaKhachHang.TabIndex = 2;
            lblMoTaKhachHang.Text = "Tìm hồ sơ, thêm hoặc sửa thông tin";
            lblMoTaKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            lblMoTaKhachHang.Click += btnKhachHang_Click;
            // 
            // lblKhachHang
            // 
            lblKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblKhachHang.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblKhachHang.ForeColor = Color.FromArgb(23, 45, 54);
            lblKhachHang.Location = new Point(98, 22);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(327, 32);
            lblKhachHang.TabIndex = 1;
            lblKhachHang.Text = "Khách hàng";
            lblKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            lblKhachHang.Click += btnKhachHang_Click;
            // 
            // picKhachHang
            // 
            picKhachHang.Image = (Image)resources.GetObject("picKhachHang.Image");
            picKhachHang.Location = new Point(21, 25);
            picKhachHang.Name = "picKhachHang";
            picKhachHang.Size = new Size(63, 63);
            picKhachHang.SizeMode = PictureBoxSizeMode.Zoom;
            picKhachHang.TabIndex = 0;
            picKhachHang.TabStop = false;
            picKhachHang.Click += btnKhachHang_Click;
            // 
            // pnlThietBi
            // 
            pnlThietBi.AccessibleName = "Thiết bị";
            pnlThietBi.AccessibleRole = AccessibleRole.PushButton;
            pnlThietBi.BackColor = Color.White;
            pnlThietBi.BorderStyle = BorderStyle.FixedSingle;
            pnlThietBi.Controls.Add(picMoThietBi);
            pnlThietBi.Controls.Add(lblMoTaThietBi);
            pnlThietBi.Controls.Add(lblThietBi);
            pnlThietBi.Controls.Add(picThietBi);
            pnlThietBi.Cursor = Cursors.Hand;
            pnlThietBi.Dock = DockStyle.Fill;
            pnlThietBi.Location = new Point(523, 12);
            pnlThietBi.Margin = new Padding(12);
            pnlThietBi.Name = "pnlThietBi";
            pnlThietBi.Size = new Size(487, 113);
            pnlThietBi.TabIndex = 1;
            pnlThietBi.Click += btnThietBi_Click;
            pnlThietBi.Paint += pnlChucNang_Paint;
            pnlThietBi.MouseEnter += pnlChucNang_DoiMau;
            pnlThietBi.MouseLeave += pnlChucNang_DoiMau;
            // 
            // picMoThietBi
            // 
            picMoThietBi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picMoThietBi.Image = (Image)resources.GetObject("picMoThietBi.Image");
            picMoThietBi.Location = new Point(445, 46);
            picMoThietBi.Name = "picMoThietBi";
            picMoThietBi.Size = new Size(20, 20);
            picMoThietBi.SizeMode = PictureBoxSizeMode.Zoom;
            picMoThietBi.TabIndex = 3;
            picMoThietBi.TabStop = false;
            picMoThietBi.Click += btnThietBi_Click;
            // 
            // lblMoTaThietBi
            // 
            lblMoTaThietBi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMoTaThietBi.Font = new Font("Segoe UI", 12F);
            lblMoTaThietBi.ForeColor = Color.FromArgb(83, 102, 112);
            lblMoTaThietBi.Location = new Point(99, 54);
            lblMoTaThietBi.Name = "lblMoTaThietBi";
            lblMoTaThietBi.Size = new Size(330, 43);
            lblMoTaThietBi.TabIndex = 2;
            lblMoTaThietBi.Text = "Quản lý máy theo từng khách hàng";
            lblMoTaThietBi.TextAlign = ContentAlignment.MiddleLeft;
            lblMoTaThietBi.Click += btnThietBi_Click;
            // 
            // lblThietBi
            // 
            lblThietBi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblThietBi.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblThietBi.ForeColor = Color.FromArgb(23, 45, 54);
            lblThietBi.Location = new Point(98, 22);
            lblThietBi.Name = "lblThietBi";
            lblThietBi.Size = new Size(327, 32);
            lblThietBi.TabIndex = 1;
            lblThietBi.Text = "Thiết bị";
            lblThietBi.TextAlign = ContentAlignment.MiddleLeft;
            lblThietBi.Click += btnThietBi_Click;
            // 
            // picThietBi
            // 
            picThietBi.Image = (Image)resources.GetObject("picThietBi.Image");
            picThietBi.Location = new Point(21, 25);
            picThietBi.Name = "picThietBi";
            picThietBi.Size = new Size(63, 63);
            picThietBi.SizeMode = PictureBoxSizeMode.Zoom;
            picThietBi.TabIndex = 0;
            picThietBi.TabStop = false;
            picThietBi.Click += btnThietBi_Click;
            // 
            // pnlPhieuDichVu
            // 
            pnlPhieuDichVu.AccessibleName = "Phiếu dịch vụ";
            pnlPhieuDichVu.AccessibleRole = AccessibleRole.PushButton;
            pnlPhieuDichVu.BackColor = Color.White;
            pnlPhieuDichVu.BorderStyle = BorderStyle.FixedSingle;
            pnlPhieuDichVu.Controls.Add(picMoPhieuDichVu);
            pnlPhieuDichVu.Controls.Add(lblMoTaPhieuDichVu);
            pnlPhieuDichVu.Controls.Add(lblPhieuDichVu);
            pnlPhieuDichVu.Controls.Add(picPhieuDichVu);
            pnlPhieuDichVu.Cursor = Cursors.Hand;
            pnlPhieuDichVu.Dock = DockStyle.Fill;
            pnlPhieuDichVu.Location = new Point(12, 149);
            pnlPhieuDichVu.Margin = new Padding(12);
            pnlPhieuDichVu.Name = "pnlPhieuDichVu";
            pnlPhieuDichVu.Size = new Size(487, 113);
            pnlPhieuDichVu.TabIndex = 2;
            pnlPhieuDichVu.Click += btnPhieuDichVu_Click;
            pnlPhieuDichVu.Paint += pnlChucNang_Paint;
            pnlPhieuDichVu.MouseEnter += pnlChucNang_DoiMau;
            pnlPhieuDichVu.MouseLeave += pnlChucNang_DoiMau;
            // 
            // picMoPhieuDichVu
            // 
            picMoPhieuDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picMoPhieuDichVu.Image = (Image)resources.GetObject("picMoPhieuDichVu.Image");
            picMoPhieuDichVu.Location = new Point(445, 46);
            picMoPhieuDichVu.Name = "picMoPhieuDichVu";
            picMoPhieuDichVu.Size = new Size(20, 20);
            picMoPhieuDichVu.SizeMode = PictureBoxSizeMode.Zoom;
            picMoPhieuDichVu.TabIndex = 3;
            picMoPhieuDichVu.TabStop = false;
            picMoPhieuDichVu.Click += btnPhieuDichVu_Click;
            // 
            // lblMoTaPhieuDichVu
            // 
            lblMoTaPhieuDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMoTaPhieuDichVu.Font = new Font("Segoe UI", 12F);
            lblMoTaPhieuDichVu.ForeColor = Color.FromArgb(83, 102, 112);
            lblMoTaPhieuDichVu.Location = new Point(99, 54);
            lblMoTaPhieuDichVu.Name = "lblMoTaPhieuDichVu";
            lblMoTaPhieuDichVu.Size = new Size(330, 43);
            lblMoTaPhieuDichVu.TabIndex = 2;
            lblMoTaPhieuDichVu.Text = "Tiếp nhận và theo dõi sửa chữa";
            lblMoTaPhieuDichVu.TextAlign = ContentAlignment.MiddleLeft;
            lblMoTaPhieuDichVu.Click += btnPhieuDichVu_Click;
            // 
            // lblPhieuDichVu
            // 
            lblPhieuDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPhieuDichVu.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPhieuDichVu.ForeColor = Color.FromArgb(23, 45, 54);
            lblPhieuDichVu.Location = new Point(98, 22);
            lblPhieuDichVu.Name = "lblPhieuDichVu";
            lblPhieuDichVu.Size = new Size(327, 32);
            lblPhieuDichVu.TabIndex = 1;
            lblPhieuDichVu.Text = "Phiếu dịch vụ";
            lblPhieuDichVu.TextAlign = ContentAlignment.MiddleLeft;
            lblPhieuDichVu.Click += btnPhieuDichVu_Click;
            // 
            // picPhieuDichVu
            // 
            picPhieuDichVu.Image = (Image)resources.GetObject("picPhieuDichVu.Image");
            picPhieuDichVu.Location = new Point(21, 25);
            picPhieuDichVu.Name = "picPhieuDichVu";
            picPhieuDichVu.Size = new Size(63, 63);
            picPhieuDichVu.SizeMode = PictureBoxSizeMode.Zoom;
            picPhieuDichVu.TabIndex = 0;
            picPhieuDichVu.TabStop = false;
            picPhieuDichVu.Click += btnPhieuDichVu_Click;
            // 
            // pnlPhanCong
            // 
            pnlPhanCong.AccessibleName = "Phân công";
            pnlPhanCong.AccessibleRole = AccessibleRole.PushButton;
            pnlPhanCong.BackColor = Color.White;
            pnlPhanCong.BorderStyle = BorderStyle.FixedSingle;
            pnlPhanCong.Controls.Add(picMoPhanCong);
            pnlPhanCong.Controls.Add(lblMoTaPhanCong);
            pnlPhanCong.Controls.Add(lblPhanCong);
            pnlPhanCong.Controls.Add(picPhanCong);
            pnlPhanCong.Cursor = Cursors.Hand;
            pnlPhanCong.Dock = DockStyle.Fill;
            pnlPhanCong.Location = new Point(523, 149);
            pnlPhanCong.Margin = new Padding(12);
            pnlPhanCong.Name = "pnlPhanCong";
            pnlPhanCong.Size = new Size(487, 113);
            pnlPhanCong.TabIndex = 3;
            pnlPhanCong.Click += btnPhanCong_Click;
            pnlPhanCong.Paint += pnlChucNang_Paint;
            pnlPhanCong.MouseEnter += pnlChucNang_DoiMau;
            pnlPhanCong.MouseLeave += pnlChucNang_DoiMau;
            // 
            // picMoPhanCong
            // 
            picMoPhanCong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picMoPhanCong.Image = (Image)resources.GetObject("picMoPhanCong.Image");
            picMoPhanCong.Location = new Point(445, 46);
            picMoPhanCong.Name = "picMoPhanCong";
            picMoPhanCong.Size = new Size(20, 20);
            picMoPhanCong.SizeMode = PictureBoxSizeMode.Zoom;
            picMoPhanCong.TabIndex = 3;
            picMoPhanCong.TabStop = false;
            picMoPhanCong.Click += btnPhanCong_Click;
            // 
            // lblMoTaPhanCong
            // 
            lblMoTaPhanCong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMoTaPhanCong.Font = new Font("Segoe UI", 12F);
            lblMoTaPhanCong.ForeColor = Color.FromArgb(83, 102, 112);
            lblMoTaPhanCong.Location = new Point(99, 54);
            lblMoTaPhanCong.Name = "lblMoTaPhanCong";
            lblMoTaPhanCong.Size = new Size(330, 43);
            lblMoTaPhanCong.TabIndex = 2;
            lblMoTaPhanCong.Text = "Giao việc cho kỹ thuật viên";
            lblMoTaPhanCong.TextAlign = ContentAlignment.MiddleLeft;
            lblMoTaPhanCong.Click += btnPhanCong_Click;
            // 
            // lblPhanCong
            // 
            lblPhanCong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPhanCong.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPhanCong.ForeColor = Color.FromArgb(23, 45, 54);
            lblPhanCong.Location = new Point(98, 22);
            lblPhanCong.Name = "lblPhanCong";
            lblPhanCong.Size = new Size(327, 32);
            lblPhanCong.TabIndex = 1;
            lblPhanCong.Text = "Phân công";
            lblPhanCong.TextAlign = ContentAlignment.MiddleLeft;
            lblPhanCong.Click += btnPhanCong_Click;
            // 
            // picPhanCong
            // 
            picPhanCong.Image = (Image)resources.GetObject("picPhanCong.Image");
            picPhanCong.Location = new Point(21, 25);
            picPhanCong.Name = "picPhanCong";
            picPhanCong.Size = new Size(63, 63);
            picPhanCong.SizeMode = PictureBoxSizeMode.Zoom;
            picPhanCong.TabIndex = 0;
            picPhanCong.TabStop = false;
            picPhanCong.Click += btnPhanCong_Click;
            // 
            // pnlViecCuaToi
            // 
            pnlViecCuaToi.AccessibleName = "Việc của tôi";
            pnlViecCuaToi.AccessibleRole = AccessibleRole.PushButton;
            pnlViecCuaToi.BackColor = Color.White;
            pnlViecCuaToi.BorderStyle = BorderStyle.FixedSingle;
            pnlViecCuaToi.Controls.Add(picMoViecCuaToi);
            pnlViecCuaToi.Controls.Add(lblMoTaViecCuaToi);
            pnlViecCuaToi.Controls.Add(lblViecCuaToi);
            pnlViecCuaToi.Controls.Add(picViecCuaToi);
            pnlViecCuaToi.Cursor = Cursors.Hand;
            pnlViecCuaToi.Dock = DockStyle.Fill;
            pnlViecCuaToi.Location = new Point(12, 286);
            pnlViecCuaToi.Margin = new Padding(12);
            pnlViecCuaToi.Name = "pnlViecCuaToi";
            pnlViecCuaToi.Size = new Size(487, 113);
            pnlViecCuaToi.TabIndex = 4;
            pnlViecCuaToi.Click += btnViecCuaToi_Click;
            pnlViecCuaToi.Paint += pnlChucNang_Paint;
            pnlViecCuaToi.MouseEnter += pnlChucNang_DoiMau;
            pnlViecCuaToi.MouseLeave += pnlChucNang_DoiMau;
            // 
            // picMoViecCuaToi
            // 
            picMoViecCuaToi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picMoViecCuaToi.Image = (Image)resources.GetObject("picMoViecCuaToi.Image");
            picMoViecCuaToi.Location = new Point(445, 46);
            picMoViecCuaToi.Name = "picMoViecCuaToi";
            picMoViecCuaToi.Size = new Size(20, 20);
            picMoViecCuaToi.SizeMode = PictureBoxSizeMode.Zoom;
            picMoViecCuaToi.TabIndex = 3;
            picMoViecCuaToi.TabStop = false;
            picMoViecCuaToi.Click += btnViecCuaToi_Click;
            // 
            // lblMoTaViecCuaToi
            // 
            lblMoTaViecCuaToi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMoTaViecCuaToi.Font = new Font("Segoe UI", 12F);
            lblMoTaViecCuaToi.ForeColor = Color.FromArgb(83, 102, 112);
            lblMoTaViecCuaToi.Location = new Point(99, 54);
            lblMoTaViecCuaToi.Name = "lblMoTaViecCuaToi";
            lblMoTaViecCuaToi.Size = new Size(330, 43);
            lblMoTaViecCuaToi.TabIndex = 2;
            lblMoTaViecCuaToi.Text = "Xem nhiệm vụ được giao";
            lblMoTaViecCuaToi.TextAlign = ContentAlignment.MiddleLeft;
            lblMoTaViecCuaToi.Click += btnViecCuaToi_Click;
            // 
            // lblViecCuaToi
            // 
            lblViecCuaToi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblViecCuaToi.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblViecCuaToi.ForeColor = Color.FromArgb(23, 45, 54);
            lblViecCuaToi.Location = new Point(98, 22);
            lblViecCuaToi.Name = "lblViecCuaToi";
            lblViecCuaToi.Size = new Size(327, 32);
            lblViecCuaToi.TabIndex = 1;
            lblViecCuaToi.Text = "Việc của tôi";
            lblViecCuaToi.TextAlign = ContentAlignment.MiddleLeft;
            lblViecCuaToi.Click += btnViecCuaToi_Click;
            // 
            // picViecCuaToi
            // 
            picViecCuaToi.Image = (Image)resources.GetObject("picViecCuaToi.Image");
            picViecCuaToi.Location = new Point(21, 25);
            picViecCuaToi.Name = "picViecCuaToi";
            picViecCuaToi.Size = new Size(63, 63);
            picViecCuaToi.SizeMode = PictureBoxSizeMode.Zoom;
            picViecCuaToi.TabIndex = 0;
            picViecCuaToi.TabStop = false;
            picViecCuaToi.Click += btnViecCuaToi_Click;
            // 
            // lblChonCongViec
            // 
            lblChonCongViec.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblChonCongViec.Font = new Font("Segoe UI", 14.5F);
            lblChonCongViec.ForeColor = Color.FromArgb(83, 102, 112);
            lblChonCongViec.Location = new Point(32, 107);
            lblChonCongViec.Name = "lblChonCongViec";
            lblChonCongViec.Size = new Size(1002, 30);
            lblChonCongViec.TabIndex = 1;
            lblChonCongViec.Text = "Chọn công việc để bắt đầu.";
            lblChonCongViec.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLoiChao
            // 
            lblLoiChao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLoiChao.AutoEllipsis = true;
            lblLoiChao.Font = new Font("Segoe UI", 24.5F, FontStyle.Bold);
            lblLoiChao.ForeColor = Color.FromArgb(23, 45, 54);
            lblLoiChao.Location = new Point(29, 51);
            lblLoiChao.Name = "lblLoiChao";
            lblLoiChao.Size = new Size(1005, 48);
            lblLoiChao.TabIndex = 0;
            lblLoiChao.Text = "Chào Minh Anh!";
            lblLoiChao.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1320, 740);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1100, 712);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Repair Center";
            FormClosing += FrmMain_FormClosing;
            Load += FrmMain_Load;
            pnlMenu.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlTrangChu.ResumeLayout(false);
            pnlGoiY.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picGoiY).EndInit();
            tblChucNang.ResumeLayout(false);
            pnlKhachHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picMoKhachHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)picKhachHang).EndInit();
            pnlThietBi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picMoThietBi).EndInit();
            ((System.ComponentModel.ISupportInitialize)picThietBi).EndInit();
            pnlPhieuDichVu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picMoPhieuDichVu).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPhieuDichVu).EndInit();
            pnlPhanCong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picMoPhanCong).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPhanCong).EndInit();
            pnlViecCuaToi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picMoViecCuaToi).EndInit();
            ((System.ComponentModel.ISupportInitialize)picViecCuaToi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Button btnTrangChu;
        private Panel pnlDuongTren;
        private Button btnKhachHang;
        private Button btnThietBi;
        private Button btnPhieuDichVu;
        private Button btnPhanCong;
        private Button btnViecCuaToi;
        private Label lblVietTat;
        private Label lblHoTen;
        private Label lblVaiTro;
        private Panel pnlDuongDuoi;
        private Button btnDangXuat;
        private Panel pnlContent;
        private Panel pnlTrangChu;
        private Label lblLoiChao;
        private Label lblChonCongViec;
        private TableLayoutPanel tblChucNang;
        private Panel pnlKhachHang;
        private PictureBox picKhachHang;
        private Label lblKhachHang;
        private Label lblMoTaKhachHang;
        private PictureBox picMoKhachHang;
        private Panel pnlThietBi;
        private PictureBox picThietBi;
        private Label lblThietBi;
        private Label lblMoTaThietBi;
        private PictureBox picMoThietBi;
        private Panel pnlPhieuDichVu;
        private PictureBox picPhieuDichVu;
        private Label lblPhieuDichVu;
        private Label lblMoTaPhieuDichVu;
        private PictureBox picMoPhieuDichVu;
        private Panel pnlPhanCong;
        private PictureBox picPhanCong;
        private Label lblPhanCong;
        private Label lblMoTaPhanCong;
        private PictureBox picMoPhanCong;
        private Panel pnlViecCuaToi;
        private PictureBox picViecCuaToi;
        private Label lblViecCuaToi;
        private Label lblMoTaViecCuaToi;
        private PictureBox picMoViecCuaToi;
        private Panel pnlGoiY;
        private PictureBox picGoiY;
        private Label lblGoiY;
    }
}
