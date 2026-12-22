using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLDongHo.BUS;

namespace QLDongHo.GUI.Forms.BaoCao
{
    public partial class FormThongKeSanPham : Form
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();
        private DataTable _currentData;

        public FormThongKeSanPham()
        {
            InitializeComponent();
        }

        private void FormThongKeSanPham_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            cboQuy.SelectedIndex = 0;
            LoadStats();
        }

        private void BtnXem_Click(object sender, EventArgs e) { LoadStats(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (_currentData != null)
                UIHelper.ExportDataTableToCsv(_currentData, "ThongKe_SanPhamBanChay.csv");
        }

        private void LoadStats()
        {
            try
            {
                int nam = (int)numNam.Value;
                int? quy = cboQuy.SelectedIndex <= 0 ? (int?)null : cboQuy.SelectedIndex;
                int top = (int)numTop.Value;

                _currentData = _bus.GetSanPhamBanChay(nam, quy, top);
                gvData.DataSource = _currentData;

                UIHelper.RenameColumn(gvData, "MaDongHo", "Mã ĐH");
                UIHelper.RenameColumn(gvData, "TenDongHo", "Tên đồng hồ");
                UIHelper.RenameColumn(gvData, "TenNhanHieu", "Nhãn hiệu");
                UIHelper.RenameColumn(gvData, "GiaNiemYet", "Giá niêm yết");
                UIHelper.RenameColumn(gvData, "SoLuongTon", "Tồn hiện tại");
                UIHelper.RenameColumn(gvData, "TongSoLuongBan", "Số lượng đã bán");
                UIHelper.RenameColumn(gvData, "TongDoanhThu", "Doanh thu mang lại");
                UIHelper.FormatMoneyColumn(gvData, "GiaNiemYet");
                UIHelper.FormatMoneyColumn(gvData, "TongDoanhThu");

                pnlChart.Invalidate();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void PnlChart_Paint(object sender, PaintEventArgs e)
        {
            if (_currentData == null || _currentData.Rows.Count == 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int count = Math.Min(6, _currentData.Rows.Count);
            int maxQty = 1;
            for (int i = 0; i < count; i++)
            {
                int q = Convert.ToInt32(_currentData.Rows[i]["TongSoLuongBan"]);
                if (q > maxQty) maxQty = q;
            }

            int leftLabelW = 240;
            int rightPad = 140;
            int maxBarW = pnlChart.Width - leftLabelW - rightPad;
            int rowH = 30;
            int startY = 18;

            using (var brush = new SolidBrush(UIHelper.AccentColor))
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var textBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
            {
                for (int i = 0; i < count; i++)
                {
                    DataRow r = _currentData.Rows[i];
                    int qty = Convert.ToInt32(r["TongSoLuongBan"]);
                    decimal rev = Convert.ToDecimal(r["TongDoanhThu"]);
                    int y = startY + i * rowH;
                    int w = Math.Max(6, (int)Math.Round(((double)qty / maxQty) * maxBarW));

                    g.DrawString(r["TenDongHo"].ToString(), font, textBrush, 16, y + 3);
                    g.FillRectangle(brush, leftLabelW, y + 3, w, 20);
                    g.DrawString(qty + " chiếc (" + rev.ToString("N0") + " đ)", font, textBrush, leftLabelW + w + 8, y + 3);
                }
            }
        }
    }
}
