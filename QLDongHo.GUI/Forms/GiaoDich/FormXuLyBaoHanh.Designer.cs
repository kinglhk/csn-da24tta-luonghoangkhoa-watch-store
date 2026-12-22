namespace QLDongHo.GUI.Forms.GiaoDich
{
    partial class FormXuLyBaoHanh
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
            this.cboNV = new System.Windows.Forms.ComboBox();
            this.lblNV = new System.Windows.Forms.Label();
            this.txtChiPhi = new System.Windows.Forms.TextBox();
            this.lblChiPhi = new System.Windows.Forms.Label();
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.txtYeuCau = new System.Windows.Forms.TextBox();
            this.lblYeuCau = new System.Windows.Forms.Label();
            this.dtpNgayTiepNhan = new System.Windows.Forms.DateTimePicker();
            this.lblNgayTN = new System.Windows.Forms.Label();
            this.lblTinhTrangSo = new System.Windows.Forms.Label();
            this.cboSoBaoHanh = new System.Windows.Forms.ComboBox();
            this.lblSBH = new System.Windows.Forms.Label();
            this.txtMaLuot = new System.Windows.Forms.TextBox();
            this.lblMaLuot = new System.Windows.Forms.Label();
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
            this.lblTitle.Location = new System.Drawing.Point(425, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(765, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "TIẾP NHẬN & XỬ LÝ YÊU CẦU BẢO HÀNH ĐỒNG HỒ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfo
            // 
            this.grpInfo.BackColor = System.Drawing.Color.White;
            this.grpInfo.Controls.Add(this.cboNV);
            this.grpInfo.Controls.Add(this.lblNV);
            this.grpInfo.Controls.Add(this.txtChiPhi);
            this.grpInfo.Controls.Add(this.lblChiPhi);
            this.grpInfo.Controls.Add(this.txtKetQua);
            this.grpInfo.Controls.Add(this.lblKetQua);
            this.grpInfo.Controls.Add(this.txtYeuCau);
            this.grpInfo.Controls.Add(this.lblYeuCau);
            this.grpInfo.Controls.Add(this.dtpNgayTiepNhan);
            this.grpInfo.Controls.Add(this.lblNgayTN);
            this.grpInfo.Controls.Add(this.lblTinhTrangSo);
            this.grpInfo.Controls.Add(this.cboSoBaoHanh);
            this.grpInfo.Controls.Add(this.lblSBH);
            this.grpInfo.Controls.Add(this.txtMaLuot);
            this.grpInfo.Controls.Add(this.lblMaLuot);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInfo.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.grpInfo.Location = new System.Drawing.Point(16, 16);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(400, 500);
            this.grpInfo.TabIndex = 1;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Phiếu tiếp nhận & xử lý bảo hành";
            // 
            // lblMaLuot
            // 
            this.lblMaLuot.AutoSize = true;
            this.lblMaLuot.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaLuot.Location = new System.Drawing.Point(14, 33);
            this.lblMaLuot.Name = "lblMaLuot";
            this.lblMaLuot.Size = new System.Drawing.Size(81, 17);
            this.lblMaLuot.TabIndex = 0;
            this.lblMaLuot.Text = "Mã lượt BH:";
            // 
            // txtMaLuot
            // 
            this.txtMaLuot.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaLuot.Location = new System.Drawing.Point(140, 30);
            this.txtMaLuot.Name = "txtMaLuot";
            this.txtMaLuot.Size = new System.Drawing.Size(242, 24);
            this.txtMaLuot.TabIndex = 1;
            // 
            // lblSBH
            // 
            this.lblSBH.AutoSize = true;
            this.lblSBH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSBH.Location = new System.Drawing.Point(14, 71);
            this.lblSBH.Name = "lblSBH";
            this.lblSBH.Size = new System.Drawing.Size(107, 17);
            this.lblSBH.TabIndex = 2;
            this.lblSBH.Text = "Mã sổ bảo hành:";
            // 
            // cboSoBaoHanh
            // 
            this.cboSoBaoHanh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoBaoHanh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSoBaoHanh.Location = new System.Drawing.Point(140, 68);
            this.cboSoBaoHanh.Name = "cboSoBaoHanh";
            this.cboSoBaoHanh.Size = new System.Drawing.Size(242, 25);
            this.cboSoBaoHanh.TabIndex = 3;
            this.cboSoBaoHanh.SelectedIndexChanged += new System.EventHandler(this.CboSoBaoHanh_SelectedIndexChanged);
            // 
            // lblTinhTrangSo
            // 
            this.lblTinhTrangSo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTinhTrangSo.Location = new System.Drawing.Point(140, 100);
            this.lblTinhTrangSo.Name = "lblTinhTrangSo";
            this.lblTinhTrangSo.Size = new System.Drawing.Size(242, 22);
            this.lblTinhTrangSo.TabIndex = 4;
            this.lblTinhTrangSo.Text = "Trạng thái sổ: ...";
            // 
            // lblNgayTN
            // 
            this.lblNgayTN.AutoSize = true;
            this.lblNgayTN.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgayTN.Location = new System.Drawing.Point(14, 133);
            this.lblNgayTN.Name = "lblNgayTN";
            this.lblNgayTN.Size = new System.Drawing.Size(104, 17);
            this.lblNgayTN.TabIndex = 5;
            this.lblNgayTN.Text = "Ngày tiếp nhận:";
            // 
            // dtpNgayTiepNhan
            // 
            this.dtpNgayTiepNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayTiepNhan.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayTiepNhan.Location = new System.Drawing.Point(140, 130);
            this.dtpNgayTiepNhan.Name = "dtpNgayTiepNhan";
            this.dtpNgayTiepNhan.Size = new System.Drawing.Size(242, 24);
            this.dtpNgayTiepNhan.TabIndex = 6;
            // 
            // lblYeuCau
            // 
            this.lblYeuCau.AutoSize = true;
            this.lblYeuCau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblYeuCau.Location = new System.Drawing.Point(14, 171);
            this.lblYeuCau.Name = "lblYeuCau";
            this.lblYeuCau.Size = new System.Drawing.Size(113, 17);
            this.lblYeuCau.TabIndex = 7;
            this.lblYeuCau.Text = "Yêu cầu / Lỗi KH:";
            // 
            // txtYeuCau
            // 
            this.txtYeuCau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtYeuCau.Location = new System.Drawing.Point(140, 168);
            this.txtYeuCau.Multiline = true;
            this.txtYeuCau.Name = "txtYeuCau";
            this.txtYeuCau.Size = new System.Drawing.Size(242, 76);
            this.txtYeuCau.TabIndex = 8;
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKetQua.Location = new System.Drawing.Point(14, 255);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(94, 17);
            this.lblKetQua.TabIndex = 9;
            this.lblKetQua.Text = "Kết quả xử lý:";
            // 
            // txtKetQua
            // 
            this.txtKetQua.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtKetQua.Location = new System.Drawing.Point(140, 252);
            this.txtKetQua.Multiline = true;
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.Size = new System.Drawing.Size(242, 76);
            this.txtKetQua.TabIndex = 10;
            // 
            // lblChiPhi
            // 
            this.lblChiPhi.AutoSize = true;
            this.lblChiPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChiPhi.Location = new System.Drawing.Point(14, 339);
            this.lblChiPhi.Name = "lblChiPhi";
            this.lblChiPhi.Size = new System.Drawing.Size(112, 17);
            this.lblChiPhi.TabIndex = 11;
            this.lblChiPhi.Text = "Chi phí phát sinh:";
            // 
            // txtChiPhi
            // 
            this.txtChiPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtChiPhi.Location = new System.Drawing.Point(140, 336);
            this.txtChiPhi.Name = "txtChiPhi";
            this.txtChiPhi.Size = new System.Drawing.Size(242, 24);
            this.txtChiPhi.TabIndex = 12;
            this.txtChiPhi.Text = "0";
            // 
            // lblNV
            // 
            this.lblNV.AutoSize = true;
            this.lblNV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNV.Location = new System.Drawing.Point(14, 377);
            this.lblNV.Name = "lblNV";
            this.lblNV.Size = new System.Drawing.Size(91, 17);
            this.lblNV.TabIndex = 13;
            this.lblNV.Text = "Kỹ thuật viên:";
            // 
            // cboNV
            // 
            this.cboNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNV.Location = new System.Drawing.Point(140, 374);
            this.cboNV.Name = "cboNV";
            this.cboNV.Size = new System.Drawing.Size(242, 25);
            this.cboNV.TabIndex = 14;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(430, 62);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(67, 17);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Tìm kiếm:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(512, 59);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(562, 24);
            this.txtSearch.TabIndex = 3;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(1084, 57);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(100, 30);
            this.btnTim.TabIndex = 4;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.BtnTim_Click);
            // 
            // gvData
            // 
            this.gvData.AllowUserToAddRows = false;
            this.gvData.AllowUserToDeleteRows = false;
            this.gvData.BackgroundColor = System.Drawing.Color.White;
            this.gvData.Location = new System.Drawing.Point(430, 98);
            this.gvData.Name = "gvData";
            this.gvData.ReadOnly = true;
            this.gvData.RowHeadersVisible = false;
            this.gvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvData.Size = new System.Drawing.Size(754, 418);
            this.gvData.TabIndex = 5;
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
            this.btnThem.Size = new System.Drawing.Size(135, 38);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Tiếp nhận mới";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.BtnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(159, 528);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(135, 38);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Cập nhật xử lý";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.BtnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(302, 528);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(95, 38);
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
            this.btnLamMoi.Location = new System.Drawing.Point(405, 528);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(105, 38);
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
            this.btnThoat.Location = new System.Drawing.Point(1074, 528);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 38);
            this.btnThoat.TabIndex = 10;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.BtnThoat_Click);
            // 
            // FormXuLyBaoHanh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1204, 581);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.gvData);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormXuLyBaoHanh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "3.4 Tiếp nhận & Xử lý Bảo hành";
            this.Load += new System.EventHandler(this.FormXuLyBaoHanh_Load);
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.ComboBox cboNV;
        private System.Windows.Forms.Label lblNV;
        private System.Windows.Forms.TextBox txtChiPhi;
        private System.Windows.Forms.Label lblChiPhi;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.TextBox txtYeuCau;
        private System.Windows.Forms.Label lblYeuCau;
        private System.Windows.Forms.DateTimePicker dtpNgayTiepNhan;
        private System.Windows.Forms.Label lblNgayTN;
        private System.Windows.Forms.Label lblTinhTrangSo;
        private System.Windows.Forms.ComboBox cboSoBaoHanh;
        private System.Windows.Forms.Label lblSBH;
        private System.Windows.Forms.TextBox txtMaLuot;
        private System.Windows.Forms.Label lblMaLuot;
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
