using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLDongHo.BUS;

namespace QLDongHo.GUI.Forms.BaoCao
{
    public partial class FormThongKeDoanhThu : Form
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();
        private DataTable _currentData;

        public FormThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void FormThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            LoadStats();
        }

        private void RdoMode_CheckedChanged(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            var rb = sender as RadioButton;
            if (rb != null && rb.Checked) LoadStats();
        }

        private void BtnXem_Click(object sender, EventArgs e) { LoadStats(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void LoadStats()
        {
            try
            {
                int nam = (int)numNam.Value;
                bool byQuarter = rdoTheoQuy.Checked;
                _currentData = byQuarter ? _bus.GetDoanhThuTheoQuy(nam) : _bus.GetDoanhThuTheoThang(nam);
                gvData.DataSource = _currentData;

                decimal tongDT = 0, tongShip = 0;
                int tongHD = 0, tongSP = 0;
                string revCol = byQuarter ? "DoanhThuBanHang" : "DoanhThu";

                foreach (DataRow r in _currentData.Rows)
                {
                    tongDT += Convert.ToDecimal(r[revCol]);
                    tongHD += Convert.ToInt32(r["SoHoaDon"]);
                    tongSP += Convert.ToInt32(r["TongSanPhamBan"]);
                    if (byQuarter && _currentData.Columns.Contains("TongPhiVanChuyen"))
                        tongShip += Convert.ToDecimal(r["TongPhiVanChuyen"]);
                }

                lblTongDoanhThu.Text = tongDT.ToString("N0") + " đ";
                lblTongHoaDon.Text = tongHD.ToString("N0");
                lblTongSanPham.Text = tongSP.ToString("N0") + " chiếc";
                lblPhiShip.Text = byQuarter ? (tongShip.ToString("N0") + " đ") : "(Xem theo Quý)";

                if (byQuarter)
                {
                    UIHelper.RenameColumn(gvData, "Quy", "Quý", false);
                    UIHelper.RenameColumn(gvData, "TenQuy", "Kỳ báo cáo");
                    UIHelper.RenameColumn(gvData, "SoHoaDon", "Số hóa đơn");
                    UIHelper.RenameColumn(gvData, "TongSanPhamBan", "Số lượng bán");
                    UIHelper.RenameColumn(gvData, "DoanhThuBanHang", "Doanh thu bán hàng");
                    UIHelper.RenameColumn(gvData, "TongPhiVanChuyen", "Phí vận chuyển");
                    UIHelper.FormatMoneyColumn(gvData, "DoanhThuBanHang");
                    UIHelper.FormatMoneyColumn(gvData, "TongPhiVanChuyen");
                }
                else
                {
                    UIHelper.RenameColumn(gvData, "Thang", "Tháng", false);
                    UIHelper.RenameColumn(gvData, "TenThang", "Tháng");
                    UIHelper.RenameColumn(gvData, "SoHoaDon", "Số hóa đơn");
                    UIHelper.RenameColumn(gvData, "TongSanPhamBan", "Số lượng bán");
                    UIHelper.RenameColumn(gvData, "DoanhThu", "Doanh thu");
                    UIHelper.FormatMoneyColumn(gvData, "DoanhThu");
                }

                pnlChart.Invalidate();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void PnlChart_Paint(object sender, PaintEventArgs e)
        {
            if (_currentData == null || _currentData.Rows.Count == 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            bool byQuarter = rdoTheoQuy.Checked;
            string labelCol = byQuarter ? "TenQuy" : "TenThang";
            string valCol = byQuarter ? "DoanhThuBanHang" : "DoanhThu";

            decimal maxVal = 1;
            foreach (DataRow r in _currentData.Rows)
            {
                decimal v = Convert.ToDecimal(r[valCol]);
                if (v > maxVal) maxVal = v;
            }

            int padLeft = 40, padRight = 30, padTop = 30, padBottom = 34;
            int chartW = pnlChart.Width - padLeft - padRight;
            int chartH = pnlChart.Height - padTop - padBottom;
            int n = _currentData.Rows.Count;
            int slotW = chartW / Math.Max(1, n);
            int barW = Math.Min(64, Math.Max(22, slotW - 18));

            using (var axisPen = new Pen(Color.LightGray, 1))
                g.DrawLine(axisPen, padLeft, padTop + chartH, padLeft + chartW, padTop + chartH);

            using (var barBrush = new SolidBrush(UIHelper.PrimaryColor))
            using (var labelFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (var valFont = new Font("Segoe UI", 8F, FontStyle.Regular))
            using (var textBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
            {
                for (int i = 0; i < n; i++)
                {
                    DataRow r = _currentData.Rows[i];
                    decimal val = Convert.ToDecimal(r[valCol]);
                    int barH = (int)Math.Round((double)(val / maxVal) * chartH);
                    int x = padLeft + i * slotW + (slotW - barW) / 2;
                    int y = padTop + chartH - barH;

                    if (barH > 0)
                        g.FillRectangle(barBrush, x, y, barW, barH);

                    string lbl = r[labelCol].ToString();
                    SizeF lblSz = g.MeasureString(lbl, labelFont);
                    g.DrawString(lbl, labelFont, textBrush, x + (barW - lblSz.Width) / 2, padTop + chartH + 6);

                    string valText = val >= 1000000 ? (val / 1000000M).ToString("0.#") + "tr" : val.ToString("N0");
                    SizeF valSz = g.MeasureString(valText, valFont);
                    g.DrawString(valText, valFont, textBrush, x + (barW - valSz.Width) / 2, Math.Max(4, y - 16));
                }
            }
        }
    }
}
