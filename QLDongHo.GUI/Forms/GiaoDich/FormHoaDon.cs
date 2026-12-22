using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.GiaoDich
{
    public partial class FormHoaDon : Form
    {
        private readonly HoaDonBUS _bus = new HoaDonBUS();
        private readonly DonDatHangBUS _ddhBus = new DonDatHangBUS();
        private readonly KhachHangBUS _khBus = new KhachHangBUS();
        private readonly DiaChiGiaoHangBUS _dcBus = new DiaChiGiaoHangBUS();
        private readonly DongHoBUS _dhBus = new DongHoBUS();
        private readonly NhanVienBUS _nvBus = new NhanVienBUS();

        private readonly string _preloadMaDDH, _preloadMaKH, _preloadMaDC;
        private readonly List<ChiTietHoaDonDTO> _cart = new List<ChiTietHoaDonDTO>();
        private string _selectedSoHD = "";

        public FormHoaDon() : this("", "", "")
        {
        }

        public FormHoaDon(string maDonHang, string maKH, string maDiaChi)
        {
            _preloadMaDDH = maDonHang ?? "";
            _preloadMaKH = maKH ?? "";
            _preloadMaDC = maDiaChi ?? "";
            InitializeComponent();
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvCart);
            UIHelper.StyleDataGrid(gvInvoices);
            UIHelper.StyleDataGrid(gvDetails);
            cboPTTT.SelectedIndex = 0;
            cboTrangThaiTao.SelectedIndex = 0;
            cboLocTT.SelectedIndex = 0;
            LoadCombos();
            LoadInvoices();
            ResetForm();
            ApplyPreloadedOrder();
        }

        private void LoadCombos()
        {
            try
            {
                cboKH.DataSource = _khBus.GetAll();
                cboKH.DisplayMember = "TenKhachHang";
                cboKH.ValueMember = "MaKhachHang";

                cboNV.DataSource = _nvBus.GetAll();
                cboNV.DisplayMember = "TenNhanVien";
                cboNV.ValueMember = "MaNhanVien";
                cboNV.SelectedValue = SessionContext.CurrentMaNhanVien;

                cboDongHo.DataSource = _dhBus.GetAll();
                cboDongHo.DisplayMember = "TenDongHo";
                cboDongHo.ValueMember = "MaDongHo";

                LoadAddressesForCustomer();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void CboKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!this.DesignMode) LoadAddressesForCustomer();
        }

        private void CboDiaChi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!this.DesignMode) AdjustDefaultsByAddress();
        }

        private void LoadAddressesForCustomer()
        {
            try
            {
                string maKH = cboKH.SelectedValue != null ? cboKH.SelectedValue.ToString() : "";
                cboDiaChi.DataSource = _dcBus.GetByCustomerForOrder(maKH);
                cboDiaChi.DisplayMember = "HienThiDiaChi";
                cboDiaChi.ValueMember = "MaDiaChi";
            }
            catch { }
        }

        private void AdjustDefaultsByAddress()
        {
            string maDC = cboDiaChi.SelectedValue != null ? cboDiaChi.SelectedValue.ToString() : "DC00";
            if (maDC == "DC00")
            {
                txtPhiShip.Text = "0";
                cboTrangThaiTao.SelectedItem = "Hoàn tất";
            }
            else
            {
                if (txtPhiShip.Text == "0") txtPhiShip.Text = "30000";
                cboTrangThaiTao.SelectedItem = "Đang giao";
            }
        }

        private void ApplyPreloadedOrder()
        {
            if (string.IsNullOrWhiteSpace(_preloadMaDDH)) return;
            try
            {
                txtMaDonHang.Text = _preloadMaDDH;
                cboKH.SelectedValue = _preloadMaKH;
                LoadAddressesForCustomer();
                cboDiaChi.SelectedValue = _preloadMaDC;
                AdjustDefaultsByAddress();

                DataTable dt = _ddhBus.GetDetails(_preloadMaDDH);
                _cart.Clear();
                foreach (DataRow r in dt.Rows)
                {
                    _cart.Add(new ChiTietHoaDonDTO
                    {
                        MaDongHo = r["MaDongHo"].ToString(),
                        TenDongHo = r["TenDongHo"].ToString(),
                        SoLuong = Convert.ToInt32(r["SoLuong"]),
                        DonGiaBan = Convert.ToDecimal(r["DonGiaDuKien"]),
                        ThoiHanBaoHanh = Convert.ToInt32(r["ThoiHanBaoHanh"])
                    });
                }
                RefreshCartGrid();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void ResetForm()
        {
            try { txtSoHD.Text = _bus.GenerateCode(); } catch { txtSoHD.Text = ""; }
            dtpNgayLap.Value = DateTime.Now;
            txtMaDonHang.Clear();
            txtPhiShip.Text = "0";
            _cart.Clear();
            RefreshCartGrid();
        }

        private void RefreshCartGrid()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaDongHo", typeof(string));
            dt.Columns.Add("TenDongHo", typeof(string));
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("DonGiaBan", typeof(decimal));
            dt.Columns.Add("ThanhTien", typeof(decimal));

            decimal sum = 0;
            foreach (var item in _cart)
            {
                dt.Rows.Add(item.MaDongHo, item.TenDongHo, item.SoLuong, item.DonGiaBan, item.ThanhTien);
                sum += item.ThanhTien;
            }
            gvCart.DataSource = dt;
            UIHelper.RenameColumn(gvCart, "MaDongHo", "Mã ĐH");
            UIHelper.RenameColumn(gvCart, "TenDongHo", "Tên đồng hồ");
            UIHelper.RenameColumn(gvCart, "SoLuong", "SL");
            UIHelper.RenameColumn(gvCart, "DonGiaBan", "Đơn giá");
            UIHelper.RenameColumn(gvCart, "ThanhTien", "Thành tiền");
            UIHelper.FormatMoneyColumn(gvCart, "DonGiaBan");
            UIHelper.FormatMoneyColumn(gvCart, "ThanhTien");
            lblTongTien.Text = "Tổng tiền hàng: " + sum.ToString("N0") + " đ";
        }

        private void BtnThemSP_Click(object sender, EventArgs e)
        {
            var drv = cboDongHo.SelectedItem as DataRowView;
            if (drv == null) return;
            string ma = drv["MaDongHo"].ToString();
            string ten = drv["TenDongHo"].ToString();
            decimal gia = Convert.ToDecimal(drv["GiaBan"]);
            int ton = Convert.ToInt32(drv["SoLuongTon"]);
            int bh = Convert.ToInt32(drv["ThoiHanBaoHanh"]);
            int sl = (int)numSoLuong.Value;

            var existing = _cart.Find(x => x.MaDongHo == ma);
            int totalReq = sl + (existing != null ? existing.SoLuong : 0);
            if (totalReq > ton)
            {
                UIHelper.ShowError("Số lượng tồn kho của '" + ten + "' chỉ còn " + ton + " chiếc!");
                return;
            }

            if (existing != null) existing.SoLuong += sl;
            else _cart.Add(new ChiTietHoaDonDTO { MaDongHo = ma, TenDongHo = ten, SoLuong = sl, DonGiaBan = gia, ThoiHanBaoHanh = bh });

            RefreshCartGrid();
        }

        private void BtnXoaSP_Click(object sender, EventArgs e)
        {
            if (gvCart.CurrentRow == null) return;
            string ma = gvCart.CurrentRow.Cells["MaDongHo"].Value.ToString();
            _cart.RemoveAll(x => x.MaDongHo == ma);
            RefreshCartGrid();
        }

        private void BtnLuuHD_Click(object sender, EventArgs e)
        {
            try
            {
                decimal phiShip = 0;
                decimal.TryParse(txtPhiShip.Text.Trim(), out phiShip);

                var hd = new HoaDonDTO
                {
                    SoHoaDon = txtSoHD.Text.Trim(),
                    NgayLap = dtpNgayLap.Value,
                    PhuongThucThanhToan = cboPTTT.SelectedItem.ToString(),
                    TrangThaiHoaDon = cboTrangThaiTao.SelectedItem.ToString(),
                    MaKhachHang = cboKH.SelectedValue != null ? cboKH.SelectedValue.ToString() : "",
                    MaDiaChi = cboDiaChi.SelectedValue != null ? cboDiaChi.SelectedValue.ToString() : "DC00",
                    MaNhanVien = cboNV.SelectedValue != null ? cboNV.SelectedValue.ToString() : SessionContext.CurrentMaNhanVien,
                    MaDonHang = txtMaDonHang.Text.Trim(),
                    PhiVanChuyenMacDinh = phiShip,
                    ChiTiet = new List<ChiTietHoaDonDTO>(_cart)
                };

                string createdSoHD = _bus.CreateInvoice(hd);
                UIHelper.ShowInfo("Đã lập hóa đơn " + createdSoHD + " thành công!"
                    + (hd.TrangThaiHoaDon == "Hoàn tất" ? "\nĐã tự động trừ tồn kho và kích hoạt Sổ bảo hành." : "\nĐã tạo Phiếu điều phối giao hàng tương ứng."));
                LoadCombos();
                LoadInvoices();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void LoadInvoices()
        {
            try
            {
                string tt = cboLocTT.SelectedIndex <= 0 ? "" : cboLocTT.SelectedItem.ToString();
                gvInvoices.DataSource = _bus.GetAll(txtSearch.Text.Trim(), tt);
                UIHelper.RenameColumn(gvInvoices, "SoHoaDon", "Số HĐ");
                UIHelper.RenameColumn(gvInvoices, "NgayLap", "Ngày lập");
                UIHelper.RenameColumn(gvInvoices, "PhuongThucThanhToan", "Thanh toán");
                UIHelper.RenameColumn(gvInvoices, "TrangThaiHoaDon", "Trạng thái");
                UIHelper.RenameColumn(gvInvoices, "TongTien", "Tổng tiền");
                UIHelper.RenameColumn(gvInvoices, "MaKhachHang", "MaKH", false);
                UIHelper.RenameColumn(gvInvoices, "TenKhachHang", "Khách hàng");
                UIHelper.RenameColumn(gvInvoices, "SdtKhachHang", "SĐT");
                UIHelper.RenameColumn(gvInvoices, "MaDiaChi", "MaDC", false);
                UIHelper.RenameColumn(gvInvoices, "TenDiaDiem", "Nơi giao / nhận");
                UIHelper.RenameColumn(gvInvoices, "MaNhanVien", "MaNV", false);
                UIHelper.RenameColumn(gvInvoices, "TenNhanVien", "NV lập");
                UIHelper.RenameColumn(gvInvoices, "MaDonHang", "Từ ĐH");
                UIHelper.FormatDateColumn(gvInvoices, "NgayLap", "dd/MM/yyyy HH:mm");
                UIHelper.FormatMoneyColumn(gvInvoices, "TongTien");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void GvInvoices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _selectedSoHD = gvInvoices.Rows[e.RowIndex].Cells["SoHoaDon"].Value.ToString();
            try
            {
                gvDetails.DataSource = _bus.GetDetails(_selectedSoHD);
                UIHelper.RenameColumn(gvDetails, "MaDongHo", "Mã ĐH");
                UIHelper.RenameColumn(gvDetails, "TenDongHo", "Tên đồng hồ");
                UIHelper.RenameColumn(gvDetails, "SoLuong", "Số lượng");
                UIHelper.RenameColumn(gvDetails, "DonGiaBan", "Đơn giá bán");
                UIHelper.RenameColumn(gvDetails, "ThanhTien", "Thành tiền");
                UIHelper.RenameColumn(gvDetails, "ThoiHanBaoHanh", "BH (tháng)");
                UIHelper.FormatMoneyColumn(gvDetails, "DonGiaBan");
                UIHelper.FormatMoneyColumn(gvDetails, "ThanhTien");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void CboLocTT_SelectedIndexChanged(object sender, EventArgs e) { if (!this.DesignMode) LoadInvoices(); }
        private void BtnTim_Click(object sender, EventArgs e) { LoadInvoices(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { LoadCombos(); ResetForm(); LoadInvoices(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnHoanTatHD_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_selectedSoHD)) throw new ArgumentException("Vui lòng chọn hóa đơn.");
                _bus.UpdateStatus(_selectedSoHD, "Hoàn tất");
                UIHelper.ShowInfo("Đã xác nhận hoàn tất hóa đơn " + _selectedSoHD + " và kích hoạt Sổ bảo hành.");
                LoadInvoices();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnHuyHD_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_selectedSoHD)) throw new ArgumentException("Vui lòng chọn hóa đơn.");
                if (!UIHelper.Confirm("Hủy hóa đơn " + _selectedSoHD + " và hoàn trả tồn kho?")) return;
                _bus.UpdateStatus(_selectedSoHD, "Đã hủy");
                UIHelper.ShowInfo("Đã hủy hóa đơn và hoàn trả tồn kho.");
                LoadCombos();
                LoadInvoices();
            }
            catch (Exception ex) { UIHelper.ShowError("Không thể hủy hóa đơn đã kích hoạt bảo hành hoặc phiếu giao.\n" + ex.Message); }
        }

        private void BtnInHD_Click(object sender, EventArgs e)
        {
            if (gvInvoices.CurrentRow == null)
            {
                UIHelper.ShowError("Vui lòng chọn một hóa đơn để in.");
                return;
            }
            var r = gvInvoices.CurrentRow;
            string soHD = r.Cells["SoHoaDon"].Value.ToString();
            DataTable dt = _bus.GetDetails(soHD);

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'><title>Hóa đơn " + soHD + "</title>");
            sb.AppendLine("<style>body{font-family:Segoe UI,Arial;max-width:780px;margin:24px auto;color:#1e293b}h1{color:#146c6c;margin-bottom:4px}table{width:100%;border-collapse:collapse;margin-top:16px}th,td{border:1px solid #cbd5e1;padding:8px;text-align:left}th{background:#146c6c;color:#fff}.right{text-align:right}.total{font-size:18px;font-weight:bold;color:#b91c1c;margin-top:14px;text-align:right}</style>");
            sb.AppendLine("</head><body>");
            sb.AppendLine("<h1>CỬA HÀNG ĐỒNG HỒ CHÍNH HÃNG</h1><p><strong>HÓA ĐƠN BÁN HÀNG &amp; PHIẾU THANH TOÁN</strong></p><hr/>");
            sb.AppendLine("<p><strong>Số hóa đơn:</strong> " + soHD + " &nbsp;|&nbsp; <strong>Ngày lập:</strong> " + Convert.ToDateTime(r.Cells["NgayLap"].Value).ToString("dd/MM/yyyy HH:mm") + "</p>");
            sb.AppendLine("<p><strong>Khách hàng:</strong> " + r.Cells["TenKhachHang"].Value + " (" + r.Cells["SdtKhachHang"].Value + ")</p>");
            sb.AppendLine("<p><strong>Nơi giao/nhận:</strong> " + r.Cells["TenDiaDiem"].Value + " &nbsp;|&nbsp; <strong>Thanh toán:</strong> " + r.Cells["PhuongThucThanhToan"].Value + "</p>");
            sb.AppendLine("<p><strong>Nhân viên lập:</strong> " + r.Cells["TenNhanVien"].Value + " &nbsp;|&nbsp; <strong>Trạng thái:</strong> " + r.Cells["TrangThaiHoaDon"].Value + "</p>");
            sb.AppendLine("<table><thead><tr><th>Mã ĐH</th><th>Tên đồng hồ</th><th class='right'>SL</th><th class='right'>Đơn giá</th><th class='right'>BH (tháng)</th><th class='right'>Thành tiền</th></tr></thead><tbody>");
            foreach (DataRow row in dt.Rows)
            {
                sb.AppendLine("<tr><td>" + row["MaDongHo"] + "</td><td>" + row["TenDongHo"] + "</td><td class='right'>" + row["SoLuong"] + "</td><td class='right'>" + Convert.ToDecimal(row["DonGiaBan"]).ToString("N0") + "</td><td class='right'>" + row["ThoiHanBaoHanh"] + "</td><td class='right'>" + Convert.ToDecimal(row["ThanhTien"]).ToString("N0") + "</td></tr>");
            }
            sb.AppendLine("</tbody></table>");
            sb.AppendLine("<p class='total'>Tổng thanh toán: " + Convert.ToDecimal(r.Cells["TongTien"].Value).ToString("N0") + " VNĐ</p>");
            sb.AppendLine("<script>window.print();</script></body></html>");

            UIHelper.OpenHtmlPrintPreview(sb.ToString(), "HoaDon_" + soHD);
        }
    }
}
