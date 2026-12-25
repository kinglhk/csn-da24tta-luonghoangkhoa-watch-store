namespace QLDongHo.GUI.Forms.SanPham
{
    partial class FormDongHo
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.btnChonAnh = new System.Windows.Forms.Button();
            this.txtHinhAnh = new System.Windows.Forms.TextBox();
            this.lblHinhAnh = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txtDoChiuNuoc = new System.Windows.Forms.TextBox();
            this.lblDoChiuNuoc = new System.Windows.Forms.Label();
            this.txtChatLieu = new System.Windows.Forms.TextBox();
            this.lblChatLieu = new System.Windows.Forms.Label();
            this.numDuongKinh = new System.Windows.Forms.NumericUpDown();
            this.lblDuongKinh = new System.Windows.Forms.Label();
            this.cboNCC = new System.Windows.Forms.ComboBox();
            this.lblNCC = new System.Windows.Forms.Label();
            this.cboNhanHieu = new System.Windows.Forms.ComboBox();
            this.lblNhanHieu = new System.Windows.Forms.Label();
            this.numBaoHanh = new System.Windows.Forms.NumericUpDown();
            this.lblBaoHanh = new System.Windows.Forms.Label();
            this.numTon = new System.Windows.Forms.NumericUpDown();
            this.lblTon = new System.Windows.Forms.Label();
            this.txtGiaBan = new System.Windows.Forms.TextBox();
            this.lblGiaBan = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.gvDongHo = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuongKinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBaoHanh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDongHo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(14, 78, 78);
            this.lblTitle.Location = new System.Drawing.Point(445, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(745, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ DANH MỤC ĐỒNG HỒ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfo
            // 
            this.grpInfo.BackColor = System.Drawing.Color.White;
            this.grpInfo.Controls.Add(this.picAnh);
            this.grpInfo.Controls.Add(this.btnChonAnh);
            this.grpInfo.Controls.Add(this.txtHinhAnh);
            this.grpInfo.Controls.Add(this.lblHinhAnh);
            this.grpInfo.Controls.Add(this.txtMoTa);
            this.grpInfo.Controls.Add(this.lblMoTa);
            this.grpInfo.Controls.Add(this.txtDoChiuNuoc);
            this.grpInfo.Controls.Add(this.lblDoChiuNuoc);
            this.grpInfo.Controls.Add(this.txtChatLieu);
            this.grpInfo.Controls.Add(this.lblChatLieu);
            this.grpInfo.Controls.Add(this.numDuongKinh);
            this.grpInfo.Controls.Add(this.lblDuongKinh);
            this.grpInfo.Controls.Add(this.cboNCC);
            this.grpInfo.Controls.Add(this.lblNCC);
            this.grpInfo.Controls.Add(this.cboNhanHieu);
            this.grpInfo.Controls.Add(this.lblNhanHieu);
            this.grpInfo.Controls.Add(this.numBaoHanh);
            this.grpInfo.Controls.Add(this.lblBaoHanh);
            this.grpInfo.Controls.Add(this.numTon);
            this.grpInfo.Controls.Add(this.lblTon);
            this.grpInfo.Controls.Add(this.txtGiaBan);
            this.grpInfo.Controls.Add(this.lblGiaBan);
            this.grpInfo.Controls.Add(this.txtTen);
            this.grpInfo.Controls.Add(this.lblTen);
            this.grpInfo.Controls.Add(this.txtMa);
            this.grpInfo.Controls.Add(this.lblMa);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInfo.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.grpInfo.Location = new System.Drawing.Point(16, 16);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(420, 566);
            this.grpInfo.TabIndex = 1;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Thông tin đồng hồ";
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMa.Location = new System.Drawing.Point(14, 31);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(87, 17);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Mã đồng hồ:";
            // 
            // txtMa
            // 
            this.txtMa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMa.ForeColor = System.Drawing.Color.Black;
            this.txtMa.Location = new System.Drawing.Point(150, 28);
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(252, 24);
            this.txtMa.TabIndex = 1;
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTen.Location = new System.Drawing.Point(14, 64);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(91, 17);
            this.lblTen.TabIndex = 2;
            this.lblTen.Text = "Tên đồng hồ:";
            // 
            // txtTen
            // 
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTen.ForeColor = System.Drawing.Color.Black;
            this.txtTen.Location = new System.Drawing.Point(150, 61);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(252, 24);
            this.txtTen.TabIndex = 3;
            // 
            // lblGiaBan
            // 
            this.lblGiaBan.AutoSize = true;
            this.lblGiaBan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGiaBan.Location = new System.Drawing.Point(14, 97);
            this.lblGiaBan.Name = "lblGiaBan";
            this.lblGiaBan.Size = new System.Drawing.Size(98, 17);
            this.lblGiaBan.TabIndex = 4;
            this.lblGiaBan.Text = "Giá bán (VNĐ):";
            // 
            // txtGiaBan
            // 
            this.txtGiaBan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGiaBan.ForeColor = System.Drawing.Color.Black;
            this.txtGiaBan.Location = new System.Drawing.Point(150, 94);
            this.txtGiaBan.Name = "txtGiaBan";
            this.txtGiaBan.Size = new System.Drawing.Size(252, 24);
            this.txtGiaBan.TabIndex = 5;
            // 
            // lblTon
            // 
            this.lblTon.AutoSize = true;
            this.lblTon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTon.Location = new System.Drawing.Point(14, 130);
            this.lblTon.Name = "lblTon";
            this.lblTon.Size = new System.Drawing.Size(87, 17);
            this.lblTon.TabIndex = 6;
            this.lblTon.Text = "Số lượng tồn:";
            // 
            // numTon
            // 
            this.numTon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numTon.Location = new System.Drawing.Point(150, 127);
            this.numTon.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numTon.Name = "numTon";
            this.numTon.Size = new System.Drawing.Size(120, 24);
            this.numTon.TabIndex = 7;
            // 
            // lblBaoHanh
            // 
            this.lblBaoHanh.AutoSize = true;
            this.lblBaoHanh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBaoHanh.Location = new System.Drawing.Point(14, 163);
            this.lblBaoHanh.Name = "lblBaoHanh";
            this.lblBaoHanh.Size = new System.Drawing.Size(113, 17);
            this.lblBaoHanh.TabIndex = 8;
            this.lblBaoHanh.Text = "Bảo hành (tháng):";
            // 
            // numBaoHanh
            // 
            this.numBaoHanh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numBaoHanh.Location = new System.Drawing.Point(150, 160);
            this.numBaoHanh.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.numBaoHanh.Name = "numBaoHanh";
            this.numBaoHanh.Size = new System.Drawing.Size(120, 24);
            this.numBaoHanh.TabIndex = 9;
            this.numBaoHanh.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // lblNhanHieu
            // 
            this.lblNhanHieu.AutoSize = true;
            this.lblNhanHieu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanHieu.Location = new System.Drawing.Point(14, 196);
            this.lblNhanHieu.Name = "lblNhanHieu";
            this.lblNhanHieu.Size = new System.Drawing.Size(72, 17);
            this.lblNhanHieu.TabIndex = 10;
            this.lblNhanHieu.Text = "Nhãn hiệu:";
            // 
            // cboNhanHieu
            // 
            this.cboNhanHieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanHieu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNhanHieu.Location = new System.Drawing.Point(150, 193);
            this.cboNhanHieu.Name = "cboNhanHieu";
            this.cboNhanHieu.Size = new System.Drawing.Size(252, 25);
            this.cboNhanHieu.TabIndex = 11;
            // 
            // lblNCC
            // 
            this.lblNCC.AutoSize = true;
            this.lblNCC.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNCC.Location = new System.Drawing.Point(14, 230);
            this.lblNCC.Name = "lblNCC";
            this.lblNCC.Size = new System.Drawing.Size(94, 17);
            this.lblNCC.TabIndex = 12;
            this.lblNCC.Text = "Nhà cung cấp:";
            // 
            // cboNCC
            // 
            this.cboNCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNCC.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNCC.Location = new System.Drawing.Point(150, 227);
            this.cboNCC.Name = "cboNCC";
            this.cboNCC.Size = new System.Drawing.Size(252, 25);
            this.cboNCC.TabIndex = 13;
            // 
            // lblDuongKinh
            // 
            this.lblDuongKinh.AutoSize = true;
            this.lblDuongKinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDuongKinh.Location = new System.Drawing.Point(14, 264);
            this.lblDuongKinh.Name = "lblDuongKinh";
            this.lblDuongKinh.Size = new System.Drawing.Size(119, 17);
            this.lblDuongKinh.TabIndex = 14;
            this.lblDuongKinh.Text = "Đường kính (mm):";
            // 
            // numDuongKinh
            // 
            this.numDuongKinh.DecimalPlaces = 1;
            this.numDuongKinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numDuongKinh.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numDuongKinh.Location = new System.Drawing.Point(150, 261);
            this.numDuongKinh.Maximum = new decimal(new int[] { 70, 0, 0, 0 });
            this.numDuongKinh.Name = "numDuongKinh";
            this.numDuongKinh.Size = new System.Drawing.Size(120, 24);
            this.numDuongKinh.TabIndex = 15;
            this.numDuongKinh.Value = new decimal(new int[] { 400, 0, 0, 65536 });
            // 
            // lblChatLieu
            // 
            this.lblChatLieu.AutoSize = true;
            this.lblChatLieu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChatLieu.Location = new System.Drawing.Point(14, 297);
            this.lblChatLieu.Name = "lblChatLieu";
            this.lblChatLieu.Size = new System.Drawing.Size(87, 17);
            this.lblChatLieu.TabIndex = 16;
            this.lblChatLieu.Text = "Chất liệu dây:";
            // 
            // txtChatLieu
            // 
            this.txtChatLieu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtChatLieu.ForeColor = System.Drawing.Color.Black;
            this.txtChatLieu.Location = new System.Drawing.Point(150, 294);
            this.txtChatLieu.Name = "txtChatLieu";
            this.txtChatLieu.Size = new System.Drawing.Size(252, 24);
            this.txtChatLieu.TabIndex = 17;
            // 
            // lblDoChiuNuoc
            // 
            this.lblDoChiuNuoc.AutoSize = true;
            this.lblDoChiuNuoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDoChiuNuoc.Location = new System.Drawing.Point(14, 330);
            this.lblDoChiuNuoc.Name = "lblDoChiuNuoc";
            this.lblDoChiuNuoc.Size = new System.Drawing.Size(89, 17);
            this.lblDoChiuNuoc.TabIndex = 18;
            this.lblDoChiuNuoc.Text = "Độ chịu nước:";
            // 
            // txtDoChiuNuoc
            // 
            this.txtDoChiuNuoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDoChiuNuoc.ForeColor = System.Drawing.Color.Black;
            this.txtDoChiuNuoc.Location = new System.Drawing.Point(150, 327);
            this.txtDoChiuNuoc.Name = "txtDoChiuNuoc";
            this.txtDoChiuNuoc.Size = new System.Drawing.Size(252, 24);
            this.txtDoChiuNuoc.TabIndex = 19;
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMoTa.Location = new System.Drawing.Point(14, 363);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(102, 17);
            this.lblMoTa.TabIndex = 20;
            this.lblMoTa.Text = "Mô tả đồng hồ:";
            // 
            // txtMoTa
            // 
            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMoTa.ForeColor = System.Drawing.Color.Black;
            this.txtMoTa.Location = new System.Drawing.Point(150, 360);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(252, 48);
            this.txtMoTa.TabIndex = 21;
            // 
            // lblHinhAnh
            // 
            this.lblHinhAnh.AutoSize = true;
            this.lblHinhAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHinhAnh.Location = new System.Drawing.Point(14, 419);
            this.lblHinhAnh.Name = "lblHinhAnh";
            this.lblHinhAnh.Size = new System.Drawing.Size(65, 17);
            this.lblHinhAnh.TabIndex = 22;
            this.lblHinhAnh.Text = "Hình ảnh:";
            // 
            // txtHinhAnh
            // 
            this.txtHinhAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHinhAnh.Location = new System.Drawing.Point(150, 416);
            this.txtHinhAnh.Name = "txtHinhAnh";
            this.txtHinhAnh.ReadOnly = true;
            this.txtHinhAnh.Size = new System.Drawing.Size(172, 24);
            this.txtHinhAnh.TabIndex = 23;
            // 
            // btnChonAnh
            // 
            this.btnChonAnh.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnChonAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnChonAnh.ForeColor = System.Drawing.Color.Black;
            this.btnChonAnh.Location = new System.Drawing.Point(328, 415);
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Size = new System.Drawing.Size(74, 28);
            this.btnChonAnh.TabIndex = 24;
            this.btnChonAnh.Text = "Chọn...";
            this.btnChonAnh.UseVisualStyleBackColor = false;
            this.btnChonAnh.Click += new System.EventHandler(this.BtnChonAnh_Click);
            // 
            // picAnh
            // 
            this.picAnh.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Location = new System.Drawing.Point(150, 450);
            this.picAnh.Name = "picAnh";
            this.picAnh.Size = new System.Drawing.Size(120, 100);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.TabIndex = 25;
            this.picAnh.TabStop = false;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(450, 62);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(67, 17);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Tìm kiếm:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(530, 59);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(545, 24);
            this.txtSearch.TabIndex = 3;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(1085, 57);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(100, 30);
            this.btnTim.TabIndex = 4;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.BtnTim_Click);
            // 
            // gvDongHo
            // 
            this.gvDongHo.AllowUserToAddRows = false;
            this.gvDongHo.AllowUserToDeleteRows = false;
            this.gvDongHo.BackgroundColor = System.Drawing.Color.White;
            this.gvDongHo.Location = new System.Drawing.Point(450, 98);
            this.gvDongHo.Name = "gvDongHo";
            this.gvDongHo.ReadOnly = true;
            this.gvDongHo.RowHeadersVisible = false;
            this.gvDongHo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvDongHo.Size = new System.Drawing.Size(735, 484);
            this.gvDongHo.TabIndex = 5;
            this.gvDongHo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvDongHo_CellClick);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(16, 592);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(105, 38);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.BtnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(129, 592);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(105, 38);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.BtnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(242, 592);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(105, 38);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.BtnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(254, 249, 195);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.btnLamMoi.Location = new System.Drawing.Point(355, 592);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(110, 38);
            this.btnLamMoi.TabIndex = 9;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.BtnLamMoi_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(1075, 592);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 38);
            this.btnThoat.TabIndex = 10;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.BtnThoat_Click);
            // 
            // FormDongHo
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1204, 641);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.gvDongHo);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormDongHo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "1.1 Quản lý Danh mục Đồng hồ";
            this.Load += new System.EventHandler(this.FormDongHo_Load);
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuongKinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBaoHanh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDongHo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.Button btnChonAnh;
        private System.Windows.Forms.TextBox txtHinhAnh;
        private System.Windows.Forms.Label lblHinhAnh;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtDoChiuNuoc;
        private System.Windows.Forms.Label lblDoChiuNuoc;
        private System.Windows.Forms.TextBox txtChatLieu;
        private System.Windows.Forms.Label lblChatLieu;
        private System.Windows.Forms.NumericUpDown numDuongKinh;
        private System.Windows.Forms.Label lblDuongKinh;
        private System.Windows.Forms.ComboBox cboNCC;
        private System.Windows.Forms.Label lblNCC;
        private System.Windows.Forms.ComboBox cboNhanHieu;
        private System.Windows.Forms.Label lblNhanHieu;
        private System.Windows.Forms.NumericUpDown numBaoHanh;
        private System.Windows.Forms.Label lblBaoHanh;
        private System.Windows.Forms.NumericUpDown numTon;
        private System.Windows.Forms.Label lblTon;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.Label lblGiaBan;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView gvDongHo;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThoat;
    }
}
