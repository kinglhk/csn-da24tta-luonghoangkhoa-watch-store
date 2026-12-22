using System;
using System.Data;
using QLDongHo.DAL;
using QLDongHo.DTO;

namespace QLDongHo.BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAL _dal = new KhachHangDAL();

        public DataTable GetAll(string keyword = "") { return _dal.GetAll(keyword); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public void Insert(KhachHangDTO kh)
        {
            Validate(kh);
            if (_dal.Exists(kh.MaKhachHang))
                throw new ArgumentException("Mã khách hàng đã tồn tại.");
            _dal.Insert(kh);
        }

        public void Update(KhachHangDTO kh)
        {
            Validate(kh);
            _dal.Update(kh);
        }

        public void Delete(string maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH))
                throw new ArgumentException("Vui lòng chọn khách hàng cần xóa.");
            _dal.Delete(maKH);
        }

        private static void Validate(KhachHangDTO kh)
        {
            if (string.IsNullOrWhiteSpace(kh.MaKhachHang))
                throw new ArgumentException("Mã khách hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(kh.TenKhachHang))
                throw new ArgumentException("Tên khách hàng không được để trống.");
        }
    }

    public class DiaChiGiaoHangBUS
    {
        private readonly DiaChiGiaoHangDAL _dal = new DiaChiGiaoHangDAL();

        public DataTable GetAll(string maKhachHang = "", string keyword = "") { return _dal.GetAll(maKhachHang, keyword); }
        public DataTable GetByCustomerForOrder(string maKhachHang) { return _dal.GetByCustomerForOrder(maKhachHang); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public void Insert(DiaChiGiaoHangDTO dc)
        {
            Validate(dc);
            if (_dal.Exists(dc.MaDiaChi))
                throw new ArgumentException("Mã địa chỉ đã tồn tại.");
            _dal.Insert(dc);
        }

        public void Update(DiaChiGiaoHangDTO dc)
        {
            Validate(dc);
            _dal.Update(dc);
        }

        public void Delete(string maDiaChi)
        {
            if (string.IsNullOrWhiteSpace(maDiaChi))
                throw new ArgumentException("Vui lòng chọn địa chỉ cần xóa.");
            if (string.Equals(maDiaChi, "DC00", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Không thể xóa địa chỉ hệ thống DC00 (Nhận tại cửa hàng).");
            _dal.Delete(maDiaChi);
        }

        private static void Validate(DiaChiGiaoHangDTO dc)
        {
            if (string.IsNullOrWhiteSpace(dc.MaDiaChi))
                throw new ArgumentException("Mã địa chỉ không được để trống.");
            if (string.IsNullOrWhiteSpace(dc.TenDiaDiem))
                throw new ArgumentException("Tên địa điểm / Số nhà không được để trống.");
        }
    }
}
