using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using QLDongHo.BUS;

namespace QLDongHo.GUI.Forms.BaoCao
{
    public partial class FormBaoCaoKeToan : Form
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();
        private DataTable _currentData;

        public FormBaoCaoKeToan()
        {
            InitializeComponent();
        }

        private void FormBaoCaoKeToan_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            cboQuy.SelectedIndex = 0;
            LoadReport();
        }

        private void BtnXem_Click(object sender, EventArgs e) { LoadReport(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnCsv_Click(object sender, EventArgs e)
        {
            if (_currentData == null || _currentData.Rows.Count == 0)
            {
                UIHelper.ShowError("Không có dữ liệu để kết xuất.");
                return;
            }
            string ky = cboQuy.SelectedIndex == 0 ? "CaNam" : "Quy" + cboQuy.SelectedIndex;
            UIHelper.ExportDataTableToCsv(_currentData, "BaoCaoKeToan_" + numNam.Value + "_" + ky + ".csv");
        }

        private void LoadReport()
        {
            try
            {
                int nam = (int)numNam.Value;
                int? quy = cboQuy.SelectedIndex <= 0 ? (int?)null : cboQuy.SelectedIndex;
                _currentData = _bus.GetBaoCaoKeToan(nam, quy);
                gvData.DataSource = _currentData;

                decimal sumHang = 0, sumShip = 0, sumBH = 0, sumAll = 0;
                foreach (DataRow r in _currentData.Rows)
                {
                    sumHang += Convert.ToDecimal(r["DoanhThuHangHoa"]);
                    sumShip += Convert.ToDecimal(r["PhiVanChuyen"]);
                    sumBH += Convert.ToDecimal(r["ThuPhiBaoHanh"]);
                    sumAll += Convert.ToDecimal(r["TongCongKeToan"]);
                }

                lblHangHoa.Text = sumHang.ToString("N0") + " đ";
                lblVanChuyen.Text = sumShip.ToString("N0") + " đ";
                lblBaoHanh.Text = sumBH.ToString("N0") + " đ";
                lblTongKeToan.Text = sumAll.ToString("N0") + " đ";

                UIHelper.RenameColumn(gvData, "SoHoaDon", "Số HĐ");
                UIHelper.RenameColumn(gvData, "NgayLap", "Ngày lập");
                UIHelper.RenameColumn(gvData, "Quy", "Quý");
                UIHelper.RenameColumn(gvData, "Nam", "Năm");
                UIHelper.RenameColumn(gvData, "MaKhachHang", "Mã KH");
                UIHelper.RenameColumn(gvData, "TenKhachHang", "Khách hàng");
                UIHelper.RenameColumn(gvData, "NhanVienLap", "NV lập");
                UIHelper.RenameColumn(gvData, "PhuongThucThanhToan", "Hình thức TT");
                UIHelper.RenameColumn(gvData, "TrangThaiHoaDon", "Trạng thái");
                UIHelper.RenameColumn(gvData, "TongSoLuong", "SL");
                UIHelper.RenameColumn(gvData, "DoanhThuHangHoa", "Doanh thu hàng");
                UIHelper.RenameColumn(gvData, "PhiVanChuyen", "Phí vận chuyển");
                UIHelper.RenameColumn(gvData, "ThuPhiBaoHanh", "Thu phí BH");
                UIHelper.RenameColumn(gvData, "TongCongKeToan", "Tổng cộng");

                UIHelper.FormatDateColumn(gvData, "NgayLap");
                UIHelper.FormatMoneyColumn(gvData, "DoanhThuHangHoa");
                UIHelper.FormatMoneyColumn(gvData, "PhiVanChuyen");
                UIHelper.FormatMoneyColumn(gvData, "ThuPhiBaoHanh");
                UIHelper.FormatMoneyColumn(gvData, "TongCongKeToan");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnPrintHtml_Click(object sender, EventArgs e)
        {
            if (_currentData == null || _currentData.Rows.Count == 0)
            {
                UIHelper.ShowError("Không có dữ liệu để in báo cáo.");
                return;
            }

            string ky = cboQuy.SelectedItem.ToString() + " - Năm " + numNam.Value;
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'><title>Báo cáo Kế toán " + ky + "</title>");
            sb.AppendLine("<style>body{font-family:Segoe UI,Arial;margin:28px;color:#1e293b}h1,h2{text-align:center;margin:4px}h1{color:#146c6c}table{width:100%;border-collapse:collapse;margin-top:18px;font-size:13px}th,td{border:1px solid #94a3b8;padding:6px 8px}th{background:#146c6c;color:#fff}.right{text-align:right}.summary{margin-top:16px;font-weight:bold}.sign{display:flex;justify-content:space-between;margin-top:42px;text-align:center;padding:0 60px}</style>");
            sb.AppendLine("</head><body>");
            sb.AppendLine("<h1>CỬA HÀNG BÁN ĐỒNG HỒ CHÍNH HÃNG</h1>");
            sb.AppendLine("<h2>BÁO CÁO TỔNG HỢP DOANH THU KẾ TOÁN (" + ky.ToUpper() + ")</h2>");
            sb.AppendLine("<p style='text-align:center'>Ngày kết xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " | Người lập: " + SessionContext.CurrentTenNhanVien + "</p>");
            sb.AppendLine("<table><thead><tr><th>Số HĐ</th><th>Ngày lập</th><th>Quý</th><th>Khách hàng</th><th>Thanh toán</th><th class='right'>SL</th><th class='right'>Doanh thu hàng</th><th class='right'>Phí VC</th><th class='right'>Phí BH</th><th class='right'>Tổng cộng</th></tr></thead><tbody>");

            foreach (DataRow r in _currentData.Rows)
            {
                sb.AppendLine("<tr><td>" + r["SoHoaDon"] + "</td><td>" + Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy") + "</td><td>Q" + r["Quy"] + "</td><td>" + r["TenKhachHang"] + "</td><td>" + r["PhuongThucThanhToan"] + "</td><td class='right'>" + r["TongSoLuong"] + "</td><td class='right'>" + Convert.ToDecimal(r["DoanhThuHangHoa"]).ToString("N0") + "</td><td class='right'>" + Convert.ToDecimal(r["PhiVanChuyen"]).ToString("N0") + "</td><td class='right'>" + Convert.ToDecimal(r["ThuPhiBaoHanh"]).ToString("N0") + "</td><td class='right'><strong>" + Convert.ToDecimal(r["TongCongKeToan"]).ToString("N0") + "</strong></td></tr>");
            }

            sb.AppendLine("</tbody></table>");
            sb.AppendLine("<div class='summary'><p>Tổng doanh thu hàng hóa: " + lblHangHoa.Text + " &nbsp;|&nbsp; Phí vận chuyển: " + lblVanChuyen.Text + " &nbsp;|&nbsp; Thu phí bảo hành: " + lblBaoHanh.Text + " &nbsp;|&nbsp; TỔNG CỘNG KẾ TOÁN: " + lblTongKeToan.Text + "</p></div>");
            sb.AppendLine("<div class='sign'><div><strong>Người lập biểu</strong><br/><br/><br/>" + SessionContext.CurrentTenNhanVien + "</div><div><strong>Quản lý / Chủ cửa hàng</strong><br/><br/><br/>(Ký, ghi rõ họ tên)</div></div>");
            sb.AppendLine("<script>window.print();</script></body></html>");

            UIHelper.OpenHtmlPrintPreview(sb.ToString(), "BaoCaoKeToan_" + numNam.Value);
        }
    }
}
