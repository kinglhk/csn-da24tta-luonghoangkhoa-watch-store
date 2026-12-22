using System;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.GiaoDich
{
    public partial class FormGiaoHang : Form
    {
        private readonly PhieuGiaoHangBUS _bus = new PhieuGiaoHangBUS();
        private readonly NhanVienBUS _nvBus = new NhanVienBUS();

        public FormGiaoHang()
        {
            InitializeComponent();
        }

        private void FormGiaoHang_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            cboTrangThai.SelectedIndex = 0;
            cboLocTT.SelectedIndex = 0;
            LoadNhanVien();
            LoadData();
        }

        private void LoadNhanVien()
        {
            try
            {
                cboNVGiao.DataSource = _nvBus.GetAll();
                cboNVGiao.DisplayMember = "TenNhanVien";
                cboNVGiao.ValueMember = "MaNhanVien";
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void LoadData()
        {
            try
            {
                string tt = cboLocTT.SelectedIndex <= 0 ? "" : cboLocTT.SelectedItem.ToString();
                gvData.DataSource = _bus.GetAll(txtSearch.Text.Trim(), tt);
                UIHelper.RenameColumn(gvData, "MaPhieuGiao", "Mã PG");
                UIHelper.RenameColumn(gvData, "SoHoaDon", "Số HĐ");
                UIHelper.RenameColumn(gvData, "TongTien", "Tiền hàng");
                UIHelper.RenameColumn(gvData, "TrangThaiHoaDon", "TT Hóa đơn");
                UIHelper.RenameColumn(gvData, "MaKhachHang", "MaKH", false);
                UIHelper.RenameColumn(gvData, "TenKhachHang", "Khách hàng");
                UIHelper.RenameColumn(gvData, "SdtKhachHang", "SĐT");
                UIHelper.RenameColumn(gvData, "MaDiaChi", "MaDC", false);
                UIHelper.RenameColumn(gvData, "DiaChiNhan", "Địa chỉ giao");
                UIHelper.RenameColumn(gvData, "MaNhanVienGiao", "MaNVG", false);
                UIHelper.RenameColumn(gvData, "NhanVienGiao", "NV giao hàng");
                UIHelper.RenameColumn(gvData, "DonViVanChuyen", "Đơn vị VC");
                UIHelper.RenameColumn(gvData, "PhiVanChuyen", "Phí ship");
                UIHelper.RenameColumn(gvData, "NgayGuiGiao", "Ngày gửi");
                UIHelper.RenameColumn(gvData, "NgayGiaoThanhCong", "Ngày giao xong");
                UIHelper.RenameColumn(gvData, "TrangThaiGiao", "Trạng thái giao");
                UIHelper.RenameColumn(gvData, "GhiChuGiao", "Ghi chú");
                UIHelper.FormatMoneyColumn(gvData, "TongTien");
                UIHelper.FormatMoneyColumn(gvData, "PhiVanChuyen");
                UIHelper.FormatDateColumn(gvData, "NgayGuiGiao", "dd/MM/yyyy HH:mm");
                UIHelper.FormatDateColumn(gvData, "NgayGiaoThanhCong", "dd/MM/yyyy HH:mm");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void GvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvData.Rows[e.RowIndex];
            txtMaPGH.Text = r.Cells["MaPhieuGiao"].Value.ToString();
            txtSoHD.Text = r.Cells["SoHoaDon"].Value.ToString();
            txtDiaChi.Text = Convert.ToString(r.Cells["DiaChiNhan"].Value);
            if (r.Cells["MaNhanVienGiao"].Value != DBNull.Value)
                cboNVGiao.SelectedValue = r.Cells["MaNhanVienGiao"].Value.ToString();
            txtDonVi.Text = Convert.ToString(r.Cells["DonViVanChuyen"].Value);
            txtPhiShip.Text = Convert.ToDecimal(r.Cells["PhiVanChuyen"].Value).ToString("0");
            cboTrangThai.SelectedItem = Convert.ToString(r.Cells["TrangThaiGiao"].Value);

            if (r.Cells["NgayGuiGiao"].Value != DBNull.Value)
            {
                chkCoNgayGui.Checked = true;
                dtpNgayGui.Value = Convert.ToDateTime(r.Cells["NgayGuiGiao"].Value);
            }
            else chkCoNgayGui.Checked = false;

            if (r.Cells["NgayGiaoThanhCong"].Value != DBNull.Value)
            {
                chkCoNgayXong.Checked = true;
                dtpNgayXong.Value = Convert.ToDateTime(r.Cells["NgayGiaoThanhCong"].Value);
            }
            else chkCoNgayXong.Checked = false;

            txtGhiChu.Text = Convert.ToString(r.Cells["GhiChuGiao"].Value);
        }

        private void CboLocTT_SelectedIndexChanged(object sender, EventArgs e) { if (!this.DesignMode) LoadData(); }
        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                decimal phi = 0;
                if (!decimal.TryParse(txtPhiShip.Text.Trim(), out phi))
                    throw new ArgumentException("Phí vận chuyển phải là số hợp lệ.");

                var p = new PhieuGiaoHangDTO
                {
                    MaPhieuGiao = txtMaPGH.Text.Trim(),
                    SoHoaDon = txtSoHD.Text.Trim(),
                    MaNhanVienGiao = cboNVGiao.SelectedValue != null ? cboNVGiao.SelectedValue.ToString() : null,
                    DonViVanChuyen = txtDonVi.Text.Trim(),
                    PhiVanChuyen = phi,
                    TrangThaiGiao = cboTrangThai.SelectedItem.ToString(),
                    NgayGuiGiao = chkCoNgayGui.Checked ? (DateTime?)dtpNgayGui.Value : null,
                    NgayGiaoThanhCong = chkCoNgayXong.Checked ? (DateTime?)dtpNgayXong.Value : null,
                    GhiChuGiao = txtGhiChu.Text.Trim()
                };

                _bus.UpdateDelivery(p);
                UIHelper.ShowInfo("Đã cập nhật trạng thái giao hàng."
                    + (p.TrangThaiGiao == "Giao thành công" ? "\nHóa đơn đã chuyển 'Hoàn tất' và tự động kích hoạt Sổ bảo hành." : ""));
                LoadData();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }
    }
}
