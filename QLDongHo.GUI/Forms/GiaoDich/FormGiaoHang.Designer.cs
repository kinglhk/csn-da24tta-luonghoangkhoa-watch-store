namespace QLDongHo.GUI.Forms.GiaoDich
{
    partial class FormGiaoHang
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
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.dtpNgayXong = new System.Windows.Forms.DateTimePicker();
            this.chkCoNgayXong = new System.Windows.Forms.CheckBox();
            this.dtpNgayGui = new System.Windows.Forms.DateTimePicker();
            this.chkCoNgayGui = new System.Windows.Forms.CheckBox();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.txtPhiShip = new System.Windows.Forms.TextBox();
            this.lblPhiShip = new System.Windows.Forms.Label();
            this.txtDonVi = new System.Windows.Forms.TextBox();
            this.lblDonVi = new System.Windows.Forms.Label();
            this.cboNVGiao = new System.Windows.Forms.ComboBox();
            this.lblNVGiao = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtSoHD = new System.Windows.Forms.TextBox();
            this.lblSoHD = new System.Windows.Forms.Label();
            this.txtMaPGH = new System.Windows.Forms.TextBox();
            this.lblMaPGH = new System.Windows.Forms.Label();
            this.lblLoc = new System.Windows.Forms.Label();
            this.cboLocTT = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.gvData = new System.Windows.Forms.DataGridView();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(14, 78, 78);
            this.lblTitle.Location = new System.Drawing.Point(420, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(770, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ĐIỀU PHỐI & CẬP NHẬT TRẠNG THÁI GIAO HÀNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfo
            // 
            this.grpInfo.BackColor = System.Drawing.Color.White;
            this.grpInfo.Controls.Add(this.txtGhiChu);
            this.grpInfo.Controls.Add(this.lblGhiChu);
            this.grpInfo.Controls.Add(this.dtpNgayXong);
            this.grpInfo.Controls.Add(this.chkCoNgayXong);
            this.grpInfo.Controls.Add(this.dtpNgayGui);
            this.grpInfo.Controls.Add(this.chkCoNgayGui);
            this.grpInfo.Controls.Add(this.cboTrangThai);
            this.grpInfo.Controls.Add(this.lblTrangThai);
            this.grpInfo.Controls.Add(this.txtPhiShip);
            this.grpInfo.Controls.Add(this.lblPhiShip);
            this.grpInfo.Controls.Add(this.txtDonVi);
            this.grpInfo.Controls.Add(this.lblDonVi);
            this.grpInfo.Controls.Add(this.cboNVGiao);
            this.grpInfo.Controls.Add(this.lblNVGiao);
            this.grpInfo.Controls.Add(this.txtDiaChi);
            this.grpInfo.Controls.Add(this.lblDiaChi);
            this.grpInfo.Controls.Add(this.txtSoHD);
            this.grpInfo.Controls.Add(this.lblSoHD);
            this.grpInfo.Controls.Add(this.txtMaPGH);
            this.grpInfo.Controls.Add(this.lblMaPGH);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInfo.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.grpInfo.Location = new System.Drawing.Point(16, 16);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(395, 505);
            this.grpInfo.TabIndex = 1;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Thông tin điều phối phiếu giao";
            // 
            // lblMaPGH
            // 
            this.lblMaPGH.AutoSize = true;
            this.lblMaPGH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaPGH.Location = new System.Drawing.Point(14, 33);
            this.lblMaPGH.Name = "lblMaPGH";
            this.lblMaPGH.Size = new System.Drawing.Size(96, 17);
            this.lblMaPGH.TabIndex = 0;
            this.lblMaPGH.Text = "Mã phiếu giao:";
            // 
            // txtMaPGH
            // 
            this.txtMaPGH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaPGH.Location = new System.Drawing.Point(140, 30);
            this.txtMaPGH.Name = "txtMaPGH";
            this.txtMaPGH.ReadOnly = true;
            this.txtMaPGH.Size = new System.Drawing.Size(238, 24);
            this.txtMaPGH.TabIndex = 1;
            // 
            // lblSoHD
            // 
            this.lblSoHD.AutoSize = true;
            this.lblSoHD.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSoHD.Location = new System.Drawing.Point(14, 71);
            this.lblSoHD.Name = "lblSoHD";
            this.lblSoHD.Size = new System.Drawing.Size(81, 17);
            this.lblSoHD.TabIndex = 2;
            this.lblSoHD.Text = "Số hóa đơn:";
            // 
            // txtSoHD
            // 
            this.txtSoHD.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSoHD.Location = new System.Drawing.Point(140, 68);
            this.txtSoHD.Name = "txtSoHD";
            this.txtSoHD.ReadOnly = true;
            this.txtSoHD.Size = new System.Drawing.Size(238, 24);
            this.txtSoHD.TabIndex = 3;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDiaChi.Location = new System.Drawing.Point(14, 109);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(85, 17);
            this.lblDiaChi.TabIndex = 4;
            this.lblDiaChi.Text = "Địa chỉ giao:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDiaChi.Location = new System.Drawing.Point(140, 106);
            this.txtDiaChi.Multiline = true;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.ReadOnly = true;
            this.txtDiaChi.Size = new System.Drawing.Size(238, 44);
            this.txtDiaChi.TabIndex = 5;
            // 
            // lblNVGiao
            // 
            this.lblNVGiao.AutoSize = true;
            this.lblNVGiao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNVGiao.Location = new System.Drawing.Point(14, 161);
            this.lblNVGiao.Name = "lblNVGiao";
            this.lblNVGiao.Size = new System.Drawing.Size(96, 17);
            this.lblNVGiao.TabIndex = 6;
            this.lblNVGiao.Text = "NV giao hàng:";
            // 
            // cboNVGiao
            // 
            this.cboNVGiao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNVGiao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNVGiao.Location = new System.Drawing.Point(140, 158);
            this.cboNVGiao.Name = "cboNVGiao";
            this.cboNVGiao.Size = new System.Drawing.Size(238, 25);
            this.cboNVGiao.TabIndex = 7;
            // 
            // lblDonVi
            // 
            this.lblDonVi.AutoSize = true;
            this.lblDonVi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDonVi.Location = new System.Drawing.Point(14, 199);
            this.lblDonVi.Name = "lblDonVi";
            this.lblDonVi.Size = new System.Drawing.Size(122, 17);
            this.lblDonVi.TabIndex = 8;
            this.lblDonVi.Text = "Đơn vị vận chuyển:";
            // 
            // txtDonVi
            // 
            this.txtDonVi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDonVi.Location = new System.Drawing.Point(140, 196);
            this.txtDonVi.Name = "txtDonVi";
            this.txtDonVi.Size = new System.Drawing.Size(238, 24);
            this.txtDonVi.TabIndex = 9;
            // 
            // lblPhiShip
            // 
            this.lblPhiShip.AutoSize = true;
            this.lblPhiShip.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhiShip.Location = new System.Drawing.Point(14, 237);
            this.lblPhiShip.Name = "lblPhiShip";
            this.lblPhiShip.Size = new System.Drawing.Size(107, 17);
            this.lblPhiShip.TabIndex = 10;
            this.lblPhiShip.Text = "Phí vận chuyển:";
            // 
            // txtPhiShip
            // 
            this.txtPhiShip.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhiShip.Location = new System.Drawing.Point(140, 234);
            this.txtPhiShip.Name = "txtPhiShip";
            this.txtPhiShip.Size = new System.Drawing.Size(238, 24);
            this.txtPhiShip.TabIndex = 11;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTrangThai.Location = new System.Drawing.Point(14, 275);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(104, 17);
            this.lblTrangThai.TabIndex = 12;
            this.lblTrangThai.Text = "Trạng thái giao:";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTrangThai.Items.AddRange(new object[] {
            "Chờ điều phối",
            "Đang giao",
            "Giao thành công",
            "Giao thất bại"});
            this.cboTrangThai.Location = new System.Drawing.Point(140, 272);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(238, 25);
            this.cboTrangThai.TabIndex = 13;
            // 
            // chkCoNgayGui
            // 
            this.chkCoNgayGui.AutoSize = true;
            this.chkCoNgayGui.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkCoNgayGui.Location = new System.Drawing.Point(14, 313);
            this.chkCoNgayGui.Name = "chkCoNgayGui";
            this.chkCoNgayGui.Size = new System.Drawing.Size(113, 21);
            this.chkCoNgayGui.TabIndex = 14;
            this.chkCoNgayGui.Text = "Ngày gửi giao:";
            this.chkCoNgayGui.UseVisualStyleBackColor = true;
            // 
            // dtpNgayGui
            // 
            this.dtpNgayGui.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayGui.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayGui.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayGui.Location = new System.Drawing.Point(140, 310);
            this.dtpNgayGui.Name = "dtpNgayGui";
            this.dtpNgayGui.Size = new System.Drawing.Size(238, 24);
            this.dtpNgayGui.TabIndex = 15;
            // 
            // chkCoNgayXong
            // 
            this.chkCoNgayXong.AutoSize = true;
            this.chkCoNgayXong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkCoNgayXong.Location = new System.Drawing.Point(14, 351);
            this.chkCoNgayXong.Name = "chkCoNgayXong";
            this.chkCoNgayXong.Size = new System.Drawing.Size(124, 21);
            this.chkCoNgayXong.TabIndex = 16;
            this.chkCoNgayXong.Text = "Ngày giao xong:";
            this.chkCoNgayXong.UseVisualStyleBackColor = true;
            // 
            // dtpNgayXong
            // 
            this.dtpNgayXong.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayXong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayXong.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayXong.Location = new System.Drawing.Point(140, 348);
            this.dtpNgayXong.Name = "dtpNgayXong";
            this.dtpNgayXong.Size = new System.Drawing.Size(238, 24);
            this.dtpNgayXong.TabIndex = 17;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGhiChu.Location = new System.Drawing.Point(14, 389);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(87, 17);
            this.lblGhiChu.TabIndex = 18;
            this.lblGhiChu.Text = "Ghi chú giao:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGhiChu.Location = new System.Drawing.Point(140, 386);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(238, 72);
            this.txtGhiChu.TabIndex = 19;
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
            this.lblLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLoc.Location = new System.Drawing.Point(425, 62);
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
            "Chờ điều phối",
            "Đang giao",
            "Giao thành công",
            "Giao thất bại"});
            this.cboLocTT.Location = new System.Drawing.Point(510, 59);
            this.cboLocTT.Name = "cboLocTT";
            this.cboLocTT.Size = new System.Drawing.Size(155, 25);
            this.cboLocTT.TabIndex = 3;
            this.cboLocTT.SelectedIndexChanged += new System.EventHandler(this.CboLocTT_SelectedIndexChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(678, 62);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(34, 17);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Tìm:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(718, 59);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(360, 24);
            this.txtSearch.TabIndex = 5;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(1086, 57);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(98, 30);
            this.btnTim.TabIndex = 6;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.BtnTim_Click);
            // 
            // gvData
            // 
            this.gvData.AllowUserToAddRows = false;
            this.gvData.AllowUserToDeleteRows = false;
            this.gvData.BackgroundColor = System.Drawing.Color.White;
            this.gvData.Location = new System.Drawing.Point(425, 98);
            this.gvData.Name = "gvData";
            this.gvData.ReadOnly = true;
            this.gvData.RowHeadersVisible = false;
            this.gvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvData.Size = new System.Drawing.Size(759, 423);
            this.gvData.TabIndex = 7;
            this.gvData.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvData_CellClick);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnCapNhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCapNhat.ForeColor = System.Drawing.Color.White;
            this.btnCapNhat.Location = new System.Drawing.Point(16, 532);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(265, 38);
            this.btnCapNhat.TabIndex = 8;
            this.btnCapNhat.Text = "Cập nhật Điều phối / Giao hàng";
            this.btnCapNhat.UseVisualStyleBackColor = false;
            this.btnCapNhat.Click += new System.EventHandler(this.BtnCapNhat_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(254, 249, 195);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.btnLamMoi.Location = new System.Drawing.Point(290, 532);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(121, 38);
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
            this.btnThoat.Location = new System.Drawing.Point(1074, 532);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 38);
            this.btnThoat.TabIndex = 10;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.BtnThoat_Click);
            // 
            // FormGiaoHang
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1204, 581);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.gvData);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cboLocTT);
            this.Controls.Add(this.lblLoc);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormGiaoHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "3.3 Điều phối & Cập nhật Giao hàng";
            this.Load += new System.EventHandler(this.FormGiaoHang_Load);
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.DateTimePicker dtpNgayXong;
        private System.Windows.Forms.CheckBox chkCoNgayXong;
        private System.Windows.Forms.DateTimePicker dtpNgayGui;
        private System.Windows.Forms.CheckBox chkCoNgayGui;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.TextBox txtPhiShip;
        private System.Windows.Forms.Label lblPhiShip;
        private System.Windows.Forms.TextBox txtDonVi;
        private System.Windows.Forms.Label lblDonVi;
        private System.Windows.Forms.ComboBox cboNVGiao;
        private System.Windows.Forms.Label lblNVGiao;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtSoHD;
        private System.Windows.Forms.Label lblSoHD;
        private System.Windows.Forms.TextBox txtMaPGH;
        private System.Windows.Forms.Label lblMaPGH;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLocTT;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView gvData;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThoat;
    }
}
