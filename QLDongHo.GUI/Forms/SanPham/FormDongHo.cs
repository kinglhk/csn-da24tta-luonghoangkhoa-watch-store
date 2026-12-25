using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QLDongHo.BUS;
using QLDongHo.DTO;

namespace QLDongHo.GUI.Forms.SanPham
{
    public partial class FormDongHo : Form
    {
        private readonly DongHoBUS _bus = new DongHoBUS();
        private readonly NhanHieuBUS _nhBus = new NhanHieuBUS();
        private readonly NhaCungCapBUS _nccBus = new NhaCungCapBUS();

        public FormDongHo()
        {
            InitializeComponent();
        }

        private void FormDongHo_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            UIHelper.StyleDataGrid(gvDongHo);
            LoadCombos();
            LoadData();
            ResetForm();
        }

        private void LoadCombos()
        {
            try
            {
                cboNhanHieu.DataSource = _nhBus.GetAll();
                cboNhanHieu.DisplayMember = "TenNhanHieu";
                cboNhanHieu.ValueMember = "MaNhanHieu";

                cboNCC.DataSource = _nccBus.GetAll();
                cboNCC.DisplayMember = "TenNCC";
                cboNCC.ValueMember = "MaNCC";
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void LoadData()
        {
            try
            {
                gvDongHo.DataSource = _bus.GetAll(txtSearch.Text.Trim());
                UIHelper.RenameColumn(gvDongHo, "MaDongHo", "Mã ĐH");
                UIHelper.RenameColumn(gvDongHo, "TenDongHo", "Tên đồng hồ");
                UIHelper.RenameColumn(gvDongHo, "GiaBan", "Giá bán");
                UIHelper.RenameColumn(gvDongHo, "SoLuongTon", "Tồn");
                UIHelper.RenameColumn(gvDongHo, "ThoiHanBaoHanh", "BH (tháng)");
                UIHelper.RenameColumn(gvDongHo, "MaNhanHieu", "MaNhanHieu", false);
                UIHelper.RenameColumn(gvDongHo, "TenNhanHieu", "Nhãn hiệu");
                UIHelper.RenameColumn(gvDongHo, "MaNCC", "MaNCC", false);
                UIHelper.RenameColumn(gvDongHo, "TenNCC", "Nhà cung cấp");
                UIHelper.RenameColumn(gvDongHo, "DuongKinhMat", "ĐK (mm)");
                UIHelper.RenameColumn(gvDongHo, "ChatLieuDay", "Chất liệu dây");
                UIHelper.RenameColumn(gvDongHo, "DoChiuNuoc", "Chịu nước");
                UIHelper.RenameColumn(gvDongHo, "MoTaDongHo", "Mô tả");
                UIHelper.RenameColumn(gvDongHo, "HinhAnh", "HinhAnh", false);
                UIHelper.FormatMoneyColumn(gvDongHo, "GiaBan");
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void ResetForm()
        {
            try { txtMa.Text = _bus.GenerateCode(); } catch { txtMa.Text = ""; }
            txtMa.ReadOnly = false;
            txtTen.Clear();
            txtGiaBan.Clear();
            numTon.Value = 0;
            numBaoHanh.Value = 12;
            numDuongKinh.Value = 40.0M;
            txtChatLieu.Clear();
            txtDoChiuNuoc.Clear();
            txtMoTa.Clear();
            txtHinhAnh.Clear();
            picAnh.Image = null;
            if (cboNhanHieu.Items.Count > 0) cboNhanHieu.SelectedIndex = 0;
            if (cboNCC.Items.Count > 0) cboNCC.SelectedIndex = 0;
            txtSearch.Clear();
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.webp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtHinhAnh.Text = ofd.FileName;
                    LoadPreviewImage(ofd.FileName);
                }
            }
        }

        private static string ResolveImagePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (File.Exists(path)) return path;

            string[] roots = new[]
            {
                Path.GetDirectoryName(typeof(FormDongHo).Assembly.Location),
                AppDomain.CurrentDomain.BaseDirectory
            };
            foreach (string root in roots)
            {
                if (string.IsNullOrWhiteSpace(root)) continue;
                string p1 = Path.Combine(root, path);
                if (File.Exists(p1)) return p1;

                string p2 = Path.GetFullPath(Path.Combine(root, @"..\..\", path));
                if (File.Exists(p2)) return p2;
            }
            return null;
        }

        private void LoadPreviewImage(string path)
        {
            try
            {
                picAnh.SizeMode = PictureBoxSizeMode.Zoom;
                var old = picAnh.Image;
                picAnh.Image = null;
                if (old != null) old.Dispose();

                string resolved = ResolveImagePath(path);
                if (resolved != null)
                {
                    using (var fs = new FileStream(resolved, FileMode.Open, FileAccess.Read))
                    using (var temp = Image.FromStream(fs))
                    {
                        picAnh.Image = new Bitmap(temp);
                    }
                }
            }
            catch { picAnh.Image = null; }
        }

        private void GvDongHo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = gvDongHo.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaDongHo"].Value.ToString();
            txtMa.ReadOnly = true;
            txtTen.Text = Convert.ToString(r.Cells["TenDongHo"].Value);
            txtGiaBan.Text = Convert.ToDecimal(r.Cells["GiaBan"].Value).ToString("0");
            numTon.Value = Convert.ToInt32(r.Cells["SoLuongTon"].Value);
            numBaoHanh.Value = Convert.ToInt32(r.Cells["ThoiHanBaoHanh"].Value);
            cboNhanHieu.SelectedValue = Convert.ToString(r.Cells["MaNhanHieu"].Value);
            cboNCC.SelectedValue = Convert.ToString(r.Cells["MaNCC"].Value);
            numDuongKinh.Value = r.Cells["DuongKinhMat"].Value == DBNull.Value ? 40.0M : Convert.ToDecimal(r.Cells["DuongKinhMat"].Value);
            txtChatLieu.Text = Convert.ToString(r.Cells["ChatLieuDay"].Value);
            txtDoChiuNuoc.Text = Convert.ToString(r.Cells["DoChiuNuoc"].Value);
            txtMoTa.Text = Convert.ToString(r.Cells["MoTaDongHo"].Value);
            txtHinhAnh.Text = Convert.ToString(r.Cells["HinhAnh"].Value);
            LoadPreviewImage(txtHinhAnh.Text);
        }

        private DongHoDTO ReadInput()
        {
            decimal gia;
            if (!decimal.TryParse(txtGiaBan.Text.Replace(",", "").Replace(".", "").Trim(), out gia))
                throw new ArgumentException("Giá bán phải là số hợp lệ.");

            return new DongHoDTO
            {
                MaDongHo = txtMa.Text.Trim(),
                TenDongHo = txtTen.Text.Trim(),
                GiaBan = gia,
                SoLuongTon = (int)numTon.Value,
                ThoiHanBaoHanh = (int)numBaoHanh.Value,
                MaNhanHieu = cboNhanHieu.SelectedValue != null ? cboNhanHieu.SelectedValue.ToString() : "",
                MaNCC = cboNCC.SelectedValue != null ? cboNCC.SelectedValue.ToString() : "",
                DuongKinhMat = numDuongKinh.Value,
                ChatLieuDay = txtChatLieu.Text.Trim(),
                DoChiuNuoc = txtDoChiuNuoc.Text.Trim(),
                MoTaDongHo = txtMoTa.Text.Trim(),
                HinhAnh = txtHinhAnh.Text.Trim()
            };
        }

        private void BtnTim_Click(object sender, EventArgs e) { LoadData(); }
        private void BtnLamMoi_Click(object sender, EventArgs e) { LoadCombos(); ResetForm(); LoadData(); }
        private void BtnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                _bus.Insert(ReadInput());
                UIHelper.ShowInfo("Thêm đồng hồ thành công.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                _bus.Update(ReadInput());
                UIHelper.ShowInfo("Cập nhật đồng hồ thành công.");
                LoadData();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UIHelper.Confirm("Xóa đồng hồ " + txtMa.Text + "?")) return;
                _bus.Delete(txtMa.Text.Trim());
                UIHelper.ShowInfo("Đã xóa đồng hồ.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { UIHelper.ShowError("Không thể xóa đồng hồ đã có phát sinh giao dịch.\n" + ex.Message); }
        }
    }
}
