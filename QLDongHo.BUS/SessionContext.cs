using QLDongHo.DTO;

namespace QLDongHo.BUS
{
    public static class SessionContext
    {
        public static TaiKhoanDTO CurrentUser { get; set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static bool IsManager
        {
            get { return CurrentUser != null && CurrentUser.VaiTro == "QuanLy"; }
        }

        public static string CurrentMaNhanVien
        {
            get { return CurrentUser != null ? CurrentUser.MaNhanVien : "NV01"; }
        }

        public static string CurrentTenNhanVien
        {
            get { return CurrentUser != null ? CurrentUser.TenNhanVien : "Nhân viên"; }
        }
    }
}
