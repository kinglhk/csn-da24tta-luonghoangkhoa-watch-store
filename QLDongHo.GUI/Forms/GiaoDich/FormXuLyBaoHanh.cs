using System;
using System.Data;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.GiaoDich
{
    public partial class FormXuLyBaoHanh : Form
    {
        private readonly BaoHanhBUS _bus = new BaoHanhBUS();
        private readonly NhanVienBUS _nvBus = new NhanVienBUS();
        private readonly string _initialMaSBH;

        public FormXuLyBaoHanh() : this("")
        {
        }

        public FormXuLyBaoHanh(string initialMaSBH)
        {
            _initialMaSBH = initialMaSBH ?? "";
            InitializeComponent();
        }

        private void FormXuLyBaoHanh_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            LoadCombos();
            LoadData();
            ResetForm();
        }

        private void LoadCombos()
        {
            try
            {
                DataTable dtSBH = _bus.GetAllWarrantyBooks();
                if (!dtSBH.Columns.Contains("HienThi"))
                    dtSBH.Columns.Add("HienThi", typeof(string), "MaSoBaoHanh + ' - ' + TenDongHo + ' (' + TenKhachHang + ')'");
                cboSoBaoHanh.DataSource = dtSBH;
                cboSoBaoHanh.DisplayMember = "HienThi";
                cboSoBaoHanh.ValueMember = "MaSoBaoHanh";

                if (!string.IsNullOrEmpty(_initialMaSBH))
                    cboSoBaoHanh.SelectedValue = _initialMaSBH;

                cboNV.DataSource = _nvBus.GetAll();
                cboNV.DisplayMember = "TenNhanVien";
                cboNV.ValueMember = "MaNhanVien";
                cboNV.SelectedValue = SessionContext.CurrentMaNhanVien;

                UpdateWarrantyStatusLabel();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void CboSoBaoHanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!this.DesignMode) UpdateWarrantyStatusLabel();
        }

        private void UpdateWarrantyStatusLabel()
        {
            var drv = cboSoBaoHanh.SelectedItem as DataRowView;
            if (drv == null) { lblTinhTrangSo.Text = ""; return; }
            string tt = Convert.ToString(drv["TrangThaiBaoHanh"]);
            DateTime hetHan = Convert.ToDateTime(drv["NgayHetHan"]);
            lblTinhTrangSo.Text = tt + " (Hạn: " + hetHan.ToString("dd/MM/yyyy") + ")";
            lblTinhTrangSo.ForeColor = tt == "Còn hạn" ? UIHelper.SuccessColor : UIHelper.DangerColor;
        }

        private void LoadData()
        {
            try
            {
                gvData.DataSource = _bus.GetWarrantyHistory("", txtSearch.Text.Trim());
                UIHelper.RenameColumn(gvData, "MaLuotBaoHanh", "Mã lượt");
                UIHelper.RenameColumn(gvData, "MaSoBaoHanh", "Mã sổ BH");
                UIHelper.RenameColumn(gvData, "SoHoaDon", "Số HĐ");
                UIHelper.RenameColumn(gvData, "TenDongHo", "Đồng hồ");
                UIHelper.RenameColumn(gvData, "TenKhachHang", "Khách hàng");
                UIHelper.RenameColumn(gvData, "SdtKhachHang", "SĐT");
                UIHelper.RenameColumn(gvData, "NgayTiepNhan", "Ngày tiếp nhận");
                UIHelper.RenameColumn(gvData, "YeuCauKhachHang", "Yêu cầu khách hàng");
                UIHelper.RenameColumn(gvData, "KetQuaXuLy", "Kết quả xử lý");
                UIHelper.RenameColumn(gvData, "ChiPhiPhatSinh", "Chi phí PS");
                UIHelper.RenameColumn(gvData, "NhanVienPhuTrach", "Kỹ thuật viên");
                UIHelper.RenameColumn(gvData, "MaNhanVien", "MaNV", false);
                UIHelper.FormatDateColumn(gvData, "NgayTiepNhan");
                UIHelper.FormatMoneyColumn(gvData, "ChiPhiPhatSinh");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void ResetForm()
        {
            try { txtMaLuot.Text = _bus.GenerateHistoryCode(); } catch { txtMaLuot.Text = ""; }
            txtMaLuot.ReadOnly = false;
            dtpNgayTiepNhan.Value = DateTime.Today;
            txtYeuCau.Clear();
            txtKetQua.Clear();
            txtChiPhi.Text = "0";
            txtSearch.Clear();
            if (!string.IsNullOrEmpty(_initialMaSBH))
                cboSoBaoHanh.SelectedValue = _initialMaSBH;
        }

        private void GvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvData.Rows[e.RowIndex];
            txtMaLuot.Text = r.Cells["MaLuotBaoHanh"].Value.ToString();
            txtMaLuot.ReadOnly = true;
            cboSoBaoHanh.SelectedValue = r.Cells["MaSoBaoHanh"].Value.ToString();
            dtpNgayTiepNhan.Value = Convert.ToDateTime(r.Cells["NgayTiepNhan"].Value);
            txtYeuCau.Text = Convert.ToString(r.Cells["YeuCauKhachHang"].Value);
            txtKetQua.Text = Convert.ToString(r.Cells["KetQuaXuLy"].Value);
            txtChiPhi.Text = Convert.ToDecimal(r.Cells["ChiPhiPhatSinh"].Value).ToString("0");
            if (r.Cells["MaNhanVien"].Value != DBNull.Value)
                cboNV.SelectedValue = r.Cells["MaNhanVien"].Value.ToString();
        }

        private LichSuBaoHanhDTO ReadInput()
        {
            decimal chiPhi = 0;
            if (!decimal.TryParse(txtChiPhi.Text.Trim(), out chiPhi))
                throw new ArgumentException("Chi phí phát sinh phải là số hợp lệ.");

            return new LichSuBaoHanhDTO
            {
                MaLuotBaoHanh = txtMaLuot.Text.Trim(),
                MaSoBaoHanh = cboSoBaoHanh.SelectedValue != null ? cboSoBaoHanh.SelectedValue.ToString() : "",
                NgayTiepNhan = dtpNgayTiepNhan.Value.Date,
                YeuCauKhachHang = txtYeuCau.Text.Trim(),
                KetQuaXuLy = txtKetQua.Text.Trim(),
                ChiPhiPhatSinh = chiPhi,
                MaNhanVien = cboNV.SelectedValue != null ? cboNV.SelectedValue.ToString() : null,
                NhanVienPhuTrach = cboNV.Text
            };
        }

        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { LoadCombos(); ResetForm(); LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try { _bus.InsertHistory(ReadInput()); UIHelper.ShowInfo("Đã tiếp nhận lượt bảo hành."); LoadData(); ResetForm(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try { _bus.UpdateHistory(ReadInput()); UIHelper.ShowInfo("Đã cập nhật kết quả xử lý bảo hành."); LoadData(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UIHelper.Confirm("Xóa lượt bảo hành " + txtMaLuot.Text + "?")) return;
                _bus.DeleteHistory(txtMaLuot.Text.Trim());
                UIHelper.ShowInfo("Đã xóa lượt bảo hành.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }
    }
}
