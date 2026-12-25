using System;
using System.Data;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.KhachHang
{
    public partial class FormSoBaoHanh : Form
    {
        private readonly BaoHanhBUS _bus = new BaoHanhBUS();

        public FormSoBaoHanh()
        {
            InitializeComponent();
        }

        private void FormSoBaoHanh_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvData);
            cboLocTrangThai.SelectedIndex = 0;
            LoadEligibleItems();
            LoadData();
            ResetForm();
        }

        private void LoadEligibleItems()
        {
            try
            {
                DataTable dt = _bus.GetEligibleInvoiceItems();
                cboHoaDonDongHo.DataSource = dt;
                cboHoaDonDongHo.DisplayMember = "HienThi";
                cboHoaDonDongHo.ValueMember = "HienThi";
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void CboHoaDonDongHo_SelectedIndexChanged(object sender, EventArgs e)
        {
            AutoComputeExpiry();
        }

        private void DtpKichHoat_ValueChanged(object sender, EventArgs e)
        {
            AutoComputeExpiry();
        }

        private void AutoComputeExpiry()
        {
            var drv = cboHoaDonDongHo.SelectedItem as DataRowView;
            if (drv == null) return;
            int months = Convert.ToInt32(drv["ThoiHanBaoHanh"]);
            dtpHetHan.Value = dtpKichHoat.Value.Date.AddMonths(months);
        }

        private void LoadData()
        {
            try
            {
                string tt = cboLocTrangThai.SelectedIndex <= 0 ? "" : cboLocTrangThai.SelectedItem.ToString();
                gvData.DataSource = _bus.GetAllWarrantyBooks(txtSearch.Text.Trim(), tt);
                UIHelper.RenameColumn(gvData, "MaSoBaoHanh", "Mã sổ BH");
                UIHelper.RenameColumn(gvData, "SoHoaDon", "Số HĐ");
                UIHelper.RenameColumn(gvData, "MaDongHo", "Mã ĐH");
                UIHelper.RenameColumn(gvData, "TenDongHo", "Tên đồng hồ");
                UIHelper.RenameColumn(gvData, "ThoiHanBaoHanh", "BH (tháng)");
                UIHelper.RenameColumn(gvData, "MaKhachHang", "MaKH", false);
                UIHelper.RenameColumn(gvData, "TenKhachHang", "Khách hàng");
                UIHelper.RenameColumn(gvData, "SdtKhachHang", "SĐT");
                UIHelper.RenameColumn(gvData, "NgayKichHoat", "Ngày kích hoạt");
                UIHelper.RenameColumn(gvData, "NgayHetHan", "Ngày hết hạn");
                UIHelper.RenameColumn(gvData, "TrangThaiBaoHanh", "Trạng thái");
                UIHelper.FormatDateColumn(gvData, "NgayKichHoat");
                UIHelper.FormatDateColumn(gvData, "NgayHetHan");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void GvData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gvData.Columns[e.ColumnIndex].Name == "TrangThaiBaoHanh" && e.Value != null)
            {
                string val = e.Value.ToString();
                e.CellStyle.ForeColor = val == "Còn hạn" ? UIHelper.SuccessColor : UIHelper.DangerColor;
                e.CellStyle.Font = UIHelper.BoldFont;
            }
        }

        private void ResetForm()
        {
            try { txtMaSBH.Text = _bus.GenerateWarrantyBookCode(); } catch { txtMaSBH.Text = ""; }
            txtMaSBH.ReadOnly = false;
            cboHoaDonDongHo.Enabled = true;
            dtpKichHoat.Value = DateTime.Today;
            AutoComputeExpiry();
            txtSearch.Clear();
        }

        private void GvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvData.Rows[e.RowIndex];
            txtMaSBH.Text = r.Cells["MaSoBaoHanh"].Value.ToString();
            txtMaSBH.ReadOnly = true;
            cboHoaDonDongHo.Enabled = false;
            dtpKichHoat.Value = Convert.ToDateTime(r.Cells["NgayKichHoat"].Value);
            dtpHetHan.Value = Convert.ToDateTime(r.Cells["NgayHetHan"].Value);
        }

        private void CboLocTrangThai_SelectedIndexChanged(object sender, EventArgs e) { LoadData(); }
        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { LoadEligibleItems(); ResetForm(); LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var drv = cboHoaDonDongHo.SelectedItem as DataRowView;
                if (drv == null) throw new ArgumentException("Chưa có hóa đơn bán hàng hợp lệ.");
                var dto = new SoBaoHanhDTO
                {
                    MaSoBaoHanh = txtMaSBH.Text.Trim(),
                    SoHoaDon = drv["SoHoaDon"].ToString(),
                    MaDongHo = drv["MaDongHo"].ToString(),
                    NgayKichHoat = dtpKichHoat.Value.Date,
                    NgayHetHan = dtpHetHan.Value.Date
                };
                _bus.InsertWarrantyBook(dto);
                UIHelper.ShowInfo("Kích hoạt sổ bảo hành thành công.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new SoBaoHanhDTO
                {
                    MaSoBaoHanh = txtMaSBH.Text.Trim(),
                    NgayKichHoat = dtpKichHoat.Value.Date,
                    NgayHetHan = dtpHetHan.Value.Date
                };
                _bus.UpdateWarrantyBook(dto);
                UIHelper.ShowInfo("Cập nhật thời hạn sổ bảo hành thành công.");
                LoadData();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UIHelper.Confirm("Xóa sổ bảo hành " + txtMaSBH.Text + "?")) return;
                _bus.DeleteWarrantyBook(txtMaSBH.Text.Trim());
                UIHelper.ShowInfo("Đã xóa sổ bảo hành.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError("Không thể xóa sổ bảo hành đã phát sinh lượt bảo hành.\n" + ex.Message); }
        }

        private void BtnXuLyBH_Click(object sender, EventArgs e)
        {
            string maSBH = txtMaSBH.ReadOnly ? txtMaSBH.Text.Trim() : "";
            using (var f = new Forms.GiaoDich.FormXuLyBaoHanh(maSBH))
                f.ShowDialog(this);
        }
    }
}
