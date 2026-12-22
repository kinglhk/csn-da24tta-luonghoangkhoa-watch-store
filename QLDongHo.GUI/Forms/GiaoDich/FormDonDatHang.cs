using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.GiaoDich
{
    public partial class FormDonDatHang : Form
    {
        private readonly DonDatHangBUS _bus = new DonDatHangBUS();
        private readonly KhachHangBUS _khBus = new KhachHangBUS();
        private readonly DiaChiGiaoHangBUS _dcBus = new DiaChiGiaoHangBUS();
        private readonly DongHoBUS _dhBus = new DongHoBUS();
        private readonly NhanVienBUS _nvBus = new NhanVienBUS();

        private readonly List<ChiTietDonHangDTO> _cart = new List<ChiTietDonHangDTO>();
        private DataTable _dtDongHo;
        private string _selectedMaDonHang = "";

        public FormDonDatHang()
        {
            InitializeComponent();
        }

        private void FormDonDatHang_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvCart);
            UIHelper.StyleDataGrid(gvOrders);
            UIHelper.StyleDataGrid(gvOrderDetails);
            cboKenh.SelectedIndex = 0;
            cboTrangThaiTao.SelectedIndex = 0;
            cboLocTT.SelectedIndex = 0;
            LoadCombos();
            LoadOrders();
            ResetOrderInput();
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

                _dtDongHo = _dhBus.GetAll();
                cboDongHo.DataSource = _dtDongHo;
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

        private void ResetOrderInput()
        {
            try { txtMaDDH.Text = _bus.GenerateCode(); } catch { txtMaDDH.Text = ""; }
            dtpNgayDat.Value = DateTime.Now;
            txtGhiChu.Clear();
            _cart.Clear();
            RefreshCartGrid();
        }

        private void RefreshCartGrid()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaDongHo", typeof(string));
            dt.Columns.Add("TenDongHo", typeof(string));
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("DonGiaDuKien", typeof(decimal));
            dt.Columns.Add("ThanhTien", typeof(decimal));

            decimal sum = 0;
            foreach (var item in _cart)
            {
                dt.Rows.Add(item.MaDongHo, item.TenDongHo, item.SoLuong, item.DonGiaDuKien, item.ThanhTien);
                sum += item.ThanhTien;
            }

            gvCart.DataSource = dt;
            UIHelper.RenameColumn(gvCart, "MaDongHo", "Mã ĐH");
            UIHelper.RenameColumn(gvCart, "TenDongHo", "Tên đồng hồ");
            UIHelper.RenameColumn(gvCart, "SoLuong", "SL");
            UIHelper.RenameColumn(gvCart, "DonGiaDuKien", "Đơn giá");
            UIHelper.RenameColumn(gvCart, "ThanhTien", "Thành tiền");
            UIHelper.FormatMoneyColumn(gvCart, "DonGiaDuKien");
            UIHelper.FormatMoneyColumn(gvCart, "ThanhTien");
            lblTongTien.Text = "Tổng dự kiến: " + sum.ToString("N0") + " đ";
        }

        private void BtnThemSP_Click(object sender, EventArgs e)
        {
            var drv = cboDongHo.SelectedItem as DataRowView;
            if (drv == null) return;
            string ma = drv["MaDongHo"].ToString();
            string ten = drv["TenDongHo"].ToString();
            decimal gia = Convert.ToDecimal(drv["GiaBan"]);
            int sl = (int)numSoLuong.Value;

            var existing = _cart.Find(x => x.MaDongHo == ma);
            if (existing != null) existing.SoLuong += sl;
            else _cart.Add(new ChiTietDonHangDTO { MaDongHo = ma, TenDongHo = ten, SoLuong = sl, DonGiaDuKien = gia });

            RefreshCartGrid();
        }

        private void BtnXoaSP_Click(object sender, EventArgs e)
        {
            if (gvCart.CurrentRow == null) return;
            string ma = gvCart.CurrentRow.Cells["MaDongHo"].Value.ToString();
            _cart.RemoveAll(x => x.MaDongHo == ma);
            RefreshCartGrid();
        }

        private void BtnTaoDon_Click(object sender, EventArgs e)
        {
            try
            {
                var ddh = new DonDatHangDTO
                {
                    MaDonHang = txtMaDDH.Text.Trim(),
                    NgayDat = dtpNgayDat.Value,
                    KenhDatHang = cboKenh.SelectedItem.ToString(),
                    TrangThaiDon = cboTrangThaiTao.SelectedItem.ToString(),
                    GhiChu = txtGhiChu.Text.Trim(),
                    MaKhachHang = cboKH.SelectedValue != null ? cboKH.SelectedValue.ToString() : "",
                    MaDiaChi = cboDiaChi.SelectedValue != null ? cboDiaChi.SelectedValue.ToString() : "",
                    MaNhanVien = cboNV.SelectedValue != null ? cboNV.SelectedValue.ToString() : SessionContext.CurrentMaNhanVien,
                    ChiTiet = new List<ChiTietDonHangDTO>(_cart)
                };
                _bus.CreateOrder(ddh);
                UIHelper.ShowInfo("Đã tạo đơn đặt hàng " + ddh.MaDonHang + " thành công!");
                LoadOrders();
                ResetOrderInput();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void LoadOrders()
        {
            try
            {
                string tt = cboLocTT.SelectedIndex <= 0 ? "" : cboLocTT.SelectedItem.ToString();
                gvOrders.DataSource = _bus.GetAll(txtSearch.Text.Trim(), tt);
                UIHelper.RenameColumn(gvOrders, "MaDonHang", "Mã ĐH");
                UIHelper.RenameColumn(gvOrders, "NgayDat", "Ngày đặt");
                UIHelper.RenameColumn(gvOrders, "KenhDatHang", "Kênh đặt");
                UIHelper.RenameColumn(gvOrders, "TrangThaiDon", "Trạng thái");
                UIHelper.RenameColumn(gvOrders, "GhiChu", "Ghi chú");
                UIHelper.RenameColumn(gvOrders, "MaKhachHang", "MaKH", false);
                UIHelper.RenameColumn(gvOrders, "TenKhachHang", "Khách hàng");
                UIHelper.RenameColumn(gvOrders, "SdtKhachHang", "SĐT");
                UIHelper.RenameColumn(gvOrders, "MaDiaChi", "MaDC", false);
                UIHelper.RenameColumn(gvOrders, "TenDiaDiem", "Địa điểm giao");
                UIHelper.RenameColumn(gvOrders, "MaNhanVien", "MaNV", false);
                UIHelper.RenameColumn(gvOrders, "TenNhanVien", "NV tiếp nhận");
                UIHelper.RenameColumn(gvOrders, "TongDuKien", "Tổng dự kiến");
                UIHelper.FormatDateColumn(gvOrders, "NgayDat", "dd/MM/yyyy HH:mm");
                UIHelper.FormatMoneyColumn(gvOrders, "TongDuKien");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void GvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _selectedMaDonHang = gvOrders.Rows[e.RowIndex].Cells["MaDonHang"].Value.ToString();
            try
            {
                gvOrderDetails.DataSource = _bus.GetDetails(_selectedMaDonHang);
                UIHelper.RenameColumn(gvOrderDetails, "MaDongHo", "Mã ĐH");
                UIHelper.RenameColumn(gvOrderDetails, "TenDongHo", "Tên đồng hồ");
                UIHelper.RenameColumn(gvOrderDetails, "SoLuong", "Số lượng");
                UIHelper.RenameColumn(gvOrderDetails, "DonGiaDuKien", "Đơn giá");
                UIHelper.RenameColumn(gvOrderDetails, "ThanhTien", "Thành tiền");
                UIHelper.RenameColumn(gvOrderDetails, "SoLuongTon", "Tồn hiện tại");
                UIHelper.RenameColumn(gvOrderDetails, "ThoiHanBaoHanh", "BH (tháng)");
                UIHelper.FormatMoneyColumn(gvOrderDetails, "DonGiaDuKien");
                UIHelper.FormatMoneyColumn(gvOrderDetails, "ThanhTien");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void CboLocTT_SelectedIndexChanged(object sender, EventArgs e) { if (!this.DesignMode) LoadOrders(); }
        private void BtnTim_Click(object sender, EventArgs e) { LoadOrders(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { LoadCombos(); ResetOrderInput(); LoadOrders(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_selectedMaDonHang)) throw new ArgumentException("Vui lòng chọn đơn đặt hàng.");
                _bus.UpdateStatus(_selectedMaDonHang, "Đã xác nhận");
                LoadOrders();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnHuyDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_selectedMaDonHang)) throw new ArgumentException("Vui lòng chọn đơn đặt hàng.");
                if (!UIHelper.Confirm("Hủy đơn đặt hàng " + _selectedMaDonHang + "?")) return;
                _bus.UpdateStatus(_selectedMaDonHang, "Đã hủy");
                LoadOrders();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnLapHoaDon_Click(object sender, EventArgs e)
        {
            if (gvOrders.CurrentRow == null)
            {
                UIHelper.ShowError("Vui lòng chọn một đơn đặt hàng để chuyển sang lập hóa đơn.");
                return;
            }
            string tt = Convert.ToString(gvOrders.CurrentRow.Cells["TrangThaiDon"].Value);
            if (tt == "Đã hủy" || tt == "Đã lập hóa đơn")
            {
                UIHelper.ShowError("Chỉ chuyển được các đơn ở trạng thái 'Chờ xác nhận' hoặc 'Đã xác nhận'.");
                return;
            }

            string maDDH = gvOrders.CurrentRow.Cells["MaDonHang"].Value.ToString();
            string maKH = gvOrders.CurrentRow.Cells["MaKhachHang"].Value.ToString();
            string maDC = gvOrders.CurrentRow.Cells["MaDiaChi"].Value.ToString();
            using (var f = new FormHoaDon(maDDH, maKH, maDC))
            {
                f.ShowDialog(this);
                LoadOrders();
                LoadCombos();
            }
        }

        private void BtnThemDiaChi_Click(object sender, EventArgs e)
        {
            string maKH = cboKH.SelectedValue != null ? cboKH.SelectedValue.ToString() : "";
            using (var f = new Forms.KhachHang.FormDiaChiGiaoHang(maKH))
                f.ShowDialog(this);
            LoadAddressesForCustomer();
        }
    }
}
