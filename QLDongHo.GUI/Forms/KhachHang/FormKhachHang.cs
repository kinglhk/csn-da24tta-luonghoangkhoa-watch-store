using System;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.KhachHang
{
    public partial class FormKhachHang : Form
    {
        private readonly KhachHangBUS _bus = new KhachHangBUS();

        public FormKhachHang()
        {
            InitializeComponent();
        }

        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            cboGioiTinh.SelectedIndex = 0;
            LoadData();
            ResetForm();
        }

        private void LoadData()
        {
            try
            {
                gvData.DataSource = _bus.GetAll(txtSearch.Text.Trim());
                UIHelper.RenameColumn(gvData, "MaKhachHang", "Mã KH");
                UIHelper.RenameColumn(gvData, "TenKhachHang", "Tên khách hàng");
                UIHelper.RenameColumn(gvData, "SdtKhachHang", "Số điện thoại");
                UIHelper.RenameColumn(gvData, "EmailKhachHang", "Email");
                UIHelper.RenameColumn(gvData, "NgaySinhKH", "Ngày sinh");
                UIHelper.RenameColumn(gvData, "GioiTinhKH", "Giới tính");
                UIHelper.FormatDateColumn(gvData, "NgaySinhKH");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void ResetForm()
        {
            try { txtMa.Text = _bus.GenerateCode(); } catch { txtMa.Text = ""; }
            txtMa.ReadOnly = false;
            txtTen.Clear();
            txtSdt.Clear();
            txtEmail.Clear();
            dtpNgaySinh.Value = new DateTime(1998, 1, 1);
            if (cboGioiTinh.Items.Count > 0) cboGioiTinh.SelectedIndex = 0;
            txtSearch.Clear();
        }

        private void GvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvData.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaKhachHang"].Value.ToString();
            txtMa.ReadOnly = true;
            txtTen.Text = Convert.ToString(r.Cells["TenKhachHang"].Value);
            txtSdt.Text = Convert.ToString(r.Cells["SdtKhachHang"].Value);
            txtEmail.Text = Convert.ToString(r.Cells["EmailKhachHang"].Value);
            if (r.Cells["NgaySinhKH"].Value != DBNull.Value)
                dtpNgaySinh.Value = Convert.ToDateTime(r.Cells["NgaySinhKH"].Value);
            string gt = Convert.ToString(r.Cells["GioiTinhKH"].Value);
            if (!string.IsNullOrEmpty(gt) && cboGioiTinh.Items.Contains(gt))
                cboGioiTinh.SelectedItem = gt;
        }

        private KhachHangDTO ReadInput()
        {
            return new KhachHangDTO
            {
                MaKhachHang = txtMa.Text.Trim(),
                TenKhachHang = txtTen.Text.Trim(),
                SdtKhachHang = txtSdt.Text.Trim(),
                EmailKhachHang = txtEmail.Text.Trim(),
                NgaySinhKH = dtpNgaySinh.Value.Date,
                GioiTinhKH = cboGioiTinh.SelectedItem.ToString()
            };
        }

        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { ResetForm(); LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try { _bus.Insert(ReadInput()); UIHelper.ShowInfo("Thêm khách hàng thành công."); LoadData(); ResetForm(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try { _bus.Update(ReadInput()); UIHelper.ShowInfo("Cập nhật khách hàng thành công."); LoadData(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UIHelper.Confirm("Xóa khách hàng " + txtMa.Text + "?")) return;
                _bus.Delete(txtMa.Text.Trim());
                UIHelper.ShowInfo("Đã xóa khách hàng.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError("Không thể xóa khách hàng đã có đơn hàng hoặc hóa đơn.\n" + ex.Message); }
        }

        private void BtnSoDiaChi_Click(object sender, EventArgs e)
        {
            string maKH = txtMa.ReadOnly ? txtMa.Text.Trim() : "";
            using (var f = new FormDiaChiGiaoHang(maKH))
                f.ShowDialog(this);
        }
    }
}
