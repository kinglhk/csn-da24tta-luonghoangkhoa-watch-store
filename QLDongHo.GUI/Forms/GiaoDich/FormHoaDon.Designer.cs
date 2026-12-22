namespace QLDongHo.GUI.Forms.GiaoDich
{
    partial class FormHoaDon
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
            this.btnLuuHD = new System.Windows.Forms.Button();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnXoaSP = new System.Windows.Forms.Button();
            this.gvCart = new System.Windows.Forms.DataGridView();
            this.btnThemSP = new System.Windows.Forms.Button();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.cboDongHo = new System.Windows.Forms.ComboBox();
            this.lblChonDH = new System.Windows.Forms.Label();
            this.cboNV = new System.Windows.Forms.ComboBox();
            this.lblNV = new System.Windows.Forms.Label();
            this.txtPhiShip = new System.Windows.Forms.TextBox();
            this.lblPhiShip = new System.Windows.Forms.Label();
            this.cboTrangThaiTao = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiHD = new System.Windows.Forms.Label();
            this.cboDiaChi = new System.Windows.Forms.ComboBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.cboKH = new System.Windows.Forms.ComboBox();
            this.lblKH = new System.Windows.Forms.Label();
            this.cboPTTT = new System.Windows.Forms.ComboBox();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.lblNgayLap = new System.Windows.Forms.Label();
            this.txtMaDonHang = new System.Windows.Forms.TextBox();
            this.lblMaDDH = new System.Windows.Forms.Label();
            this.txtSoHD = new System.Windows.Forms.TextBox();
            this.lblSoHD = new System.Windows.Forms.Label();
            this.lblLoc = new System.Windows.Forms.Label();
            this.cboLocTT = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.gvInvoices = new System.Windows.Forms.DataGridView();
            this.lblCT = new System.Windows.Forms.Label();
            this.gvDetails = new System.Windows.Forms.DataGridView();
            this.btnHoanTatHD = new System.Windows.Forms.Button();
            this.btnHuyHD = new System.Windows.Forms.Button();
            this.btnInHD = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpCreate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvCart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDetails)).BeginInit();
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
            this.lblTitle.Text = "LẬP HÓA ĐƠN THANH TOÁN & KÍCH HOẠT BẢO HÀNH";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpCreate
            // 
            this.grpCreate.BackColor = System.Drawing.Color.White;
            this.grpCreate.Controls.Add(this.btnLamMoi);
            this.grpCreate.Controls.Add(this.btnLuuHD);
            this.grpCreate.Controls.Add(this.lblTongTien);
            this.grpCreate.Controls.Add(this.btnXoaSP);
            this.grpCreate.Controls.Add(this.gvCart);
            this.grpCreate.Controls.Add(this.btnThemSP);
            this.grpCreate.Controls.Add(this.numSoLuong);
            this.grpCreate.Controls.Add(this.cboDongHo);
            this.grpCreate.Controls.Add(this.lblChonDH);
            this.grpCreate.Controls.Add(this.cboNV);
            this.grpCreate.Controls.Add(this.lblNV);
            this.grpCreate.Controls.Add(this.txtPhiShip);
            this.grpCreate.Controls.Add(this.lblPhiShip);
            this.grpCreate.Controls.Add(this.cboTrangThaiTao);
            this.grpCreate.Controls.Add(this.lblTrangThaiHD);
            this.grpCreate.Controls.Add(this.cboDiaChi);
            this.grpCreate.Controls.Add(this.lblDiaChi);
            this.grpCreate.Controls.Add(this.cboKH);
            this.grpCreate.Controls.Add(this.lblKH);
            this.grpCreate.Controls.Add(this.cboPTTT);
            this.grpCreate.Controls.Add(this.dtpNgayLap);
            this.grpCreate.Controls.Add(this.lblNgayLap);
            this.grpCreate.Controls.Add(this.txtMaDonHang);
            this.grpCreate.Controls.Add(this.lblMaDDH);
            this.grpCreate.Controls.Add(this.txtSoHD);
            this.grpCreate.Controls.Add(this.lblSoHD);
            this.grpCreate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCreate.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.grpCreate.Location = new System.Drawing.Point(14, 14);
            this.grpCreate.Name = "grpCreate";
            this.grpCreate.Size = new System.Drawing.Size(430, 610);
            this.grpCreate.TabIndex = 1;
            this.grpCreate.TabStop = false;
            this.grpCreate.Text = "Thông tin lập hóa đơn";
            // 
            // lblSoHD
            // 
            this.lblSoHD.AutoSize = true;
            this.lblSoHD.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSoHD.Location = new System.Drawing.Point(12, 31);
            this.lblSoHD.Name = "lblSoHD";
            this.lblSoHD.Size = new System.Drawing.Size(81, 17);
            this.lblSoHD.TabIndex = 0;
            this.lblSoHD.Text = "Số hóa đơn:";
            // 
            // txtSoHD
            // 
            this.txtSoHD.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSoHD.Location = new System.Drawing.Point(125, 28);
            this.txtSoHD.Name = "txtSoHD";
            this.txtSoHD.Size = new System.Drawing.Size(125, 24);
            this.txtSoHD.TabIndex = 1;
            // 
            // lblMaDDH
            // 
            this.lblMaDDH.AutoSize = true;
            this.lblMaDDH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaDDH.Location = new System.Drawing.Point(256, 31);
            this.lblMaDDH.Name = "lblMaDDH";
            this.lblMaDDH.Size = new System.Drawing.Size(58, 17);
            this.lblMaDDH.TabIndex = 2;
            this.lblMaDDH.Text = "Đơn ĐH:";
            // 
            // txtMaDonHang
            // 
            this.txtMaDonHang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaDonHang.Location = new System.Drawing.Point(316, 28);
            this.txtMaDonHang.Name = "txtMaDonHang";
            this.txtMaDonHang.ReadOnly = true;
            this.txtMaDonHang.Size = new System.Drawing.Size(102, 24);
            this.txtMaDonHang.TabIndex = 3;
            // 
            // lblNgayLap
            // 
            this.lblNgayLap.AutoSize = true;
            this.lblNgayLap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgayLap.Location = new System.Drawing.Point(12, 65);
            this.lblNgayLap.Name = "lblNgayLap";
            this.lblNgayLap.Size = new System.Drawing.Size(66, 17);
            this.lblNgayLap.TabIndex = 4;
            this.lblNgayLap.Text = "Ngày lập:";
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayLap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayLap.Location = new System.Drawing.Point(125, 62);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(155, 24);
            this.dtpNgayLap.TabIndex = 5;
            // 
            // cboPTTT
            // 
            this.cboPTTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPTTT.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboPTTT.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản",
            "Thẻ"});
            this.cboPTTT.Location = new System.Drawing.Point(286, 62);
            this.cboPTTT.Name = "cboPTTT";
            this.cboPTTT.Size = new System.Drawing.Size(132, 25);
            this.cboPTTT.TabIndex = 6;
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
            this.lblDiaChi.Size = new System.Drawing.Size(102, 17);
            this.lblDiaChi.TabIndex = 9;
            this.lblDiaChi.Text = "Giao / Nhận tại:";
            // 
            // cboDiaChi
            // 
            this.cboDiaChi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboDiaChi.Location = new System.Drawing.Point(125, 130);
            this.cboDiaChi.Name = "cboDiaChi";
            this.cboDiaChi.Size = new System.Drawing.Size(293, 25);
            this.cboDiaChi.TabIndex = 10;
            this.cboDiaChi.SelectedIndexChanged += new System.EventHandler(this.CboDiaChi_SelectedIndexChanged);
            // 
            // lblTrangThaiHD
            // 
            this.lblTrangThaiHD.AutoSize = true;
            this.lblTrangThaiHD.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTrangThaiHD.Location = new System.Drawing.Point(12, 167);
            this.lblTrangThaiHD.Name = "lblTrangThaiHD";
            this.lblTrangThaiHD.Size = new System.Drawing.Size(100, 17);
            this.lblTrangThaiHD.TabIndex = 11;
            this.lblTrangThaiHD.Text = "Trạng thái HĐ:";
            // 
            // cboTrangThaiTao
            // 
            this.cboTrangThaiTao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiTao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTrangThaiTao.Items.AddRange(new object[] {
            "Hoàn tất",
            "Đang giao",
            "Chờ thanh toán"});
            this.cboTrangThaiTao.Location = new System.Drawing.Point(125, 164);
            this.cboTrangThaiTao.Name = "cboTrangThaiTao";
            this.cboTrangThaiTao.Size = new System.Drawing.Size(135, 25);
            this.cboTrangThaiTao.TabIndex = 12;
            // 
            // lblPhiShip
            // 
            this.lblPhiShip.AutoSize = true;
            this.lblPhiShip.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhiShip.Location = new System.Drawing.Point(268, 167);
            this.lblPhiShip.Name = "lblPhiShip";
            this.lblPhiShip.Size = new System.Drawing.Size(57, 17);
            this.lblPhiShip.TabIndex = 13;
            this.lblPhiShip.Text = "Phí ship:";
            // 
            // txtPhiShip
            // 
            this.txtPhiShip.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhiShip.Location = new System.Drawing.Point(326, 164);
            this.txtPhiShip.Name = "txtPhiShip";
            this.txtPhiShip.Size = new System.Drawing.Size(92, 24);
            this.txtPhiShip.TabIndex = 14;
            this.txtPhiShip.Text = "0";
            // 
            // lblNV
            // 
            this.lblNV.AutoSize = true;
            this.lblNV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNV.Location = new System.Drawing.Point(12, 201);
            this.lblNV.Name = "lblNV";
            this.lblNV.Size = new System.Drawing.Size(73, 17);
            this.lblNV.TabIndex = 15;
            this.lblNV.Text = "NV lập HĐ:";
            // 
            // cboNV
            // 
            this.cboNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNV.Location = new System.Drawing.Point(125, 198);
            this.cboNV.Name = "cboNV";
            this.cboNV.Size = new System.Drawing.Size(293, 25);
            this.cboNV.TabIndex = 16;
            // 
            // lblChonDH
            // 
            this.lblChonDH.AutoSize = true;
            this.lblChonDH.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblChonDH.ForeColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.lblChonDH.Location = new System.Drawing.Point(12, 234);
            this.lblChonDH.Name = "lblChonDH";
            this.lblChonDH.Size = new System.Drawing.Size(176, 17);
            this.lblChonDH.TabIndex = 17;
            this.lblChonDH.Text = "--- Chọn đồng hồ bán ---";
            // 
            // cboDongHo
            // 
            this.cboDongHo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDongHo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboDongHo.Location = new System.Drawing.Point(12, 258);
            this.cboDongHo.Name = "cboDongHo";
            this.cboDongHo.Size = new System.Drawing.Size(245, 25);
            this.cboDongHo.TabIndex = 18;
            // 
            // numSoLuong
            // 
            this.numSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSoLuong.Location = new System.Drawing.Point(263, 258);
            this.numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(65, 24);
            this.numSoLuong.TabIndex = 19;
            this.numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemSP
            // 
            this.btnThemSP.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnThemSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemSP.ForeColor = System.Drawing.Color.White;
            this.btnThemSP.Location = new System.Drawing.Point(334, 257);
            this.btnThemSP.Name = "btnThemSP";
            this.btnThemSP.Size = new System.Drawing.Size(84, 28);
            this.btnThemSP.TabIndex = 20;
            this.btnThemSP.Text = "Thêm";
            this.btnThemSP.UseVisualStyleBackColor = false;
            this.btnThemSP.Click += new System.EventHandler(this.BtnThemSP_Click);
            // 
            // gvCart
            // 
            this.gvCart.AllowUserToAddRows = false;
            this.gvCart.AllowUserToDeleteRows = false;
            this.gvCart.BackgroundColor = System.Drawing.Color.White;
            this.gvCart.Location = new System.Drawing.Point(12, 292);
            this.gvCart.Name = "gvCart";
            this.gvCart.ReadOnly = true;
            this.gvCart.RowHeadersVisible = false;
            this.gvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvCart.Size = new System.Drawing.Size(406, 200);
            this.gvCart.TabIndex = 21;
            // 
            // btnXoaSP
            // 
            this.btnXoaSP.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoaSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoaSP.ForeColor = System.Drawing.Color.White;
            this.btnXoaSP.Location = new System.Drawing.Point(12, 498);
            this.btnXoaSP.Name = "btnXoaSP";
            this.btnXoaSP.Size = new System.Drawing.Size(125, 32);
            this.btnXoaSP.TabIndex = 22;
            this.btnXoaSP.Text = "Xóa dòng chọn";
            this.btnXoaSP.UseVisualStyleBackColor = false;
            this.btnXoaSP.Click += new System.EventHandler(this.BtnXoaSP_Click);
            // 
            // lblTongTien
            // 
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblTongTien.Location = new System.Drawing.Point(145, 503);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(273, 24);
            this.lblTongTien.TabIndex = 23;
            this.lblTongTien.Text = "Tổng tiền hàng: 0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnLuuHD
            // 
            this.btnLuuHD.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnLuuHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuHD.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLuuHD.ForeColor = System.Drawing.Color.White;
            this.btnLuuHD.Location = new System.Drawing.Point(12, 538);
            this.btnLuuHD.Name = "btnLuuHD";
            this.btnLuuHD.Size = new System.Drawing.Size(265, 40);
            this.btnLuuHD.TabIndex = 24;
            this.btnLuuHD.Text = "Thanh Toán & Lưu Hóa Đơn";
            this.btnLuuHD.UseVisualStyleBackColor = false;
            this.btnLuuHD.Click += new System.EventHandler(this.BtnLuuHD_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(254, 249, 195);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.btnLamMoi.Location = new System.Drawing.Point(285, 538);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(133, 40);
            this.btnLamMoi.TabIndex = 25;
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
            "Hoàn tất",
            "Đang giao",
            "Chờ thanh toán",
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
            // gvInvoices
            // 
            this.gvInvoices.AllowUserToAddRows = false;
            this.gvInvoices.AllowUserToDeleteRows = false;
            this.gvInvoices.BackgroundColor = System.Drawing.Color.White;
            this.gvInvoices.Location = new System.Drawing.Point(458, 90);
            this.gvInvoices.Name = "gvInvoices";
            this.gvInvoices.ReadOnly = true;
            this.gvInvoices.RowHeadersVisible = false;
            this.gvInvoices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvInvoices.Size = new System.Drawing.Size(790, 305);
            this.gvInvoices.TabIndex = 7;
            this.gvInvoices.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvInvoices_CellClick);
            // 
            // lblCT
            // 
            this.lblCT.AutoSize = true;
            this.lblCT.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCT.ForeColor = System.Drawing.Color.FromArgb(14, 78, 78);
            this.lblCT.Location = new System.Drawing.Point(458, 403);
            this.lblCT.Name = "lblCT";
            this.lblCT.Size = new System.Drawing.Size(262, 17);
            this.lblCT.TabIndex = 8;
            this.lblCT.Text = "Chi tiết sản phẩm trong hóa đơn đã chọn:";
            // 
            // gvDetails
            // 
            this.gvDetails.AllowUserToAddRows = false;
            this.gvDetails.AllowUserToDeleteRows = false;
            this.gvDetails.BackgroundColor = System.Drawing.Color.White;
            this.gvDetails.Location = new System.Drawing.Point(458, 428);
            this.gvDetails.Name = "gvDetails";
            this.gvDetails.ReadOnly = true;
            this.gvDetails.RowHeadersVisible = false;
            this.gvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvDetails.Size = new System.Drawing.Size(790, 196);
            this.gvDetails.TabIndex = 9;
            // 
            // btnHoanTatHD
            // 
            this.btnHoanTatHD.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnHoanTatHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoanTatHD.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHoanTatHD.ForeColor = System.Drawing.Color.White;
            this.btnHoanTatHD.Location = new System.Drawing.Point(458, 634);
            this.btnHoanTatHD.Name = "btnHoanTatHD";
            this.btnHoanTatHD.Size = new System.Drawing.Size(255, 38);
            this.btnHoanTatHD.TabIndex = 10;
            this.btnHoanTatHD.Text = "Xác nhận Hoàn tất (Kích hoạt BH)";
            this.btnHoanTatHD.UseVisualStyleBackColor = false;
            this.btnHoanTatHD.Click += new System.EventHandler(this.BtnHoanTatHD_Click);
            // 
            // btnHuyHD
            // 
            this.btnHuyHD.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnHuyHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyHD.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHuyHD.ForeColor = System.Drawing.Color.White;
            this.btnHuyHD.Location = new System.Drawing.Point(721, 634);
            this.btnHuyHD.Name = "btnHuyHD";
            this.btnHuyHD.Size = new System.Drawing.Size(130, 38);
            this.btnHuyHD.TabIndex = 11;
            this.btnHuyHD.Text = "Hủy Hóa đơn";
            this.btnHuyHD.UseVisualStyleBackColor = false;
            this.btnHuyHD.Click += new System.EventHandler(this.BtnHuyHD_Click);
            // 
            // btnInHD
            // 
            this.btnInHD.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnInHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInHD.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnInHD.ForeColor = System.Drawing.Color.White;
            this.btnInHD.Location = new System.Drawing.Point(859, 634);
            this.btnInHD.Name = "btnInHD";
            this.btnInHD.Size = new System.Drawing.Size(165, 38);
            this.btnInHD.TabIndex = 12;
            this.btnInHD.Text = "In / Xuất Hóa đơn";
            this.btnInHD.UseVisualStyleBackColor = false;
            this.btnInHD.Click += new System.EventHandler(this.BtnInHD_Click);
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
            // FormHoaDon
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnInHD);
            this.Controls.Add(this.btnHuyHD);
            this.Controls.Add(this.btnHoanTatHD);
            this.Controls.Add(this.gvDetails);
            this.Controls.Add(this.lblCT);
            this.Controls.Add(this.gvInvoices);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cboLocTT);
            this.Controls.Add(this.lblLoc);
            this.Controls.Add(this.grpCreate);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "3.2 Lập Hóa đơn Thanh toán";
            this.Load += new System.EventHandler(this.FormHoaDon_Load);
            this.grpCreate.ResumeLayout(false);
            this.grpCreate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvCart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpCreate;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnLuuHD;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXoaSP;
        private System.Windows.Forms.DataGridView gvCart;
        private System.Windows.Forms.Button btnThemSP;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.ComboBox cboDongHo;
        private System.Windows.Forms.Label lblChonDH;
        private System.Windows.Forms.ComboBox cboNV;
        private System.Windows.Forms.Label lblNV;
        private System.Windows.Forms.TextBox txtPhiShip;
        private System.Windows.Forms.Label lblPhiShip;
        private System.Windows.Forms.ComboBox cboTrangThaiTao;
        private System.Windows.Forms.Label lblTrangThaiHD;
        private System.Windows.Forms.ComboBox cboDiaChi;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.ComboBox cboKH;
        private System.Windows.Forms.Label lblKH;
        private System.Windows.Forms.ComboBox cboPTTT;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private System.Windows.Forms.Label lblNgayLap;
        private System.Windows.Forms.TextBox txtMaDonHang;
        private System.Windows.Forms.Label lblMaDDH;
        private System.Windows.Forms.TextBox txtSoHD;
        private System.Windows.Forms.Label lblSoHD;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLocTT;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView gvInvoices;
        private System.Windows.Forms.Label lblCT;
        private System.Windows.Forms.DataGridView gvDetails;
        private System.Windows.Forms.Button btnHoanTatHD;
        private System.Windows.Forms.Button btnHuyHD;
        private System.Windows.Forms.Button btnInHD;
        private System.Windows.Forms.Button btnThoat;
    }
}
