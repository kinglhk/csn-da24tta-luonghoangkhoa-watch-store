using System;
using System.Data;
using QLDongHo.DAL;
using QLDongHo.DTO;

namespace QLDongHo.BUS
{
    public class DonDatHangBUS
    {
        private readonly DonDatHangDAL _dal = new DonDatHangDAL();

        public DataTable GetAll(string keyword = "", string trangThai = "") { return _dal.GetAll(keyword, trangThai); }
        public DataTable GetDetails(string maDonHang) { return _dal.GetDetails(maDonHang); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public void CreateOrder(DonDatHangDTO ddh)
        {
            if (string.IsNullOrWhiteSpace(ddh.MaKhachHang))
                throw new ArgumentException("Vui lòng chọn khách hàng.");
            if (string.IsNullOrWhiteSpace(ddh.MaDiaChi))
                throw new ArgumentException("Vui lòng chọn địa chỉ giao hàng.");
            if (string.IsNullOrWhiteSpace(ddh.MaNhanVien))
                throw new ArgumentException("Vui lòng chọn nhân viên tiếp nhận.");
            if (ddh.ChiTiet == null || ddh.ChiTiet.Count == 0)
                throw new ArgumentException("Đơn đặt hàng phải có ít nhất một sản phẩm đồng hồ.");

            _dal.InsertWithDetails(ddh);
        }

        public void UpdateStatus(string maDonHang, string trangThaiMoi, string ghiChu = null)
        {
            if (string.IsNullOrWhiteSpace(maDonHang))
                throw new ArgumentException("Vui lòng chọn đơn đặt hàng.");
            _dal.UpdateStatus(maDonHang, trangThaiMoi, ghiChu);
        }
    }

    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        public DataTable GetAll(string keyword = "", string trangThai = "") { return _dal.GetAll(keyword, trangThai); }
        public DataTable GetDetails(string soHoaDon) { return _dal.GetDetails(soHoaDon); }
        public string GenerateCode() { return _dal.GenerateCode(); }

        public string CreateInvoice(HoaDonDTO hd)
        {
            if (string.IsNullOrWhiteSpace(hd.MaKhachHang))
                throw new ArgumentException("Vui lòng chọn khách hàng.");
            if (string.IsNullOrWhiteSpace(hd.MaDiaChi))
                throw new ArgumentException("Vui lòng chọn địa chỉ giao / nhận hàng.");
            if (string.IsNullOrWhiteSpace(hd.MaNhanVien))
                throw new ArgumentException("Vui lòng chọn nhân viên lập hóa đơn.");
            if (hd.ChiTiet == null || hd.ChiTiet.Count == 0)
                throw new ArgumentException("Hóa đơn phải có ít nhất một đồng hồ.");

            return _dal.CreateInvoiceTransaction(hd);
        }

        public void UpdateStatus(string soHoaDon, string trangThaiMoi)
        {
            if (string.IsNullOrWhiteSpace(soHoaDon))
                throw new ArgumentException("Vui lòng chọn hóa đơn.");
            _dal.UpdateStatus(soHoaDon, trangThaiMoi);
        }
    }

    public class PhieuGiaoHangBUS
    {
        private readonly PhieuGiaoHangDAL _dal = new PhieuGiaoHangDAL();

        public DataTable GetAll(string keyword = "", string trangThai = "") { return _dal.GetAll(keyword, trangThai); }

        public void UpdateDelivery(PhieuGiaoHangDTO p)
        {
            if (string.IsNullOrWhiteSpace(p.MaPhieuGiao))
                throw new ArgumentException("Vui lòng chọn phiếu giao hàng.");
            if (p.PhiVanChuyen < 0)
                throw new ArgumentException("Phí vận chuyển không được âm.");
            if (p.TrangThaiGiao == "Giao thành công" && !p.NgayGiaoThanhCong.HasValue)
                p.NgayGiaoThanhCong = DateTime.Now;
            if ((p.TrangThaiGiao == "Đang giao" || p.TrangThaiGiao == "Giao thành công") && !p.NgayGuiGiao.HasValue)
                p.NgayGuiGiao = DateTime.Now;

            _dal.UpdateDelivery(p);
        }
    }
}
