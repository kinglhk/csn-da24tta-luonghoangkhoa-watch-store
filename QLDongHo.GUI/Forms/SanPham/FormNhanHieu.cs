using System;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.SanPham
{
    public partial class FormNhanHieu : Form
    {
        private readonly NhanHieuBUS _bus = new NhanHieuBUS();

        public FormNhanHieu()
        {
            InitializeComponent();
        }

        private void FormNhanHieu_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            LoadData();
            ResetForm();
        }

        private void LoadData()
        {
            try
            {
                gvData.DataSource = _bus.GetAll(txtSearch.Text.Trim());
                UIHelper.RenameColumn(gvData, "MaNhanHieu", "Mã NH");
                UIHelper.RenameColumn(gvData, "TenNhanHieu", "Tên nhãn hiệu");
                UIHelper.RenameColumn(gvData, "XuatXu", "Xuất xứ");
                UIHelper.RenameColumn(gvData, "MoTaNhanHieu", "Mô tả");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void ResetForm()
        {
            try { txtMa.Text = _bus.GenerateCode(); } catch { txtMa.Text = ""; }
            txtMa.ReadOnly = false;
            txtTen.Clear();
            txtXuatXu.Clear();
            txtMoTa.Clear();
            txtSearch.Clear();
        }

        private void GvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvData.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaNhanHieu"].Value.ToString();
            txtMa.ReadOnly = true;
            txtTen.Text = Convert.ToString(r.Cells["TenNhanHieu"].Value);
            txtXuatXu.Text = Convert.ToString(r.Cells["XuatXu"].Value);
            txtMoTa.Text = Convert.ToString(r.Cells["MoTaNhanHieu"].Value);
        }

        private NhanHieuDTO ReadInput()
        {
            return new NhanHieuDTO
            {
                MaNhanHieu = txtMa.Text.Trim(),
                TenNhanHieu = txtTen.Text.Trim(),
                XuatXu = txtXuatXu.Text.Trim(),
                MoTaNhanHieu = txtMoTa.Text.Trim()
            };
        }

        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { ResetForm(); LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try { _bus.Insert(ReadInput()); UIHelper.ShowInfo("Thêm nhãn hiệu thành công."); LoadData(); ResetForm(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try { _bus.Update(ReadInput()); UIHelper.ShowInfo("Cập nhật nhãn hiệu thành công."); LoadData(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UIHelper.Confirm("Xóa nhãn hiệu " + txtMa.Text + "?")) return;
                _bus.Delete(txtMa.Text.Trim());
                UIHelper.ShowInfo("Đã xóa nhãn hiệu.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError("Không thể xóa nhãn hiệu đang được đồng hồ sử dụng.\n" + ex.Message); }
        }
    }
}
