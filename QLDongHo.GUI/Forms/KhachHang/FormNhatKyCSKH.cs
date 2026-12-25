using System;
using System.Data;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.KhachHang
{
    public partial class FormNhatKyCSKH : Form
    {
        private readonly NhatKyCSKHBUS _bus = new NhatKyCSKHBUS();
        private readonly KhachHangBUS _khBus = new KhachHangBUS();
        private readonly HoaDonBUS _hdBus = new HoaDonBUS();
        private readonly NhanVienBUS _nvBus = new NhanVienBUS();

        public FormNhatKyCSKH()
        {
            InitializeComponent();
        }

        private void FormNhatKyCSKH_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            cboHinhThuc.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            LoadCombos();
            LoadData();
            ResetForm();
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

                DataTable dtHD = _hdBus.GetAll();
                DataTable dtCboHD = new DataTable();
                dtCboHD.Columns.Add("SoHoaDon", typeof(string));
                dtCboHD.Rows.Add("");
                foreach (DataRow r in dtHD.Rows)
                    dtCboHD.Rows.Add(r["SoHoaDon"].ToString());
                cboHoaDon.DataSource = dtCboHD;
                cboHoaDon.DisplayMember = "SoHoaDon";
                cboHoaDon.ValueMember = "SoHoaDon";
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void LoadData()
        {
            try
            {
                string tt = cboLocTrangThai.SelectedIndex <= 0 ? "" : cboLocTrangThai.SelectedItem.ToString();
                gvData.DataSource = _bus.GetAll(txtSearch.Text.Trim(), tt);
                UIHelper.RenameColumn(gvData, "MaCSKH", "Mã CSKH");
                UIHelper.RenameColumn(gvData, "NgayLienHe", "Ngày liên hệ");
                UIHelper.RenameColumn(gvData, "HinhThucLienHe", "Hình thức");
                UIHelper.RenameColumn(gvData, "MaKhachHang", "MaKH", false);
                UIHelper.RenameColumn(gvData, "TenKhachHang", "Khách hàng");
                UIHelper.RenameColumn(gvData, "SdtKhachHang", "SĐT");
                UIHelper.RenameColumn(gvData, "SoHoaDon", "Số HĐ");
                UIHelper.RenameColumn(gvData, "NoiDungChamSoc", "Nội dung CSKH");
                UIHelper.RenameColumn(gvData, "PhanHoiKhachHang", "Phản hồi KH");
                UIHelper.RenameColumn(gvData, "MucDoHaiLong", "Điểm HL");
                UIHelper.RenameColumn(gvData, "TrangThaiXuLy", "Trạng thái");
                UIHelper.RenameColumn(gvData, "MaNhanVien", "MaNV", false);
                UIHelper.RenameColumn(gvData, "TenNhanVien", "Nhân viên");
                UIHelper.FormatDateColumn(gvData, "NgayLienHe", "dd/MM/yyyy HH:mm");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void ResetForm()
        {
            try { txtMa.Text = _bus.GenerateCode(); } catch { txtMa.Text = ""; }
            txtMa.ReadOnly = false;
            dtpNgay.Value = DateTime.Now;
            txtNoiDung.Clear();
            txtPhanHoi.Clear();
            numHaiLong.Value = 5;
            if (cboHinhThuc.Items.Count > 0) cboHinhThuc.SelectedIndex = 0;
            if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;
            if (cboHoaDon.Items.Count > 0) cboHoaDon.SelectedIndex = 0;
            cboNV.SelectedValue = SessionContext.CurrentMaNhanVien;
            txtSearch.Clear();
        }

        private void GvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvData.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaCSKH"].Value.ToString();
            txtMa.ReadOnly = true;
            dtpNgay.Value = Convert.ToDateTime(r.Cells["NgayLienHe"].Value);
            cboHinhThuc.SelectedItem = Convert.ToString(r.Cells["HinhThucLienHe"].Value);
            cboKH.SelectedValue = Convert.ToString(r.Cells["MaKhachHang"].Value);
            cboHoaDon.SelectedValue = Convert.ToString(r.Cells["SoHoaDon"].Value);
            txtNoiDung.Text = Convert.ToString(r.Cells["NoiDungChamSoc"].Value);
            txtPhanHoi.Text = Convert.ToString(r.Cells["PhanHoiKhachHang"].Value);
            if (r.Cells["MucDoHaiLong"].Value != DBNull.Value)
                numHaiLong.Value = Convert.ToDecimal(r.Cells["MucDoHaiLong"].Value);
            cboTrangThai.SelectedItem = Convert.ToString(r.Cells["TrangThaiXuLy"].Value);
            cboNV.SelectedValue = Convert.ToString(r.Cells["MaNhanVien"].Value);
        }

        private NhatKyCSKHDTO ReadInput()
        {
            return new NhatKyCSKHDTO
            {
                MaCSKH = txtMa.Text.Trim(),
                NgayLienHe = dtpNgay.Value,
                HinhThucLienHe = cboHinhThuc.SelectedItem.ToString(),
                MaKhachHang = cboKH.SelectedValue != null ? cboKH.SelectedValue.ToString() : "",
                SoHoaDon = cboHoaDon.SelectedValue != null ? cboHoaDon.SelectedValue.ToString() : "",
                NoiDungChamSoc = txtNoiDung.Text.Trim(),
                PhanHoiKhachHang = txtPhanHoi.Text.Trim(),
                MucDoHaiLong = (int)numHaiLong.Value,
                TrangThaiXuLy = cboTrangThai.SelectedItem.ToString(),
                MaNhanVien = cboNV.SelectedValue != null ? cboNV.SelectedValue.ToString() : SessionContext.CurrentMaNhanVien
            };
        }

        private void CboLocTrangThai_SelectedIndexChanged(object sender, EventArgs e) { LoadData(); }
        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { ResetForm(); LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try { _bus.Insert(ReadInput()); UIHelper.ShowInfo("Đã lưu nhật ký CSKH."); LoadData(); ResetForm(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try { _bus.Update(ReadInput()); UIHelper.ShowInfo("Đã cập nhật nhật ký CSKH."); LoadData(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UIHelper.Confirm("Xóa nhật ký CSKH " + txtMa.Text + "?")) return;
                _bus.Delete(txtMa.Text.Trim());
                UIHelper.ShowInfo("Đã xóa nhật ký CSKH.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }
    }
}
