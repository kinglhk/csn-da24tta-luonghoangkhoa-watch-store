namespace QLDongHo.GUI.Forms.BaoCao
{
    partial class FormBaoCaoKeToan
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
            this.btnPrintHtml = new System.Windows.Forms.Button();
            this.btnCsv = new System.Windows.Forms.Button();
            this.btnXem = new System.Windows.Forms.Button();
            this.cboQuy = new System.Windows.Forms.ComboBox();
            this.lblQuy = new System.Windows.Forms.Label();
            this.numNam = new System.Windows.Forms.NumericUpDown();
            this.lblNam = new System.Windows.Forms.Label();
            this.pnlSum1 = new System.Windows.Forms.Panel();
            this.lblHangHoa = new System.Windows.Forms.Label();
            this.lblSumCap1 = new System.Windows.Forms.Label();
            this.pnlStrip1 = new System.Windows.Forms.Panel();
            this.pnlSum2 = new System.Windows.Forms.Panel();
            this.lblVanChuyen = new System.Windows.Forms.Label();
            this.lblSumCap2 = new System.Windows.Forms.Label();
            this.pnlStrip2 = new System.Windows.Forms.Panel();
            this.pnlSum3 = new System.Windows.Forms.Panel();
            this.lblBaoHanh = new System.Windows.Forms.Label();
            this.lblSumCap3 = new System.Windows.Forms.Label();
            this.pnlStrip3 = new System.Windows.Forms.Panel();
            this.pnlSum4 = new System.Windows.Forms.Panel();
            this.lblTongKeToan = new System.Windows.Forms.Label();
            this.lblSumCap4 = new System.Windows.Forms.Label();
            this.pnlStrip4 = new System.Windows.Forms.Panel();
            this.gvData = new System.Windows.Forms.DataGridView();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            this.pnlSum1.SuspendLayout();
            this.pnlSum2.SuspendLayout();
            this.pnlSum3.SuspendLayout();
            this.pnlSum4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(14, 78, 78);
            this.lblTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1170, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "KẾT XUẤT BÁO CÁO DOANH THU KẾ TOÁN THEO QUÝ / NĂM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.btnPrintHtml);
            this.pnlFilter.Controls.Add(this.btnCsv);
            this.pnlFilter.Controls.Add(this.btnXem);
            this.pnlFilter.Controls.Add(this.cboQuy);
            this.pnlFilter.Controls.Add(this.lblQuy);
            this.pnlFilter.Controls.Add(this.numNam);
            this.pnlFilter.Controls.Add(this.lblNam);
            this.pnlFilter.Location = new System.Drawing.Point(16, 56);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1170, 50);
            this.pnlFilter.TabIndex = 1;
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = true;
            this.lblNam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNam.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.lblNam.Location = new System.Drawing.Point(16, 15);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(102, 17);
            this.lblNam.TabIndex = 0;
            this.lblNam.Text = "Năm tài chính:";
            // 
            // numNam
            // 
            this.numNam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.numNam.Location = new System.Drawing.Point(125, 12);
            this.numNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.numNam.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.numNam.Name = "numNam";
            this.numNam.Size = new System.Drawing.Size(85, 24);
            this.numNam.TabIndex = 1;
            this.numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // lblQuy
            // 
            this.lblQuy.AutoSize = true;
            this.lblQuy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQuy.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.lblQuy.Location = new System.Drawing.Point(230, 15);
            this.lblQuy.Name = "lblQuy";
            this.lblQuy.Size = new System.Drawing.Size(81, 17);
            this.lblQuy.TabIndex = 2;
            this.lblQuy.Text = "Kỳ báo cáo:";
            // 
            // cboQuy
            // 
            this.cboQuy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQuy.Items.AddRange(new object[] {
            "Cả năm",
            "Quý 1",
            "Quý 2",
            "Quý 3",
            "Quý 4"});
            this.cboQuy.Location = new System.Drawing.Point(318, 12);
            this.cboQuy.Name = "cboQuy";
            this.cboQuy.Size = new System.Drawing.Size(145, 25);
            this.cboQuy.TabIndex = 3;
            // 
            // btnXem
            // 
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(20, 108, 108);
            this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(485, 9);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(155, 32);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Tổng hợp số liệu";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.BtnXem_Click);
            // 
            // btnCsv
            // 
            this.btnCsv.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCsv.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCsv.ForeColor = System.Drawing.Color.White;
            this.btnCsv.Location = new System.Drawing.Point(650, 9);
            this.btnCsv.Name = "btnCsv";
            this.btnCsv.Size = new System.Drawing.Size(155, 32);
            this.btnCsv.TabIndex = 5;
            this.btnCsv.Text = "Xuất Excel (CSV)";
            this.btnCsv.UseVisualStyleBackColor = false;
            this.btnCsv.Click += new System.EventHandler(this.BtnCsv_Click);
            // 
            // btnPrintHtml
            // 
            this.btnPrintHtml.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnPrintHtml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintHtml.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPrintHtml.ForeColor = System.Drawing.Color.White;
            this.btnPrintHtml.Location = new System.Drawing.Point(815, 9);
            this.btnPrintHtml.Name = "btnPrintHtml";
            this.btnPrintHtml.Size = new System.Drawing.Size(175, 32);
            this.btnPrintHtml.TabIndex = 6;
            this.btnPrintHtml.Text = "In Báo cáo Kế toán";
            this.btnPrintHtml.UseVisualStyleBackColor = false;
            this.btnPrintHtml.Click += new System.EventHandler(this.BtnPrintHtml_Click);
            // 
            // pnlSum1
            // 
            this.pnlSum1.BackColor = System.Drawing.Color.White;
            this.pnlSum1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSum1.Controls.Add(this.lblHangHoa);
            this.pnlSum1.Controls.Add(this.lblSumCap1);
            this.pnlSum1.Controls.Add(this.pnlStrip1);
            this.pnlSum1.Location = new System.Drawing.Point(16, 118);
            this.pnlSum1.Name = "pnlSum1";
            this.pnlSum1.Size = new System.Drawing.Size(279, 74);
            this.pnlSum1.TabIndex = 2;
            // 
            // pnlStrip1
            // 
            this.pnlStrip1.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip1.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip1.Name = "pnlStrip1";
            this.pnlStrip1.Size = new System.Drawing.Size(6, 72);
            this.pnlStrip1.TabIndex = 0;
            // 
            // lblSumCap1
            // 
            this.lblSumCap1.AutoSize = true;
            this.lblSumCap1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSumCap1.ForeColor = System.Drawing.Color.DimGray;
            this.lblSumCap1.Location = new System.Drawing.Point(14, 10);
            this.lblSumCap1.Name = "lblSumCap1";
            this.lblSumCap1.Size = new System.Drawing.Size(145, 15);
            this.lblSumCap1.TabIndex = 1;
            this.lblSumCap1.Text = "DOANH THU HÀNG HÓA";
            // 
            // lblHangHoa
            // 
            this.lblHangHoa.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblHangHoa.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblHangHoa.Location = new System.Drawing.Point(14, 34);
            this.lblHangHoa.Name = "lblHangHoa";
            this.lblHangHoa.Size = new System.Drawing.Size(256, 30);
            this.lblHangHoa.TabIndex = 2;
            this.lblHangHoa.Text = "0 đ";
            // 
            // pnlSum2
            // 
            this.pnlSum2.BackColor = System.Drawing.Color.White;
            this.pnlSum2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSum2.Controls.Add(this.lblVanChuyen);
            this.pnlSum2.Controls.Add(this.lblSumCap2);
            this.pnlSum2.Controls.Add(this.pnlStrip2);
            this.pnlSum2.Location = new System.Drawing.Point(313, 118);
            this.pnlSum2.Name = "pnlSum2";
            this.pnlSum2.Size = new System.Drawing.Size(279, 74);
            this.pnlSum2.TabIndex = 3;
            // 
            // pnlStrip2
            // 
            this.pnlStrip2.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnlStrip2.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip2.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip2.Name = "pnlStrip2";
            this.pnlStrip2.Size = new System.Drawing.Size(6, 72);
            this.pnlStrip2.TabIndex = 0;
            // 
            // lblSumCap2
            // 
            this.lblSumCap2.AutoSize = true;
            this.lblSumCap2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSumCap2.ForeColor = System.Drawing.Color.DimGray;
            this.lblSumCap2.Location = new System.Drawing.Point(14, 10);
            this.lblSumCap2.Name = "lblSumCap2";
            this.lblSumCap2.Size = new System.Drawing.Size(111, 15);
            this.lblSumCap2.TabIndex = 1;
            this.lblSumCap2.Text = "PHÍ VẬN CHUYỂN";
            // 
            // lblVanChuyen
            // 
            this.lblVanChuyen.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblVanChuyen.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblVanChuyen.Location = new System.Drawing.Point(14, 34);
            this.lblVanChuyen.Name = "lblVanChuyen";
            this.lblVanChuyen.Size = new System.Drawing.Size(256, 30);
            this.lblVanChuyen.TabIndex = 2;
            this.lblVanChuyen.Text = "0 đ";
            // 
            // pnlSum3
            // 
            this.pnlSum3.BackColor = System.Drawing.Color.White;
            this.pnlSum3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSum3.Controls.Add(this.lblBaoHanh);
            this.pnlSum3.Controls.Add(this.lblSumCap3);
            this.pnlSum3.Controls.Add(this.pnlStrip3);
            this.pnlSum3.Location = new System.Drawing.Point(610, 118);
            this.pnlSum3.Name = "pnlSum3";
            this.pnlSum3.Size = new System.Drawing.Size(279, 74);
            this.pnlSum3.TabIndex = 4;
            // 
            // pnlStrip3
            // 
            this.pnlStrip3.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.pnlStrip3.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip3.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip3.Name = "pnlStrip3";
            this.pnlStrip3.Size = new System.Drawing.Size(6, 72);
            this.pnlStrip3.TabIndex = 0;
            // 
            // lblSumCap3
            // 
            this.lblSumCap3.AutoSize = true;
            this.lblSumCap3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSumCap3.ForeColor = System.Drawing.Color.DimGray;
            this.lblSumCap3.Location = new System.Drawing.Point(14, 10);
            this.lblSumCap3.Name = "lblSumCap3";
            this.lblSumCap3.Size = new System.Drawing.Size(121, 15);
            this.lblSumCap3.TabIndex = 1;
            this.lblSumCap3.Text = "THU PHÍ BẢO HÀNH";
            // 
            // lblBaoHanh
            // 
            this.lblBaoHanh.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblBaoHanh.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.lblBaoHanh.Location = new System.Drawing.Point(14, 34);
            this.lblBaoHanh.Name = "lblBaoHanh";
            this.lblBaoHanh.Size = new System.Drawing.Size(256, 30);
            this.lblBaoHanh.TabIndex = 2;
            this.lblBaoHanh.Text = "0 đ";
            // 
            // pnlSum4
            // 
            this.pnlSum4.BackColor = System.Drawing.Color.White;
            this.pnlSum4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSum4.Controls.Add(this.lblTongKeToan);
            this.pnlSum4.Controls.Add(this.lblSumCap4);
            this.pnlSum4.Controls.Add(this.pnlStrip4);
            this.pnlSum4.Location = new System.Drawing.Point(907, 118);
            this.pnlSum4.Name = "pnlSum4";
            this.pnlSum4.Size = new System.Drawing.Size(279, 74);
            this.pnlSum4.TabIndex = 5;
            // 
            // pnlStrip4
            // 
            this.pnlStrip4.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.pnlStrip4.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStrip4.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip4.Name = "pnlStrip4";
            this.pnlStrip4.Size = new System.Drawing.Size(6, 72);
            this.pnlStrip4.TabIndex = 0;
            // 
            // lblSumCap4
            // 
            this.lblSumCap4.AutoSize = true;
            this.lblSumCap4.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSumCap4.ForeColor = System.Drawing.Color.DimGray;
            this.lblSumCap4.Location = new System.Drawing.Point(14, 10);
            this.lblSumCap4.Name = "lblSumCap4";
            this.lblSumCap4.Size = new System.Drawing.Size(134, 15);
            this.lblSumCap4.TabIndex = 1;
            this.lblSumCap4.Text = "TỔNG CỘNG KẾ TOÁN";
            // 
            // lblTongKeToan
            // 
            this.lblTongKeToan.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTongKeToan.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblTongKeToan.Location = new System.Drawing.Point(14, 34);
            this.lblTongKeToan.Name = "lblTongKeToan";
            this.lblTongKeToan.Size = new System.Drawing.Size(256, 30);
            this.lblTongKeToan.TabIndex = 2;
            this.lblTongKeToan.Text = "0 đ";
            // 
            // gvData
            // 
            this.gvData.AllowUserToAddRows = false;
            this.gvData.AllowUserToDeleteRows = false;
            this.gvData.BackgroundColor = System.Drawing.Color.White;
            this.gvData.Location = new System.Drawing.Point(16, 204);
            this.gvData.Name = "gvData";
            this.gvData.ReadOnly = true;
            this.gvData.RowHeadersVisible = false;
            this.gvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvData.Size = new System.Drawing.Size(1170, 368);
            this.gvData.TabIndex = 6;
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(1076, 582);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 36);
            this.btnThoat.TabIndex = 7;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.BtnThoat_Click);
            // 
            // FormBaoCaoKeToan
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(1204, 631);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.gvData);
            this.Controls.Add(this.pnlSum4);
            this.Controls.Add(this.pnlSum3);
            this.Controls.Add(this.pnlSum2);
            this.Controls.Add(this.pnlSum1);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormBaoCaoKeToan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "4.3 Kết xuất Báo cáo Kế toán (Quý / Năm)";
            this.Load += new System.EventHandler(this.FormBaoCaoKeToan_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            this.pnlSum1.ResumeLayout(false);
            this.pnlSum1.PerformLayout();
            this.pnlSum2.ResumeLayout(false);
            this.pnlSum2.PerformLayout();
            this.pnlSum3.ResumeLayout(false);
            this.pnlSum3.PerformLayout();
            this.pnlSum4.ResumeLayout(false);
            this.pnlSum4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvData)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Button btnPrintHtml;
        private System.Windows.Forms.Button btnCsv;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.ComboBox cboQuy;
        private System.Windows.Forms.Label lblQuy;
        private System.Windows.Forms.NumericUpDown numNam;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.Panel pnlSum1;
        private System.Windows.Forms.Label lblHangHoa;
        private System.Windows.Forms.Label lblSumCap1;
        private System.Windows.Forms.Panel pnlStrip1;
        private System.Windows.Forms.Panel pnlSum2;
        private System.Windows.Forms.Label lblVanChuyen;
        private System.Windows.Forms.Label lblSumCap2;
        private System.Windows.Forms.Panel pnlStrip2;
        private System.Windows.Forms.Panel pnlSum3;
        private System.Windows.Forms.Label lblBaoHanh;
        private System.Windows.Forms.Label lblSumCap3;
        private System.Windows.Forms.Panel pnlStrip3;
        private System.Windows.Forms.Panel pnlSum4;
        private System.Windows.Forms.Label lblTongKeToan;
        private System.Windows.Forms.Label lblSumCap4;
        private System.Windows.Forms.Panel pnlStrip4;
        private System.Windows.Forms.DataGridView gvData;
        private System.Windows.Forms.Button btnThoat;
    }
}
