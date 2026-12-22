namespace QLDongHo.GUI.Forms.GiaoDich
{
    partial class FormDonDatHang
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
            this.grpCreate = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnTaoDon = new System.Windows.Forms.Button();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnXoaSP = new System.Windows.Forms.Button();
            this.gvCart = new System.Windows.Forms.DataGridView();
            this.btnThemSP = new System.Windows.Forms.Button();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.cboDongHo = new System.Windows.Forms.ComboBox();
            this.lblAddProd = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.cboNV = new System.Windows.Forms.ComboBox();
            this.lblNV = new System.Windows.Forms.Label();
            this.btnThemDiaChi = new System.Windows.Forms.Button();
            this.cboDiaChi = new System.Windows.Forms.ComboBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.cboKH = new System.Windows.Forms.ComboBox();
            this.lblKH = new System.Windows.Forms.Label();
            this.cboTrangThaiTao = new System.Windows.Forms.ComboBox();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.lblNgayDat = new System.Windows.Forms.Label();
            this.cboKenh = new System.Windows.Forms.ComboBox();
            this.lblKenh = new System.Windows.Forms.Label();
            this.txtMaDDH = new System.Windows.Forms.TextBox();
            this.lblMaDDH = new System.Windows.Forms.Label();
            this.lblLoc = new System.Windows.Forms.Label();
            this.cboLocTT = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.gvOrders = new System.Windows.Forms.DataGridView();
            this.lblCT = new System.Windows.Forms.Label();
            this.gvOrderDetails = new System.Windows.Forms.DataGridView();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuyDon = new System.Windows.Forms.Button();
            this.btnLapHoaDon = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpCreate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvCart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvOrderDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(14, 78, 78);
            this.lblTitle.Location = new System.Drawing.Point(455, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(800, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "TIẾP NHẬN & QUẢN LÝ ĐƠN ĐẶT HÀNG KHÁCH HÀNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpCreate
            // 
            this.grpCreate.BackColor = System.Drawing.Color.White;
            this.grpCreate.Controls.Add(this.btnLamMoi);
            this.grpCreate.Controls.Add(this.btnTaoDon);
            this.grpCreate.Controls.Add(this.lblTongTien);
            this.grpCreate.Controls.Add(this.btnXoaSP);
            this.grpCreate.Controls.Add(this.gvCart);
            this.grpCreate.Controls.Add(this.btnThemSP);
            this.grpCreate.Controls.Add(this.numSoLuong);
            this.grpCreate.Controls.Add(this.cboDongHo);
            this.grpCreate.Controls.Add(this.lblAddProd);
            this.grpCreate.Controls.Add(this.txtGhiChu);
            this.grpCreate.Controls.Add(this.lblGhiChu);
            this.grpCreate.Controls.Add(this.cboNV);
            this.grpCreate.Controls.Add(this.lblNV);
            this.grpCreate.Controls.Add(this.btnThemDiaChi);
            this.grpCreate.Controls.Add(this.cboDiaChi);
            this.grpCreate.Controls.Add(this.lblDiaChi);
            this.grpCreate.Controls.Add(this.cboKH);
            this.grpCreate.Controls.Add(this.lblKH);
            this.grpCreate.Controls.Add(this.cboTrangThaiTao);
            this.grpCreate.Controls.Add(this.dtpNgayDat);
            this.grpCreate.Controls.Add(this.lblNgayDat);
            this.grpCreate.Controls.Add(this.cboKenh);
            this.grpCreate.Controls.Add(this.lblKenh);
            this.grpCreate.Controls.Add(this.txtMaDDH);
            this.grpCreate.Controls.Add(this.lblMaDDH);
            this.grpCreate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCreate.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.grpCreate.Location = new System.Drawing.Point(14, 14);
            this.grpCreate.Name = "grpCreate";
            this.grpCreate.Size = new System.Drawing.Size(430, 610);
            this.grpCreate.TabIndex = 1;
            this.grpCreate.TabStop = false;
            this.grpCreate.Text = "Tạo đơn đặt hàng mới";
            // 
            // lblMaDDH
            // 
            this.lblMaDDH.AutoSize = true;
            this.lblMaDDH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaDDH.Location = new System.Drawing.Point(12, 31);
            this.lblMaDDH.Name = "lblMaDDH";
            this.lblMaDDH.Size = new System.Drawing.Size(92, 17);
            this.lblMaDDH.TabIndex = 0;
            this.lblMaDDH.Text = "Mã đơn hàng:";
            // 
            // txtMaDDH
            // 
            this.txtMaDDH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaDDH.Location = new System.Drawing.Point(125, 28);
            this.txtMaDDH.Name = "txtMaDDH";
            this.txtMaDDH.Size = new System.Drawing.Size(135, 24);
            this.txtMaDDH.TabIndex = 1;
            // 
            // lblKenh
            // 
            this.lblKenh.AutoSize = true;
            this.lblKenh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKenh.Location = new System.Drawing.Point(268, 31);
            this.lblKenh.Name = "lblKenh";
            this.lblKenh.Size = new System.Drawing.Size(42, 17);
            this.lblKenh.TabIndex = 2;
            this.lblKenh.Text = "Kênh:";
            // 
            // cboKenh
            // 
            this.cboKenh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKenh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKenh.Items.AddRange(new object[] {
            "Điện thoại",
            "Trực tiếp"});
            this.cboKenh.Location = new System.Drawing.Point(312, 28);
            this.cboKenh.Name = "cboKenh";
            this.cboKenh.Size = new System.Drawing.Size(106, 25);
            this.cboKenh.TabIndex = 3;
            // 
            // lblNgayDat
            // 
            this.lblNgayDat.AutoSize = true;
            this.lblNgayDat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgayDat.Location = new System.Drawing.Point(12, 65);
            this.lblNgayDat.Name = "lblNgayDat";
            this.lblNgayDat.Size = new System.Drawing.Size(68, 17);
            this.lblNgayDat.TabIndex = 4;
            this.lblNgayDat.Text = "Ngày đặt:";
            // 
            // dtpNgayDat
            // 
            this.dtpNgayDat.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayDat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayDat.Location = new System.Drawing.Point(125, 62);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(155, 24);
            this.dtpNgayDat.TabIndex = 5;
            // 
            // cboTrangThaiTao
            // 
            this.cboTrangThaiTao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiTao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTrangThaiTao.Items.AddRange(new object[] {
            "Chờ xác nhận",
            "Đã xác nhận"});
            this.cboTrangThaiTao.Location = new System.Drawing.Point(286, 62);
            this.cboTrangThaiTao.Name = "cboTrangThaiTao";
            this.cboTrangThaiTao.Size = new System.Drawing.Size(132, 25);
            this.cboTrangThaiTao.TabIndex = 6;
            // 
            // lblKH
            // 
            this.lblKH.AutoSize = true;
            this.lblKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKH.Location = new System.Drawing.Point(12, 99);
            this.lblKH.Name = "lblKH";
            this.lblKH.Size = new System.Drawing.Size(83, 17);
            this.lblKH.TabIndex = 7;
            this.lblKH.Text = "Khách hàng:";
            // 
            // cboKH
            // 
            this.cboKH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKH.Location = new System.Drawing.Point(125, 96);
            this.cboKH.Name = "cboKH";
            this.cboKH.Size = new System.Drawing.Size(293, 25);
            this.cboKH.TabIndex = 8;
            this.cboKH.SelectedIndexChanged += new System.EventHandler(this.CboKH_SelectedIndexChanged);
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDiaChi.Location = new System.Drawing.Point(12, 133);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(85, 17);
            this.lblDiaChi.TabIndex = 9;
            this.lblDiaChi.Text = "Địa chỉ giao:";
            // 
            // cboDiaChi
            // 
            this.cboDiaChi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboDiaChi.Location = new System.Drawing.Point(125, 130);
            this.cboDiaChi.Name = "cboDiaChi";
            this.cboDiaChi.Size = new System.Drawing.Size(235, 25);
            this.cboDiaChi.TabIndex = 10;
            // 
            // btnThemDiaChi
            // 
            this.btnThemDiaChi.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnThemDiaChi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemDiaChi.ForeColor = System.Drawing.Color.White;
            this.btnThemDiaChi.Location = new System.Drawing.Point(366, 129);
            this.btnThemDiaChi.Name = "btnThemDiaChi";
            this.btnThemDiaChi.Size = new System.Drawing.Size(52, 27);
            this.btnThemDiaChi.TabIndex = 11;
            this.btnThemDiaChi.Text = "+";
            this.btnThemDiaChi.UseVisualStyleBackColor = false;
            this.btnThemDiaChi.Click += new System.EventHandler(this.BtnThemDiaChi_Click);
            // 
            // lblNV
            // 
            this.lblNV.AutoSize = true;
            this.lblNV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNV.Location = new System.Drawing.Point(12, 167);
            this.lblNV.Name = "lblNV";
            this.lblNV.Size = new System.Drawing.Size(93, 17);
            this.lblNV.TabIndex = 12;
            this.lblNV.Text = "NV tiếp nhận:";
            // 
            // cboNV
            // 
            this.cboNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNV.Location = new System.Drawing.Point(125, 164);
            this.cboNV.Name = "cboNV";
            this.cboNV.Size = new System.Drawing.Size(293, 25);
            this.cboNV.TabIndex = 13;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGhiChu.Location = new System.Drawing.Point(12, 201);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(58, 17);
            this.lblGhiChu.TabIndex = 14;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGhiChu.Location = new System.Drawing.Point(125, 198);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(293, 24);
            this.txtGhiChu.TabIndex = 15;
            // 
            // lblAddProd
            // 
            this.lblAddProd.AutoSize = true;
            this.lblAddProd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAddProd.ForeColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.lblAddProd.Location = new System.Drawing.Point(12, 236);
            this.lblAddProd.Name = "lblAddProd";
            this.lblAddProd.Size = new System.Drawing.Size(202, 17);
            this.lblAddProd.TabIndex = 16;
            this.lblAddProd.Text = "--- Thêm đồng hồ vào đơn ---";
            // 
            // cboDongHo
            // 
            this.cboDongHo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDongHo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboDongHo.Location = new System.Drawing.Point(12, 262);
            this.cboDongHo.Name = "cboDongHo";
            this.cboDongHo.Size = new System.Drawing.Size(245, 25);
            this.cboDongHo.TabIndex = 17;
            // 
            // numSoLuong
            // 
            this.numSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSoLuong.Location = new System.Drawing.Point(263, 262);
            this.numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(65, 24);
            this.numSoLuong.TabIndex = 18;
            this.numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemSP
            // 
            this.btnThemSP.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnThemSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemSP.ForeColor = System.Drawing.Color.White;
            this.btnThemSP.Location = new System.Drawing.Point(334, 261);
            this.btnThemSP.Name = "btnThemSP";
            this.btnThemSP.Size = new System.Drawing.Size(84, 28);
            this.btnThemSP.TabIndex = 19;
            this.btnThemSP.Text = "Thêm";
            this.btnThemSP.UseVisualStyleBackColor = false;
            this.btnThemSP.Click += new System.EventHandler(this.BtnThemSP_Click);
            // 
            // gvCart
            // 
            this.gvCart.AllowUserToAddRows = false;
            this.gvCart.AllowUserToDeleteRows = false;
            this.gvCart.BackgroundColor = System.Drawing.Color.White;
            this.gvCart.Location = new System.Drawing.Point(12, 296);
            this.gvCart.Name = "gvCart";
            this.gvCart.ReadOnly = true;
            this.gvCart.RowHeadersVisible = false;
            this.gvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvCart.Size = new System.Drawing.Size(406, 200);
            this.gvCart.TabIndex = 20;
            // 
            // btnXoaSP
            // 
            this.btnXoaSP.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoaSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoaSP.ForeColor = System.Drawing.Color.White;
            this.btnXoaSP.Location = new System.Drawing.Point(12, 502);
            this.btnXoaSP.Name = "btnXoaSP";
            this.btnXoaSP.Size = new System.Drawing.Size(125, 32);
            this.btnXoaSP.TabIndex = 21;
            this.btnXoaSP.Text = "Xóa dòng chọn";
            this.btnXoaSP.UseVisualStyleBackColor = false;
            this.btnXoaSP.Click += new System.EventHandler(this.BtnXoaSP_Click);
            // 
            // lblTongTien
            // 
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblTongTien.Location = new System.Drawing.Point(145, 507);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(273, 24);
            this.lblTongTien.TabIndex = 22;
            this.lblTongTien.Text = "Tổng dự kiến: 0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnTaoDon
            // 
            this.btnTaoDon.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnTaoDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTaoDon.ForeColor = System.Drawing.Color.White;
            this.btnTaoDon.Location = new System.Drawing.Point(12, 542);
            this.btnTaoDon.Name = "btnTaoDon";
            this.btnTaoDon.Size = new System.Drawing.Size(265, 40);
            this.btnTaoDon.TabIndex = 23;
            this.btnTaoDon.Text = "Lưu Đơn Đặt Hàng";
            this.btnTaoDon.UseVisualStyleBackColor = false;
            this.btnTaoDon.Click += new System.EventHandler(this.BtnTaoDon_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(254, 249, 195);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.btnLamMoi.Location = new System.Drawing.Point(285, 542);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(133, 40);
            this.btnLamMoi.TabIndex = 24;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.BtnLamMoi_Click);
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
            this.lblLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLoc.Location = new System.Drawing.Point(458, 56);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(78, 17);
            this.lblLoc.TabIndex = 2;
            this.lblLoc.Text = "Trạng thái:";
            // 
            // cboLocTT
            // 
            this.cboLocTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTT.Items.AddRange(new object[] {
            "Tất cả",
            "Chờ xác nhận",
            "Đã xác nhận",
            "Đã lập hóa đơn",
            "Đã hủy"});
            this.cboLocTT.Location = new System.Drawing.Point(542, 53);
            this.cboLocTT.Name = "cboLocTT";
            this.cboLocTT.Size = new System.Drawing.Size(155, 25);
            this.cboLocTT.TabIndex = 3;
            this.cboLocTT.SelectedIndexChanged += new System.EventHandler(this.CboLocTT_SelectedIndexChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(710, 56);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(34, 17);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Tìm:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(750, 53);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(390, 24);
            this.txtSearch.TabIndex = 5;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(1148, 51);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(100, 30);
            this.btnTim.TabIndex = 6;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.BtnTim_Click);
            // 
            // gvOrders
            // 
            this.gvOrders.AllowUserToAddRows = false;
            this.gvOrders.AllowUserToDeleteRows = false;
            this.gvOrders.BackgroundColor = System.Drawing.Color.White;
            this.gvOrders.Location = new System.Drawing.Point(458, 90);
            this.gvOrders.Name = "gvOrders";
            this.gvOrders.ReadOnly = true;
            this.gvOrders.RowHeadersVisible = false;
            this.gvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvOrders.Size = new System.Drawing.Size(790, 305);
            this.gvOrders.TabIndex = 7;
            this.gvOrders.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvOrders_CellClick);
            // 
            // lblCT
            // 
            this.lblCT.AutoSize = true;
            this.lblCT.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCT.ForeColor = System.Drawing.Color.FromArgb(14, 78, 78);
            this.lblCT.Location = new System.Drawing.Point(458, 403);
            this.lblCT.Name = "lblCT";
            this.lblCT.Size = new System.Drawing.Size(277, 17);
            this.lblCT.TabIndex = 8;
            this.lblCT.Text = "Chi tiết sản phẩm của đơn đặt hàng đã chọn:";
            // 
            // gvOrderDetails
            // 
            this.gvOrderDetails.AllowUserToAddRows = false;
            this.gvOrderDetails.AllowUserToDeleteRows = false;
            this.gvOrderDetails.BackgroundColor = System.Drawing.Color.White;
            this.gvOrderDetails.Location = new System.Drawing.Point(458, 428);
            this.gvOrderDetails.Name = "gvOrderDetails";
            this.gvOrderDetails.ReadOnly = true;
            this.gvOrderDetails.RowHeadersVisible = false;
            this.gvOrderDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvOrderDetails.Size = new System.Drawing.Size(790, 196);
            this.gvOrderDetails.TabIndex = 9;
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(458, 634);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(140, 38);
            this.btnXacNhan.TabIndex = 10;
            this.btnXacNhan.Text = "Xác nhận đơn";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.BtnXacNhan_Click);
            // 
            // btnHuyDon
            // 
            this.btnHuyDon.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnHuyDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHuyDon.ForeColor = System.Drawing.Color.White;
            this.btnHuyDon.Location = new System.Drawing.Point(606, 634);
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Size = new System.Drawing.Size(120, 38);
            this.btnHuyDon.TabIndex = 11;
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.UseVisualStyleBackColor = false;
            this.btnHuyDon.Click += new System.EventHandler(this.BtnHuyDon_Click);
            // 
            // btnLapHoaDon
            // 
            this.btnLapHoaDon.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnLapHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLapHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnLapHoaDon.Location = new System.Drawing.Point(734, 634);
            this.btnLapHoaDon.Name = "btnLapHoaDon";
            this.btnLapHoaDon.Size = new System.Drawing.Size(230, 38);
            this.btnLapHoaDon.TabIndex = 12;
            this.btnLapHoaDon.Text = "Chuyển sang Lập Hóa Đơn";
            this.btnLapHoaDon.UseVisualStyleBackColor = false;
            this.btnLapHoaDon.Click += new System.EventHandler(this.BtnLapHoaDon_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(1138, 634);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 38);
            this.btnThoat.TabIndex = 13;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.BtnThoat_Click);
            // 
            // FormDonDatHang
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLapHoaDon);
            this.Controls.Add(this.btnHuyDon);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.gvOrderDetails);
            this.Controls.Add(this.lblCT);
            this.Controls.Add(this.gvOrders);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cboLocTT);
            this.Controls.Add(this.lblLoc);
            this.Controls.Add(this.grpCreate);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormDonDatHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "3.1 Tiếp nhận Đơn đặt hàng (Trực tiếp / Điện thoại)";
            this.Load += new System.EventHandler(this.FormDonDatHang_Load);
            this.grpCreate.ResumeLayout(false);
            this.grpCreate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvCart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvOrderDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpCreate;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnTaoDon;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXoaSP;
        private System.Windows.Forms.DataGridView gvCart;
        private System.Windows.Forms.Button btnThemSP;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.ComboBox cboDongHo;
        private System.Windows.Forms.Label lblAddProd;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.ComboBox cboNV;
        private System.Windows.Forms.Label lblNV;
        private System.Windows.Forms.Button btnThemDiaChi;
        private System.Windows.Forms.ComboBox cboDiaChi;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.ComboBox cboKH;
        private System.Windows.Forms.Label lblKH;
        private System.Windows.Forms.ComboBox cboTrangThaiTao;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.Label lblNgayDat;
        private System.Windows.Forms.ComboBox cboKenh;
        private System.Windows.Forms.Label lblKenh;
        private System.Windows.Forms.TextBox txtMaDDH;
        private System.Windows.Forms.Label lblMaDDH;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLocTT;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView gvOrders;
        private System.Windows.Forms.Label lblCT;
        private System.Windows.Forms.DataGridView gvOrderDetails;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuyDon;
        private System.Windows.Forms.Button btnLapHoaDon;
        private System.Windows.Forms.Button btnThoat;
    }
}
