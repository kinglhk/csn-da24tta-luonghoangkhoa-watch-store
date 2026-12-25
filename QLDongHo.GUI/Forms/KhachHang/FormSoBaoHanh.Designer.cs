namespace QLDongHo.GUI.Forms.KhachHang
{
    partial class FormSoBaoHanh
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
            this.btnXuLyBH = new System.Windows.Forms.Button();
            this.dtpHetHan = new System.Windows.Forms.DateTimePicker();
            this.lblHetHan = new System.Windows.Forms.Label();
            this.dtpKichHoat = new System.Windows.Forms.DateTimePicker();
            this.lblKichHoat = new System.Windows.Forms.Label();
            this.cboHoaDonDongHo = new System.Windows.Forms.ComboBox();
            this.lblHDDH = new System.Windows.Forms.Label();
            this.txtMaSBH = new System.Windows.Forms.TextBox();
            this.lblMaSBH = new System.Windows.Forms.Label();
            this.lblLoc = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.gvData = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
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
            this.lblTitle.Location = new System.Drawing.Point(400, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(730, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ SỔ BẢO HÀNH ĐỒNG HỒ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfo
            // 
            this.grpInfo.BackColor = System.Drawing.Color.White;
            this.grpInfo.Controls.Add(this.btnXuLyBH);
            this.grpInfo.Controls.Add(this.dtpHetHan);
            this.grpInfo.Controls.Add(this.lblHetHan);
            this.grpInfo.Controls.Add(this.dtpKichHoat);
            this.grpInfo.Controls.Add(this.lblKichHoat);
            this.grpInfo.Controls.Add(this.cboHoaDonDongHo);
            this.grpInfo.Controls.Add(this.lblHDDH);
            this.grpInfo.Controls.Add(this.txtMaSBH);
            this.grpInfo.Controls.Add(this.lblMaSBH);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInfo.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.grpInfo.Location = new System.Drawing.Point(16, 16);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(375, 455);
            this.grpInfo.TabIndex = 1;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Thông tin sổ bảo hành";
            // 
            // lblMaSBH
            // 
            this.lblMaSBH.AutoSize = true;
            this.lblMaSBH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaSBH.Location = new System.Drawing.Point(14, 41);
            this.lblMaSBH.Name = "lblMaSBH";
            this.lblMaSBH.Size = new System.Drawing.Size(107, 17);
            this.lblMaSBH.TabIndex = 0;
            this.lblMaSBH.Text = "Mã sổ bảo hành:";
            // 
            // txtMaSBH
            // 
            this.txtMaSBH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaSBH.Location = new System.Drawing.Point(140, 38);
            this.txtMaSBH.Name = "txtMaSBH";
            this.txtMaSBH.Size = new System.Drawing.Size(218, 24);
            this.txtMaSBH.TabIndex = 1;
            // 
            // lblHDDH
            // 
            this.lblHDDH.AutoSize = true;
            this.lblHDDH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHDDH.Location = new System.Drawing.Point(14, 86);
            this.lblHDDH.Name = "lblHDDH";
            this.lblHDDH.Size = new System.Drawing.Size(96, 17);
            this.lblHDDH.TabIndex = 2;
            this.lblHDDH.Text = "Hóa đơn - ĐH:";
            // 
            // cboHoaDonDongHo
            // 
            this.cboHoaDonDongHo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHoaDonDongHo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboHoaDonDongHo.Location = new System.Drawing.Point(140, 83);
            this.cboHoaDonDongHo.Name = "cboHoaDonDongHo";
            this.cboHoaDonDongHo.Size = new System.Drawing.Size(218, 25);
            this.cboHoaDonDongHo.TabIndex = 3;
            this.cboHoaDonDongHo.SelectedIndexChanged += new System.EventHandler(this.CboHoaDonDongHo_SelectedIndexChanged);
            // 
            // lblKichHoat
            // 
            this.lblKichHoat.AutoSize = true;
            this.lblKichHoat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKichHoat.Location = new System.Drawing.Point(14, 131);
            this.lblKichHoat.Name = "lblKichHoat";
            this.lblKichHoat.Size = new System.Drawing.Size(102, 17);
            this.lblKichHoat.TabIndex = 4;
            this.lblKichHoat.Text = "Ngày kích hoạt:";
            // 
            // dtpKichHoat
            // 
            this.dtpKichHoat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpKichHoat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpKichHoat.Location = new System.Drawing.Point(140, 128);
            this.dtpKichHoat.Name = "dtpKichHoat";
            this.dtpKichHoat.Size = new System.Drawing.Size(218, 24);
            this.dtpKichHoat.TabIndex = 5;
            this.dtpKichHoat.ValueChanged += new System.EventHandler(this.DtpKichHoat_ValueChanged);
            // 
            // lblHetHan
            // 
            this.lblHetHan.AutoSize = true;
            this.lblHetHan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHetHan.Location = new System.Drawing.Point(14, 176);
            this.lblHetHan.Name = "lblHetHan";
            this.lblHetHan.Size = new System.Drawing.Size(92, 17);
            this.lblHetHan.TabIndex = 6;
            this.lblHetHan.Text = "Ngày hết hạn:";
            // 
            // dtpHetHan
            // 
            this.dtpHetHan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpHetHan.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHetHan.Location = new System.Drawing.Point(140, 173);
            this.dtpHetHan.Name = "dtpHetHan";
            this.dtpHetHan.Size = new System.Drawing.Size(218, 24);
            this.dtpHetHan.TabIndex = 7;
            // 
            // btnXuLyBH
            // 
            this.btnXuLyBH.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnXuLyBH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuLyBH.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXuLyBH.ForeColor = System.Drawing.Color.White;
            this.btnXuLyBH.Location = new System.Drawing.Point(14, 231);
            this.btnXuLyBH.Name = "btnXuLyBH";
            this.btnXuLyBH.Size = new System.Drawing.Size(344, 40);
            this.btnXuLyBH.TabIndex = 8;
            this.btnXuLyBH.Text = "Tiếp nhận / Xử lý bảo hành cho sổ này";
            this.btnXuLyBH.UseVisualStyleBackColor = false;
            this.btnXuLyBH.Click += new System.EventHandler(this.BtnXuLyBH_Click);
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
            this.lblLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLoc.Location = new System.Drawing.Point(405, 62);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(78, 17);
            this.lblLoc.TabIndex = 2;
            this.lblLoc.Text = "Trạng thái:";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Items.AddRange(new object[] {
            "Tất cả",
            "Còn hạn",
            "Hết hạn"});
            this.cboLocTrangThai.Location = new System.Drawing.Point(490, 59);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(135, 25);
            this.cboLocTrangThai.TabIndex = 3;
            this.cboLocTrangThai.SelectedIndexChanged += new System.EventHandler(this.CboLocTrangThai_SelectedIndexChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(635, 62);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(34, 17);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Tìm:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(675, 59);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(345, 24);
            this.txtSearch.TabIndex = 5;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(1030, 57);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(96, 30);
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
            this.gvData.Location = new System.Drawing.Point(405, 98);
            this.gvData.Name = "gvData";
            this.gvData.ReadOnly = true;
            this.gvData.RowHeadersVisible = false;
            this.gvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvData.Size = new System.Drawing.Size(721, 373);
            this.gvData.TabIndex = 7;
            this.gvData.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvData_CellClick);
            this.gvData.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.GvData_CellFormatting);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(16, 485);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(125, 38);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Kích hoạt mới";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.BtnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(149, 485);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(125, 38);
            this.btnSua.TabIndex = 9;
            this.btnSua.Text = "Cập nhật hạn";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.BtnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(282, 485);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(95, 38);
            this.btnXoa.TabIndex = 10;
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
            this.btnLamMoi.Location = new System.Drawing.Point(385, 485);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(105, 38);
            this.btnLamMoi.TabIndex = 11;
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
            this.btnThoat.Location = new System.Drawing.Point(1016, 485);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 38);
            this.btnThoat.TabIndex = 12;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.BtnThoat_Click);
            // 
            // FormSoBaoHanh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1144, 541);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.gvData);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cboLocTrangThai);
            this.Controls.Add(this.lblLoc);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormSoBaoHanh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "2.3 Quản lý Sổ bảo hành Khách hàng";
            this.Load += new System.EventHandler(this.FormSoBaoHanh_Load);
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Button btnXuLyBH;
        private System.Windows.Forms.DateTimePicker dtpHetHan;
        private System.Windows.Forms.Label lblHetHan;
        private System.Windows.Forms.DateTimePicker dtpKichHoat;
        private System.Windows.Forms.Label lblKichHoat;
        private System.Windows.Forms.ComboBox cboHoaDonDongHo;
        private System.Windows.Forms.Label lblHDDH;
        private System.Windows.Forms.TextBox txtMaSBH;
        private System.Windows.Forms.Label lblMaSBH;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView gvData;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThoat;
    }
}
