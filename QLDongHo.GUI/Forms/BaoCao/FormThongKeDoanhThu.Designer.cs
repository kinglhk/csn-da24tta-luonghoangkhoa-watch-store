namespace QLDongHo.GUI.Forms.BaoCao
{
    partial class FormThongKeDoanhThu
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
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnXem = new System.Windows.Forms.Button();
            this.rdoTheoThang = new System.Windows.Forms.RadioButton();
            this.rdoTheoQuy = new System.Windows.Forms.RadioButton();
            this.numNam = new System.Windows.Forms.NumericUpDown();
            this.lblNam = new System.Windows.Forms.Label();
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblKpiCap1 = new System.Windows.Forms.Label();
            this.pnlStrip1 = new System.Windows.Forms.Panel();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblTongHoaDon = new System.Windows.Forms.Label();
            this.lblKpiCap2 = new System.Windows.Forms.Label();
            this.pnlStrip2 = new System.Windows.Forms.Panel();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblTongSanPham = new System.Windows.Forms.Label();
            this.lblKpiCap3 = new System.Windows.Forms.Label();
            this.pnlStrip3 = new System.Windows.Forms.Panel();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblPhiShip = new System.Windows.Forms.Label();
            this.lblKpiCap4 = new System.Windows.Forms.Label();
            this.pnlStrip4 = new System.Windows.Forms.Panel();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.gvData = new System.Windows.Forms.DataGridView();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(14, 78, 78);
            this.lblTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1110, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THỐNG KÊ DOANH THU BÁN HÀNG THEO QUÝ / NĂM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.btnXem);
            this.pnlFilter.Controls.Add(this.rdoTheoThang);
            this.pnlFilter.Controls.Add(this.rdoTheoQuy);
            this.pnlFilter.Controls.Add(this.numNam);
            this.pnlFilter.Controls.Add(this.lblNam);
            this.pnlFilter.Location = new System.Drawing.Point(16, 56);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1110, 48);
            this.pnlFilter.TabIndex = 1;
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = true;
            this.lblNam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNam.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.lblNam.Location = new System.Drawing.Point(16, 14);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(102, 17);
            this.lblNam.TabIndex = 0;
            this.lblNam.Text = "Năm thống kê:";
            // 
            // numNam
            // 
            this.numNam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.numNam.Location = new System.Drawing.Point(130, 11);
            this.numNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.numNam.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.numNam.Name = "numNam";
            this.numNam.Size = new System.Drawing.Size(85, 24);
            this.numNam.TabIndex = 1;
            this.numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // rdoTheoQuy
            // 
            this.rdoTheoQuy.AutoSize = true;
            this.rdoTheoQuy.Checked = true;
            this.rdoTheoQuy.Location = new System.Drawing.Point(240, 12);
            this.rdoTheoQuy.Name = "rdoTheoQuy";
            this.rdoTheoQuy.Size = new System.Drawing.Size(139, 21);
            this.rdoTheoQuy.TabIndex = 2;
            this.rdoTheoQuy.TabStop = true;
            this.rdoTheoQuy.Text = "Theo Quý (Q1 - Q4)";
            this.rdoTheoQuy.UseVisualStyleBackColor = true;
            this.rdoTheoQuy.CheckedChanged += new System.EventHandler(this.RdoMode_CheckedChanged);
            // 
            // rdoTheoThang
            // 
            this.rdoTheoThang.AutoSize = true;
            this.rdoTheoThang.Location = new System.Drawing.Point(400, 12);
            this.rdoTheoThang.Name = "rdoTheoThang";
            this.rdoTheoThang.Size = new System.Drawing.Size(142, 21);
            this.rdoTheoThang.TabIndex = 3;
            this.rdoTheoThang.Text = "Theo Tháng (1 - 12)";
            this.rdoTheoThang.UseVisualStyleBackColor = true;
            this.rdoTheoThang.CheckedChanged += new System.EventHandler(this.RdoMode_CheckedChanged);
            // 
            // btnXem
            // 
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(580, 8);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(140, 31);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem Thống Kê";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.BtnXem_Click);
            // 
            // pnlKpi1
            // 
            this.pnlKpi1.BackColor = System.Drawing.Color.White;
            this.pnlKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi1.Controls.Add(this.lblTongDoanhThu);
            this.pnlKpi1.Controls.Add(this.lblKpiCap1);
            this.pnlKpi1.Controls.Add(this.pnlStrip1);
            this.pnlKpi1.Location = new System.Drawing.Point(16, 116);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Size = new System.Drawing.Size(264, 76);
            this.pnlKpi1.TabIndex = 2;
            // 
            // pnlStrip1
            // 
            this.pnlStrip1.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.pnlStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip1.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip1.Name = "pnlStrip1";
            this.pnlStrip1.Size = new System.Drawing.Size(6, 74);
            this.pnlStrip1.TabIndex = 0;
            // 
            // lblKpiCap1
            // 
            this.lblKpiCap1.AutoSize = true;
            this.lblKpiCap1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiCap1.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiCap1.Location = new System.Drawing.Point(14, 10);
            this.lblKpiCap1.Name = "lblKpiCap1";
            this.lblKpiCap1.Size = new System.Drawing.Size(143, 15);
            this.lblKpiCap1.TabIndex = 1;
            this.lblKpiCap1.Text = "TỔNG DOANH THU NĂM";
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.lblTongDoanhThu.Location = new System.Drawing.Point(14, 34);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(242, 32);
            this.lblTongDoanhThu.TabIndex = 2;
            this.lblTongDoanhThu.Text = "0 đ";
            // 
            // pnlKpi2
            // 
            this.pnlKpi2.BackColor = System.Drawing.Color.White;
            this.pnlKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi2.Controls.Add(this.lblTongHoaDon);
            this.pnlKpi2.Controls.Add(this.lblKpiCap2);
            this.pnlKpi2.Controls.Add(this.pnlStrip2);
            this.pnlKpi2.Location = new System.Drawing.Point(298, 116);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Size = new System.Drawing.Size(264, 76);
            this.pnlKpi2.TabIndex = 3;
            // 
            // pnlStrip2
            // 
            this.pnlStrip2.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlStrip2.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip2.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip2.Name = "pnlStrip2";
            this.pnlStrip2.Size = new System.Drawing.Size(6, 74);
            this.pnlStrip2.TabIndex = 0;
            // 
            // lblKpiCap2
            // 
            this.lblKpiCap2.AutoSize = true;
            this.lblKpiCap2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiCap2.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiCap2.Location = new System.Drawing.Point(14, 10);
            this.lblKpiCap2.Name = "lblKpiCap2";
            this.lblKpiCap2.Size = new System.Drawing.Size(81, 15);
            this.lblKpiCap2.TabIndex = 1;
            this.lblKpiCap2.Text = "SỐ HÓA ĐƠN";
            // 
            // lblTongHoaDon
            // 
            this.lblTongHoaDon.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTongHoaDon.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTongHoaDon.Location = new System.Drawing.Point(14, 34);
            this.lblTongHoaDon.Name = "lblTongHoaDon";
            this.lblTongHoaDon.Size = new System.Drawing.Size(242, 32);
            this.lblTongHoaDon.TabIndex = 2;
            this.lblTongHoaDon.Text = "0";
            // 
            // pnlKpi3
            // 
            this.pnlKpi3.BackColor = System.Drawing.Color.White;
            this.pnlKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi3.Controls.Add(this.lblTongSanPham);
            this.pnlKpi3.Controls.Add(this.lblKpiCap3);
            this.pnlKpi3.Controls.Add(this.pnlStrip3);
            this.pnlKpi3.Location = new System.Drawing.Point(580, 116);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Size = new System.Drawing.Size(264, 76);
            this.pnlKpi3.TabIndex = 4;
            // 
            // pnlStrip3
            // 
            this.pnlStrip3.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.pnlStrip3.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip3.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip3.Name = "pnlStrip3";
            this.pnlStrip3.Size = new System.Drawing.Size(6, 74);
            this.pnlStrip3.TabIndex = 0;
            // 
            // lblKpiCap3
            // 
            this.lblKpiCap3.AutoSize = true;
            this.lblKpiCap3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiCap3.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiCap3.Location = new System.Drawing.Point(14, 10);
            this.lblKpiCap3.Name = "lblKpiCap3";
            this.lblKpiCap3.Size = new System.Drawing.Size(128, 15);
            this.lblKpiCap3.TabIndex = 1;
            this.lblKpiCap3.Text = "TỔNG ĐỒNG HỒ BÁN";
            // 
            // lblTongSanPham
            // 
            this.lblTongSanPham.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTongSanPham.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblTongSanPham.Location = new System.Drawing.Point(14, 34);
            this.lblTongSanPham.Name = "lblTongSanPham";
            this.lblTongSanPham.Size = new System.Drawing.Size(242, 32);
            this.lblTongSanPham.TabIndex = 2;
            this.lblTongSanPham.Text = "0 chiếc";
            // 
            // pnlKpi4
            // 
            this.pnlKpi4.BackColor = System.Drawing.Color.White;
            this.pnlKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi4.Controls.Add(this.lblPhiShip);
            this.pnlKpi4.Controls.Add(this.lblKpiCap4);
            this.pnlKpi4.Controls.Add(this.pnlStrip4);
            this.pnlKpi4.Location = new System.Drawing.Point(862, 116);
            this.pnlKpi4.Name = "pnlKpi4";
            this.pnlKpi4.Size = new System.Drawing.Size(264, 76);
            this.pnlKpi4.TabIndex = 5;
            // 
            // pnlStrip4
            // 
            this.pnlStrip4.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnlStrip4.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip4.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip4.Name = "pnlStrip4";
            this.pnlStrip4.Size = new System.Drawing.Size(6, 74);
            this.pnlStrip4.TabIndex = 0;
            // 
            // lblKpiCap4
            // 
            this.lblKpiCap4.AutoSize = true;
            this.lblKpiCap4.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiCap4.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiCap4.Location = new System.Drawing.Point(14, 10);
            this.lblKpiCap4.Name = "lblKpiCap4";
            this.lblKpiCap4.Size = new System.Drawing.Size(111, 15);
            this.lblKpiCap4.TabIndex = 1;
            this.lblKpiCap4.Text = "PHÍ VẬN CHUYỂN";
            // 
            // lblPhiShip
            // 
            this.lblPhiShip.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPhiShip.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblPhiShip.Location = new System.Drawing.Point(14, 34);
            this.lblPhiShip.Name = "lblPhiShip";
            this.lblPhiShip.Size = new System.Drawing.Size(242, 32);
            this.lblPhiShip.TabIndex = 2;
            this.lblPhiShip.Text = "0 đ";
            // 
            // pnlChart
            // 
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChart.Location = new System.Drawing.Point(16, 204);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(1110, 220);
            this.pnlChart.TabIndex = 6;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlChart_Paint);
            // 
            // gvData
            // 
            this.gvData.AllowUserToAddRows = false;
            this.gvData.AllowUserToDeleteRows = false;
            this.gvData.BackgroundColor = System.Drawing.Color.White;
            this.gvData.Location = new System.Drawing.Point(16, 434);
            this.gvData.Name = "gvData";
            this.gvData.ReadOnly = true;
            this.gvData.RowHeadersVisible = false;
            this.gvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvData.Size = new System.Drawing.Size(1110, 152);
            this.gvData.TabIndex = 7;
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(1016, 594);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 36);
            this.btnThoat.TabIndex = 8;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.BtnThoat_Click);
            // 
            // FormThongKeDoanhThu
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1144, 641);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.gvData);
            this.Controls.Add(this.pnlChart);
            this.Controls.Add(this.pnlKpi4);
            this.Controls.Add(this.pnlKpi3);
            this.Controls.Add(this.pnlKpi2);
            this.Controls.Add(this.pnlKpi1);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormThongKeDoanhThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "4.1 Thống kê Doanh thu (Quý / Năm)";
            this.Load += new System.EventHandler(this.FormThongKeDoanhThu_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            this.pnlKpi4.ResumeLayout(false);
            this.pnlKpi4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.RadioButton rdoTheoThang;
        private System.Windows.Forms.RadioButton rdoTheoQuy;
        private System.Windows.Forms.NumericUpDown numNam;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label lblKpiCap1;
        private System.Windows.Forms.Panel pnlStrip1;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblTongHoaDon;
        private System.Windows.Forms.Label lblKpiCap2;
        private System.Windows.Forms.Panel pnlStrip2;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblTongSanPham;
        private System.Windows.Forms.Label lblKpiCap3;
        private System.Windows.Forms.Panel pnlStrip3;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblPhiShip;
        private System.Windows.Forms.Label lblKpiCap4;
        private System.Windows.Forms.Panel pnlStrip4;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.DataGridView gvData;
        private System.Windows.Forms.Button btnThoat;
    }
}
