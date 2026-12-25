using System;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.SanPham
{
    public partial class FormNhaCungCap : Form
    {
        private readonly NhaCungCapBUS _bus = new NhaCungCapBUS();

        public FormNhaCungCap()
        {
            InitializeComponent();
        }

        private void FormNhaCungCap_Load(object sender, EventArgs e)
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
                UIHelper.RenameColumn(gvData, "MaNCC", "Mã NCC");
                UIHelper.RenameColumn(gvData, "TenNCC", "Tên nhà cung cấp");
                UIHelper.RenameColumn(gvData, "DiaChiNCC", "Địa chỉ");
                UIHelper.RenameColumn(gvData, "SdtNCC", "Số ĐT");
                UIHelper.RenameColumn(gvData, "EmailNCC", "Email");
                UIHelper.RenameColumn(gvData, "MaSoThue", "Mã số thuế");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void ResetForm()
        {
            try { txtMa.Text = _bus.GenerateCode(); } catch { txtMa.Text = ""; }
            txtMa.ReadOnly = false;
            txtTen.Clear();
            txtDiaChi.Clear();
            txtSdt.Clear();
            txtEmail.Clear();
            txtMst.Clear();
            txtSearch.Clear();
        }

        private void GvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvData.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaNCC"].Value.ToString();
            txtMa.ReadOnly = true;
            txtTen.Text = Convert.ToString(r.Cells["TenNCC"].Value);
            txtDiaChi.Text = Convert.ToString(r.Cells["DiaChiNCC"].Value);
            txtSdt.Text = Convert.ToString(r.Cells["SdtNCC"].Value);
            txtEmail.Text = Convert.ToString(r.Cells["EmailNCC"].Value);
            txtMst.Text = Convert.ToString(r.Cells["MaSoThue"].Value);
        }

        private NhaCungCapDTO ReadInput()
        {
            return new NhaCungCapDTO
            {
                MaNCC = txtMa.Text.Trim(),
                TenNCC = txtTen.Text.Trim(),
                DiaChiNCC = txtDiaChi.Text.Trim(),
                SdtNCC = txtSdt.Text.Trim(),
                EmailNCC = txtEmail.Text.Trim(),
                MaSoThue = txtMst.Text.Trim()
            };
        }

        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { ResetForm(); LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try { _bus.Insert(ReadInput()); UIHelper.ShowInfo("Thêm nhà cung cấp thành công."); LoadData(); ResetForm(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try { _bus.Update(ReadInput()); UIHelper.ShowInfo("Cập nhật nhà cung cấp thành công."); LoadData(); }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UIHelper.Confirm("Xóa nhà cung cấp " + txtMa.Text + "?")) return;
                _bus.Delete(txtMa.Text.Trim());
                UIHelper.ShowInfo("Đã xóa nhà cung cấp.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError("Không thể xóa NCC đang cung cấp đồng hồ.\n" + ex.Message); }
        }
    }
}
