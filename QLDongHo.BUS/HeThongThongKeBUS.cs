using System;
using System.Data;
using QLDongHo.DAL;
using QLDongHo.DTO;

namespace QLDongHo.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL _dal = new NhanVienDAL();

        public DataTable GetAll(string keyword = "") { return _dal.GetAll(keyword); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public void Insert(NhanVienDTO nv, TaiKhoanDTO tk = null)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNhanVien) || string.IsNullOrWhiteSpace(nv.TenNhanVien))
                throw new ArgumentException("Mã và tên nhân viên không được để trống.");
            if (_dal.Exists(nv.MaNhanVien))
                throw new ArgumentException("Mã nhân viên đã tồn tại.");
            _dal.Insert(nv, tk);
        }

        public void Update(NhanVienDTO nv, TaiKhoanDTO tk = null)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNhanVien) || string.IsNullOrWhiteSpace(nv.TenNhanVien))
                throw new ArgumentException("Mã và tên nhân viên không được để trống.");
            _dal.Update(nv, tk);
        }

        public void Delete(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV))
                throw new ArgumentException("Vui lòng chọn nhân viên cần xóa.");
            if (SessionContext.CurrentUser != null && SessionContext.CurrentUser.MaNhanVien == maNV)
                throw new ArgumentException("Không thể xóa tài khoản đang đăng nhập.");
            _dal.Delete(maNV);
        }
    }

    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();

        public TaiKhoanDTO DangNhap(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");

            var user = _dal.DangNhap(username.Trim(), password);
            if (user == null)
                throw new ArgumentException("Tên đăng nhập hoặc mật khẩu không đúng.");
            if (!user.TrangThai)
                throw new ArgumentException("Tài khoản này đang bị khóa. Vui lòng liên hệ Quản lý.");

            SessionContext.CurrentUser = user;
            return user;
        }

        public void DoiMatKhau(string username, string oldPass, string newPass, string confirmPass)
        {
            if (string.IsNullOrWhiteSpace(oldPass) || string.IsNullOrWhiteSpace(newPass))
                throw new ArgumentException("Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới.");
            if (newPass.Length < 4)
                throw new ArgumentException("Mật khẩu mới phải có ít nhất 4 ký tự.");
            if (newPass != confirmPass)
                throw new ArgumentException("Xác nhận mật khẩu mới không khớp.");

            int rows = _dal.DoiMatKhau(username, oldPass, newPass);
            if (rows == 0)
                throw new ArgumentException("Mật khẩu hiện tại không chính xác.");
        }

        public bool TestDatabaseConnection(string connStr, out string error)
        {
            if (DatabaseHelper.TestConnection(connStr, out error))
            {
                DatabaseHelper.SetConnectionString(connStr);
                return true;
            }
            return false;
        }

        public string GetCurrentConnectionString()
        {
            return DatabaseHelper.ConnectionString;
        }
    }

    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public DataTable GetDoanhThuTheoQuy(int nam) { return _dal.GetDoanhThuTheoQuy(nam); }
        public DataTable GetDoanhThuTheoThang(int nam) { return _dal.GetDoanhThuTheoThang(nam); }
        public DataTable GetSanPhamBanChay(int nam, int? quy, int topN = 10) { return _dal.GetSanPhamBanChay(nam, quy, topN); }
        public DataTable GetBaoCaoKeToan(int nam, int? quy) { return _dal.GetBaoCaoKeToan(nam, quy); }
        public DataTable GetDashboardSummary() { return _dal.GetDashboardSummary(); }
    }
}
