using System;
using System.Data;
using QLDongHo.DAL;
using QLDongHo.DTO;

namespace QLDongHo.BUS
{
    public class BaoHanhBUS
    {
        private readonly BaoHanhDAL _dal = new BaoHanhDAL();

        public DataTable GetAllWarrantyBooks(string keyword = "", string trangThai = "") { return _dal.GetAllWarrantyBooks(keyword, trangThai); }
        public DataTable GetEligibleInvoiceItems() { return _dal.GetEligibleInvoiceItems(); }
        public string GenerateWarrantyBookCode() { return _dal.GenerateWarrantyBookCode(); }

        public void InsertWarrantyBook(SoBaoHanhDTO sbh)
        {
            if (string.IsNullOrWhiteSpace(sbh.MaSoBaoHanh))
                throw new ArgumentException("Mã sổ bảo hành không được trống.");
            if (string.IsNullOrWhiteSpace(sbh.SoHoaDon) || string.IsNullOrWhiteSpace(sbh.MaDongHo))
                throw new ArgumentException("Vui lòng chọn hóa đơn và đồng hồ cần kích hoạt bảo hành.");
            if (sbh.NgayHetHan < sbh.NgayKichHoat)
                throw new ArgumentException("Ngày hết hạn phải lớn hơn hoặc bằng ngày kích hoạt.");
            _dal.InsertWarrantyBook(sbh);
        }

        public void UpdateWarrantyBook(SoBaoHanhDTO sbh)
        {
            if (sbh.NgayHetHan < sbh.NgayKichHoat)
                throw new ArgumentException("Ngày hết hạn phải lớn hơn hoặc bằng ngày kích hoạt.");
            _dal.UpdateWarrantyBook(sbh);
        }

        public void DeleteWarrantyBook(string maSBH)
        {
            if (string.IsNullOrWhiteSpace(maSBH))
                throw new ArgumentException("Vui lòng chọn sổ bảo hành cần xóa.");
            _dal.DeleteWarrantyBook(maSBH);
        }

        public DataTable GetWarrantyHistory(string maSoBaoHanh = "", string keyword = "") { return _dal.GetWarrantyHistory(maSoBaoHanh, keyword); }
        public string GenerateHistoryCode() { return _dal.GenerateHistoryCode(); }

        public void InsertHistory(LichSuBaoHanhDTO ls)
        {
            ValidateHistory(ls);
            _dal.InsertHistory(ls);
        }

        public void UpdateHistory(LichSuBaoHanhDTO ls)
        {
            ValidateHistory(ls);
            _dal.UpdateHistory(ls);
        }

        public void DeleteHistory(string maLuot)
        {
            if (string.IsNullOrWhiteSpace(maLuot))
                throw new ArgumentException("Vui lòng chọn lượt bảo hành cần xóa.");
            _dal.DeleteHistory(maLuot);
        }

        private static void ValidateHistory(LichSuBaoHanhDTO ls)
        {
            if (string.IsNullOrWhiteSpace(ls.MaLuotBaoHanh))
                throw new ArgumentException("Mã lượt bảo hành không được trống.");
            if (string.IsNullOrWhiteSpace(ls.MaSoBaoHanh))
                throw new ArgumentException("Vui lòng chọn sổ bảo hành.");
            if (string.IsNullOrWhiteSpace(ls.YeuCauKhachHang))
                throw new ArgumentException("Vui lòng nhập yêu cầu / tình trạng lỗi của khách hàng.");
            if (ls.ChiPhiPhatSinh < 0)
                throw new ArgumentException("Chi phí phát sinh không được âm.");
        }
    }

    public class NhatKyCSKHBUS
    {
        private readonly NhatKyCSKHDAL _dal = new NhatKyCSKHDAL();

        public DataTable GetAll(string keyword = "", string trangThai = "") { return _dal.GetAll(keyword, trangThai); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public void Insert(NhatKyCSKHDTO nk)
        {
            Validate(nk);
            _dal.Insert(nk);
        }

        public void Update(NhatKyCSKHDTO nk)
        {
            Validate(nk);
            _dal.Update(nk);
        }

        public void Delete(string maCSKH)
        {
            if (string.IsNullOrWhiteSpace(maCSKH))
                throw new ArgumentException("Vui lòng chọn nhật ký cần xóa.");
            _dal.Delete(maCSKH);
        }

        private static void Validate(NhatKyCSKHDTO nk)
        {
            if (string.IsNullOrWhiteSpace(nk.MaCSKH))
                throw new ArgumentException("Mã CSKH không được trống.");
            if (string.IsNullOrWhiteSpace(nk.MaKhachHang))
                throw new ArgumentException("Vui lòng chọn khách hàng.");
            if (string.IsNullOrWhiteSpace(nk.NoiDungChamSoc))
                throw new ArgumentException("Nội dung chăm sóc không được để trống.");
        }
    }
}
