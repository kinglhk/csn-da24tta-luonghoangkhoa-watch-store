namespace QLDongHo.GUI.Forms.KhachHang
{
    partial class FormDiaChiGiaoHang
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
            this.chkMacDinh = new System.Windows.Forms.CheckBox();
            this.txtTinhThanh = new System.Windows.Forms.TextBox();
            this.lblTinhThanh = new System.Windows.Forms.Label();
            this.txtPhuongXa = new System.Windows.Forms.TextBox();
            this.lblPhuongXa = new System.Windows.Forms.Label();
            this.txtPhongSo = new System.Windows.Forms.TextBox();
            this.lblPhongSo = new System.Windows.Forms.Label();
            this.txtKhuToaNha = new System.Windows.Forms.TextBox();
            this.lblKhuToaNha = new System.Windows.Forms.Label();
            this.txtDiaDiem = new System.Windows.Forms.TextBox();
            this.lblDiaDiem = new System.Windows.Forms.Label();
            this.txtSdtNhan = new System.Windows.Forms.TextBox();
            this.lblSdtNhan = new System.Windows.Forms.Label();
            this.txtNguoiNhan = new System.Windows.Forms.TextBox();
            this.lblNguoiNhan = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.lblLoc = new System.Windows.Forms.Label();
            this.cboLocKH = new System.Windows.Forms.ComboBox();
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
            this.lblTitle.Location = new System.Drawing.Point(420, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(740, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ SỔ ĐỊA CHỈ GIAO HÀNG (KHÁCH HÀNG)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfo
            // 
            this.grpInfo.BackColor = System.Drawing.Color.White;
            this.grpInfo.Controls.Add(this.chkMacDinh);
            this.grpInfo.Controls.Add(this.txtTinhThanh);
            this.grpInfo.Controls.Add(this.lblTinhThanh);
            this.grpInfo.Controls.Add(this.txtPhuongXa);
            this.grpInfo.Controls.Add(this.lblPhuongXa);
            this.grpInfo.Controls.Add(this.txtPhongSo);
            this.grpInfo.Controls.Add(this.lblPhongSo);
            this.grpInfo.Controls.Add(this.txtKhuToaNha);
            this.grpInfo.Controls.Add(this.lblKhuToaNha);
            this.grpInfo.Controls.Add(this.txtDiaDiem);
            this.grpInfo.Controls.Add(this.lblDiaDiem);
            this.grpInfo.Controls.Add(this.txtSdtNhan);
            this.grpInfo.Controls.Add(this.lblSdtNhan);
            this.grpInfo.Controls.Add(this.txtNguoiNhan);
            this.grpInfo.Controls.Add(this.lblNguoiNhan);
            this.grpInfo.Controls.Add(this.cboKhachHang);
            this.grpInfo.Controls.Add(this.lblKhachHang);
            this.grpInfo.Controls.Add(this.txtMa);
            this.grpInfo.Controls.Add(this.lblMa);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInfo.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.grpInfo.Location = new System.Drawing.Point(16, 16);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(395, 500);
            this.grpInfo.TabIndex = 1;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Thông tin địa chỉ giao hàng";
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMa.Location = new System.Drawing.Point(14, 33);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(78, 17);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Mã địa chỉ:";
            // 
            // txtMa
            // 
            this.txtMa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMa.Location = new System.Drawing.Point(140, 30);
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(238, 24);
            this.txtMa.TabIndex = 1;
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKhachHang.Location = new System.Drawing.Point(14, 71);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(83, 17);
            this.lblKhachHang.TabIndex = 2;
            this.lblKhachHang.Text = "Khách hàng:";
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKhachHang.Location = new System.Drawing.Point(140, 68);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(238, 25);
            this.cboKhachHang.TabIndex = 3;
            // 
            // lblNguoiNhan
            // 
            this.lblNguoiNhan.AutoSize = true;
            this.lblNguoiNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNguoiNhan.Location = new System.Drawing.Point(14, 109);
            this.lblNguoiNhan.Name = "lblNguoiNhan";
            this.lblNguoiNhan.Size = new System.Drawing.Size(81, 17);
            this.lblNguoiNhan.TabIndex = 4;
            this.lblNguoiNhan.Text = "Người nhận:";
            // 
            // txtNguoiNhan
            // 
            this.txtNguoiNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNguoiNhan.Location = new System.Drawing.Point(140, 106);
            this.txtNguoiNhan.Name = "txtNguoiNhan";
            this.txtNguoiNhan.Size = new System.Drawing.Size(238, 24);
            this.txtNguoiNhan.TabIndex = 5;
            // 
            // lblSdtNhan
            // 
            this.lblSdtNhan.AutoSize = true;
            this.lblSdtNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSdtNhan.Location = new System.Drawing.Point(14, 147);
            this.lblSdtNhan.Name = "lblSdtNhan";
            this.lblSdtNhan.Size = new System.Drawing.Size(102, 17);
            this.lblSdtNhan.TabIndex = 6;
            this.lblSdtNhan.Text = "SĐT nhận hàng:";
            // 
            // txtSdtNhan
            // 
            this.txtSdtNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSdtNhan.Location = new System.Drawing.Point(140, 144);
            this.txtSdtNhan.Name = "txtSdtNhan";
            this.txtSdtNhan.Size = new System.Drawing.Size(238, 24);
            this.txtSdtNhan.TabIndex = 7;
            // 
            // lblDiaDiem
            // 
            this.lblDiaDiem.AutoSize = true;
            this.lblDiaDiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDiaDiem.Location = new System.Drawing.Point(14, 185);
            this.lblDiaDiem.Name = "lblDiaDiem";
            this.lblDiaDiem.Size = new System.Drawing.Size(122, 17);
            this.lblDiaDiem.TabIndex = 8;
            this.lblDiaDiem.Text = "Địa điểm / Số nhà:";
            // 
            // txtDiaDiem
            // 
            this.txtDiaDiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDiaDiem.Location = new System.Drawing.Point(140, 182);
            this.txtDiaDiem.Name = "txtDiaDiem";
            this.txtDiaDiem.Size = new System.Drawing.Size(238, 24);
            this.txtDiaDiem.TabIndex = 9;
            // 
            // lblKhuToaNha
            // 
            this.lblKhuToaNha.AutoSize = true;
            this.lblKhuToaNha.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKhuToaNha.Location = new System.Drawing.Point(14, 223);
            this.lblKhuToaNha.Name = "lblKhuToaNha";
            this.lblKhuToaNha.Size = new System.Drawing.Size(92, 17);
            this.lblKhuToaNha.TabIndex = 10;
            this.lblKhuToaNha.Text = "Khu / Tòa nhà:";
            // 
            // txtKhuToaNha
            // 
            this.txtKhuToaNha.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtKhuToaNha.Location = new System.Drawing.Point(140, 220);
            this.txtKhuToaNha.Name = "txtKhuToaNha";
            this.txtKhuToaNha.Size = new System.Drawing.Size(238, 24);
            this.txtKhuToaNha.TabIndex = 11;
            // 
            // lblPhongSo
            // 
            this.lblPhongSo.AutoSize = true;
            this.lblPhongSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhongSo.Location = new System.Drawing.Point(14, 261);
            this.lblPhongSo.Name = "lblPhongSo";
            this.lblPhongSo.Size = new System.Drawing.Size(111, 17);
            this.lblPhongSo.TabIndex = 12;
            this.lblPhongSo.Text = "Phòng / Số phòng:";
            // 
            // txtPhongSo
            // 
            this.txtPhongSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhongSo.Location = new System.Drawing.Point(140, 258);
            this.txtPhongSo.Name = "txtPhongSo";
            this.txtPhongSo.Size = new System.Drawing.Size(238, 24);
            this.txtPhongSo.TabIndex = 13;
            // 
            // lblPhuongXa
            // 
            this.lblPhuongXa.AutoSize = true;
            this.lblPhuongXa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuongXa.Location = new System.Drawing.Point(14, 299);
            this.lblPhuongXa.Name = "lblPhuongXa";
            this.lblPhuongXa.Size = new System.Drawing.Size(82, 17);
            this.lblPhuongXa.TabIndex = 14;
            this.lblPhuongXa.Text = "Phường / Xã:";
            // 
            // txtPhuongXa
            // 
            this.txtPhuongXa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhuongXa.Location = new System.Drawing.Point(140, 296);
            this.txtPhuongXa.Name = "txtPhuongXa";
            this.txtPhuongXa.Size = new System.Drawing.Size(238, 24);
            this.txtPhuongXa.TabIndex = 15;
            // 
            // lblTinhThanh
            // 
            this.lblTinhThanh.AutoSize = true;
            this.lblTinhThanh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTinhThanh.Location = new System.Drawing.Point(14, 337);
            this.lblTinhThanh.Name = "lblTinhThanh";
            this.lblTinhThanh.Size = new System.Drawing.Size(108, 17);
            this.lblTinhThanh.TabIndex = 16;
            this.lblTinhThanh.Text = "Tỉnh / Thành phố:";
            // 
            // txtTinhThanh
            // 
            this.txtTinhThanh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTinhThanh.Location = new System.Drawing.Point(140, 334);
            this.txtTinhThanh.Name = "txtTinhThanh";
            this.txtTinhThanh.Size = new System.Drawing.Size(238, 24);
            this.txtTinhThanh.TabIndex = 17;
            // 
            // chkMacDinh
            // 
            this.chkMacDinh.AutoSize = true;
            this.chkMacDinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkMacDinh.ForeColor = System.Drawing.Color.Black;
            this.chkMacDinh.Location = new System.Drawing.Point(140, 372);
            this.chkMacDinh.Name = "chkMacDinh";
            this.chkMacDinh.Size = new System.Drawing.Size(202, 21);
            this.chkMacDinh.TabIndex = 18;
            this.chkMacDinh.Text = "Đặt làm địa chỉ giao mặc định";
            this.chkMacDinh.UseVisualStyleBackColor = true;
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
            this.lblLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLoc.Location = new System.Drawing.Point(426, 62);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(55, 17);
            this.lblLoc.TabIndex = 2;
            this.lblLoc.Text = "Lọc KH:";
            // 
            // cboLocKH
            // 
            this.cboLocKH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocKH.Location = new System.Drawing.Point(485, 59);
            this.cboLocKH.Name = "cboLocKH";
            this.cboLocKH.Size = new System.Drawing.Size(195, 25);
            this.cboLocKH.TabIndex = 3;
            this.cboLocKH.SelectedIndexChanged += new System.EventHandler(this.CboLocKH_SelectedIndexChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(692, 62);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(34, 17);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Tìm:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(732, 59);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(328, 24);
            this.txtSearch.TabIndex = 5;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(1068, 57);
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
            this.gvData.Location = new System.Drawing.Point(426, 98);
            this.gvData.Name = "gvData";
            this.gvData.ReadOnly = true;
            this.gvData.RowHeadersVisible = false;
            this.gvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvData.Size = new System.Drawing.Size(738, 418);
            this.gvData.TabIndex = 7;
            this.gvData.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvData_CellClick);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(16, 528);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(105, 38);
            this.btnThem.TabIndex = 8;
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
            this.btnSua.Location = new System.Drawing.Point(129, 528);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(105, 38);
            this.btnSua.TabIndex = 9;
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
            this.btnXoa.Location = new System.Drawing.Point(242, 528);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(105, 38);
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
            this.btnLamMoi.Location = new System.Drawing.Point(355, 528);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(110, 38);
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
            this.btnThoat.Location = new System.Drawing.Point(1054, 528);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 38);
            this.btnThoat.TabIndex = 12;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.BtnThoat_Click);
            // 
            // FormDiaChiGiaoHang
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1184, 581);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.gvData);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cboLocKH);
            this.Controls.Add(this.lblLoc);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormDiaChiGiaoHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "2.2 Quản lý Sổ địa chỉ giao hàng";
            this.Load += new System.EventHandler(this.FormDiaChiGiaoHang_Load);
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.CheckBox chkMacDinh;
        private System.Windows.Forms.TextBox txtTinhThanh;
        private System.Windows.Forms.Label lblTinhThanh;
        private System.Windows.Forms.TextBox txtPhuongXa;
        private System.Windows.Forms.Label lblPhuongXa;
        private System.Windows.Forms.TextBox txtPhongSo;
        private System.Windows.Forms.Label lblPhongSo;
        private System.Windows.Forms.TextBox txtKhuToaNha;
        private System.Windows.Forms.Label lblKhuToaNha;
        private System.Windows.Forms.TextBox txtDiaDiem;
        private System.Windows.Forms.Label lblDiaDiem;
        private System.Windows.Forms.TextBox txtSdtNhan;
        private System.Windows.Forms.Label lblSdtNhan;
        private System.Windows.Forms.TextBox txtNguoiNhan;
        private System.Windows.Forms.Label lblNguoiNhan;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLocKH;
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
