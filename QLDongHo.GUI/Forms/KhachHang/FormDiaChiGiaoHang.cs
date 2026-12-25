using System;
using System.Data;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.KhachHang
{
    public partial class FormDiaChiGiaoHang : Form
    {
        private readonly DiaChiGiaoHangBUS _bus = new DiaChiGiaoHangBUS();
        private readonly KhachHangBUS _khBus = new KhachHangBUS();
        private readonly string _initialMaKH;

        public FormDiaChiGiaoHang() : this("")
        {
        }

        public FormDiaChiGiaoHang(string initialMaKH)
        {
            _initialMaKH = initialMaKH ?? "";
            InitializeComponent();
        }

        private void FormDiaChiGiaoHang_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            LoadKhachHangCombos();
            LoadData();
            ResetForm();
        }

        private void LoadKhachHangCombos()
        {
            try
            {
                DataTable dt = _khBus.GetAll();
                cboKhachHang.DataSource = dt.Copy();
                cboKhachHang.DisplayMember = "TenKhachHang";
                cboKhachHang.ValueMember = "MaKhachHang";

                DataTable dtFilter = dt.Copy();
                DataRow allRow = dtFilter.NewRow();
                allRow["MaKhachHang"] = "";
                allRow["TenKhachHang"] = "-- Tất cả khách hàng --";
                dtFilter.Rows.InsertAt(allRow, 0);

                cboLocKH.DataSource = dtFilter;
                cboLocKH.DisplayMember = "TenKhachHang";
                cboLocKH.ValueMember = "MaKhachHang";

                if (!string.IsNullOrEmpty(_initialMaKH))
                {
                    cboLocKH.SelectedValue = _initialMaKH;
                    cboKhachHang.SelectedValue = _initialMaKH;
                }
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void LoadData()
        {
            try
            {
                string filterMaKH = cboLocKH.SelectedValue != null ? cboLocKH.SelectedValue.ToString() : "";
                gvData.DataSource = _bus.GetAll(filterMaKH, txtSearch.Text.Trim());
                UIHelper.RenameColumn(gvData, "MaDiaChi", "Mã ĐC");
                UIHelper.RenameColumn(gvData, "MaKhachHang", "MaKhachHang", false);
                UIHelper.RenameColumn(gvData, "TenKhachHang", "Khách hàng");
                UIHelper.RenameColumn(gvData, "NguoiNhan", "Người nhận");
                UIHelper.RenameColumn(gvData, "SdtNguoiNhan", "SĐT nhận");
                UIHelper.RenameColumn(gvData, "TenDiaDiem", "Địa điểm");
                UIHelper.RenameColumn(gvData, "KhuToaNha", "Khu/Tòa nhà");
                UIHelper.RenameColumn(gvData, "PhongSo", "Phòng/Số");
                UIHelper.RenameColumn(gvData, "PhuongXa", "Phường/Xã");
                UIHelper.RenameColumn(gvData, "TinhThanh", "Tỉnh/TP");
                UIHelper.RenameColumn(gvData, "LaMacDinh", "Mặc định");
                UIHelper.RenameColumn(gvData, "DiaChiDayDu", "Địa chỉ đầy đủ");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void ResetForm()
        {
            try { txtMa.Text = _bus.GenerateCode(); } catch { txtMa.Text = ""; }
            txtMa.ReadOnly = false;
            txtNguoiNhan.Clear();
            txtSdtNhan.Clear();
            txtDiaDiem.Clear();
            txtKhuToaNha.Clear();
            txtPhongSo.Clear();
            txtPhuongXa.Clear();
            txtTinhThanh.Clear();
            chkMacDinh.Checked = false;
            txtSearch.Clear();
            if (!string.IsNullOrEmpty(_initialMaKH))
                cboKhachHang.SelectedValue = _initialMaKH;
        }

        private void GvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvData.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaDiaChi"].Value.ToString();
            txtMa.ReadOnly = true;
            if (r.Cells["MaKhachHang"].Value != DBNull.Value)
                cboKhachHang.SelectedValue = r.Cells["MaKhachHang"].Value.ToString();
            txtNguoiNhan.Text = Convert.ToString(r.Cells["NguoiNhan"].Value);
            txtSdtNhan.Text = Convert.ToString(r.Cells["SdtNguoiNhan"].Value);
            txtDiaDiem.Text = Convert.ToString(r.Cells["TenDiaDiem"].Value);
            txtKhuToaNha.Text = Convert.ToString(r.Cells["KhuToaNha"].Value);
            txtPhongSo.Text = Convert.ToString(r.Cells["PhongSo"].Value);
            txtPhuongXa.Text = Convert.ToString(r.Cells["PhuongXa"].Value);
            txtTinhThanh.Text = Convert.ToString(r.Cells["TinhThanh"].Value);
            chkMacDinh.Checked = r.Cells["LaMacDinh"].Value != DBNull.Value && Convert.ToBoolean(r.Cells["LaMacDinh"].Value);
        }

        private DiaChiGiaoHangDTO ReadInput()
        {
            string maKH = txtMa.Text.Trim().Equals("DC00", StringComparison.OrdinalIgnoreCase)
                ? null
                : (cboKhachHang.SelectedValue != null ? cboKhachHang.SelectedValue.ToString() : null);

            return new DiaChiGiaoHangDTO
            {
                MaDiaChi = txtMa.Text.Trim(),
                MaKhachHang = maKH,
                NguoiNhan = txtNguoiNhan.Text.Trim(),
                SdtNguoiNhan = txtSdtNhan.Text.Trim(),
                TenDiaDiem = txtDiaDiem.Text.Trim(),
                KhuToaNha = txtKhuToaNha.Text.Trim(),
                PhongSo = txtPhongSo.Text.Trim(),
                PhuongXa = txtPhuongXa.Text.Trim(),
                TinhThanh = txtTinhThanh.Text.Trim(),
                LaMacDinh = chkMacDinh.Checked
            };
        }

        private void CboLocKH_SelectedIndexChanged(object sender, EventArgs e) { LoadData(); }
        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { ResetForm(); LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try { _bus.Insert(ReadInput()); UIHelper.ShowInfo("Thêm địa chỉ giao hàng thành công."); LoadData(); ResetForm(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try { _bus.Update(ReadInput()); UIHelper.ShowInfo("Cập nhật địa chỉ giao hàng thành công."); LoadData(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UIHelper.Confirm("Xóa địa chỉ " + txtMa.Text + "?")) return;
                _bus.Delete(txtMa.Text.Trim());
                UIHelper.ShowInfo("Đã xóa địa chỉ giao hàng.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }
    }
}
