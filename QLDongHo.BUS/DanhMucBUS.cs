using System;
using System.Data;
using QLDongHo.DAL;
using QLDongHo.DTO;

namespace QLDongHo.BUS
{
    public class NhaCungCapBUS
    {
        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();

        public DataTable GetAll(string keyword = "") { return _dal.GetAll(keyword); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public void Insert(NhaCungCapDTO ncc)
        {
            Validate(ncc);
            if (_dal.Exists(ncc.MaNCC))
                throw new ArgumentException("Mã nhà cung cấp đã tồn tại.");
            _dal.Insert(ncc);
        }

        public void Update(NhaCungCapDTO ncc)
        {
            Validate(ncc);
            _dal.Update(ncc);
        }

        public void Delete(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
                throw new ArgumentException("Vui lòng chọn nhà cung cấp cần xóa.");
            _dal.Delete(maNCC);
        }

        private static void Validate(NhaCungCapDTO ncc)
        {
            if (string.IsNullOrWhiteSpace(ncc.MaNCC))
                throw new ArgumentException("Mã nhà cung cấp không được để trống.");
            if (string.IsNullOrWhiteSpace(ncc.TenNCC))
                throw new ArgumentException("Tên nhà cung cấp không được để trống.");
        }
    }

    public class NhanHieuBUS
    {
        private readonly NhanHieuDAL _dal = new NhanHieuDAL();

        public DataTable GetAll(string keyword = "") { return _dal.GetAll(keyword); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public void Insert(NhanHieuDTO nh)
        {
            Validate(nh);
            if (_dal.Exists(nh.MaNhanHieu))
                throw new ArgumentException("Mã nhãn hiệu đã tồn tại.");
            _dal.Insert(nh);
        }

        public void Update(NhanHieuDTO nh)
        {
            Validate(nh);
            _dal.Update(nh);
        }

        public void Delete(string maNH)
        {
            if (string.IsNullOrWhiteSpace(maNH))
                throw new ArgumentException("Vui lòng chọn nhãn hiệu cần xóa.");
            _dal.Delete(maNH);
        }

        private static void Validate(NhanHieuDTO nh)
        {
            if (string.IsNullOrWhiteSpace(nh.MaNhanHieu))
                throw new ArgumentException("Mã nhãn hiệu không được để trống.");
            if (string.IsNullOrWhiteSpace(nh.TenNhanHieu))
                throw new ArgumentException("Tên nhãn hiệu không được để trống.");
        }
    }

    public class DongHoBUS
    {
        private readonly DongHoDAL _dal = new DongHoDAL();

        public DataTable GetAll(string keyword = "") { return _dal.GetAll(keyword); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public void Insert(DongHoDTO dh)
        {
            Validate(dh);
            if (_dal.Exists(dh.MaDongHo))
                throw new ArgumentException("Mã đồng hồ đã tồn tại.");
            _dal.Insert(dh);
        }

        public void Update(DongHoDTO dh)
        {
            Validate(dh);
            _dal.Update(dh);
        }

        public void Delete(string maDongHo)
        {
            if (string.IsNullOrWhiteSpace(maDongHo))
                throw new ArgumentException("Vui lòng chọn đồng hồ cần xóa.");
            _dal.Delete(maDongHo);
        }

        private static void Validate(DongHoDTO dh)
        {
            if (string.IsNullOrWhiteSpace(dh.MaDongHo))
                throw new ArgumentException("Mã đồng hồ không được để trống.");
            if (string.IsNullOrWhiteSpace(dh.TenDongHo))
                throw new ArgumentException("Tên đồng hồ không được để trống.");
            if (dh.GiaBan <= 0)
                throw new ArgumentException("Giá bán phải lớn hơn 0.");
            if (dh.SoLuongTon < 0)
                throw new ArgumentException("Số lượng tồn không được âm.");
            if (dh.ThoiHanBaoHanh < 0)
                throw new ArgumentException("Thời hạn bảo hành không hợp lệ.");
            if (string.IsNullOrWhiteSpace(dh.MaNhanHieu))
                throw new ArgumentException("Vui lòng chọn nhãn hiệu.");
            if (string.IsNullOrWhiteSpace(dh.MaNCC))
                throw new ArgumentException("Vui lòng chọn nhà cung cấp.");
        }
    }
}
