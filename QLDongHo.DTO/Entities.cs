using System;
using System.Collections.Generic;

namespace QLDongHo.DTO
{
    public class NhaCungCapDTO
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChiNCC { get; set; }
        public string SdtNCC { get; set; }
        public string EmailNCC { get; set; }
        public string MaSoThue { get; set; }
    }

    public class NhanHieuDTO
    {
        public string MaNhanHieu { get; set; }
        public string TenNhanHieu { get; set; }
        public string XuatXu { get; set; }
        public string MoTaNhanHieu { get; set; }
    }

    public class DongHoDTO
    {
        public string MaDongHo { get; set; }
        public string TenDongHo { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string MoTaDongHo { get; set; }
        public decimal? DuongKinhMat { get; set; }
        public string ChatLieuDay { get; set; }
        public string DoChiuNuoc { get; set; }
        public string HinhAnh { get; set; }
        public int ThoiHanBaoHanh { get; set; }
        public string MaNhanHieu { get; set; }
        public string MaNCC { get; set; }
    }

    public class KhachHangDTO
    {
        public string MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string SdtKhachHang { get; set; }
        public string EmailKhachHang { get; set; }
        public DateTime? NgaySinhKH { get; set; }
        public string GioiTinhKH { get; set; }
    }

    public class DiaChiGiaoHangDTO
    {
        public string MaDiaChi { get; set; }
        public string MaKhachHang { get; set; }
        public string NguoiNhan { get; set; }
        public string SdtNguoiNhan { get; set; }
        public string TinhThanh { get; set; }
        public string PhuongXa { get; set; }
        public string TenDiaDiem { get; set; }
        public string KhuToaNha { get; set; }
        public string PhongSo { get; set; }
        public bool LaMacDinh { get; set; }
    }

    public class NhanVienDTO
    {
        public string MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public string ChucVu { get; set; }
        public string PhongBan { get; set; }
        public string SdtNhanVien { get; set; }
        public string EmailNhanVien { get; set; }
        public DateTime? NgayVaoLam { get; set; }
    }

    public class TaiKhoanDTO
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
        public string MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public string ChucVu { get; set; }
    }

    public class DonDatHangDTO
    {
        public string MaDonHang { get; set; }
        public DateTime NgayDat { get; set; }
        public string KenhDatHang { get; set; }
        public string TrangThaiDon { get; set; }
        public string GhiChu { get; set; }
        public string MaKhachHang { get; set; }
        public string MaDiaChi { get; set; }
        public string MaNhanVien { get; set; }
        public List<ChiTietDonHangDTO> ChiTiet { get; set; }

        public DonDatHangDTO()
        {
            ChiTiet = new List<ChiTietDonHangDTO>();
        }
    }

    public class ChiTietDonHangDTO
    {
        public string MaDonHang { get; set; }
        public string MaDongHo { get; set; }
        public string TenDongHo { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaDuKien { get; set; }
        public decimal ThanhTien { get { return SoLuong * DonGiaDuKien; } }
    }

    public class HoaDonDTO
    {
        public string SoHoaDon { get; set; }
        public DateTime NgayLap { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public string TrangThaiHoaDon { get; set; }
        public decimal TongTien { get; set; }
        public string MaKhachHang { get; set; }
        public string MaDiaChi { get; set; }
        public string MaNhanVien { get; set; }
        public string MaDonHang { get; set; }
        public decimal PhiVanChuyenMacDinh { get; set; }
        public string DonViVanChuyenMacDinh { get; set; }
        public List<ChiTietHoaDonDTO> ChiTiet { get; set; }

        public HoaDonDTO()
        {
            ChiTiet = new List<ChiTietHoaDonDTO>();
        }
    }

    public class ChiTietHoaDonDTO
    {
        public string SoHoaDon { get; set; }
        public string MaDongHo { get; set; }
        public string TenDongHo { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaBan { get; set; }
        public int ThoiHanBaoHanh { get; set; }
        public decimal ThanhTien { get { return SoLuong * DonGiaBan; } }
    }

    public class PhieuGiaoHangDTO
    {
        public string MaPhieuGiao { get; set; }
        public string SoHoaDon { get; set; }
        public string MaDiaChi { get; set; }
        public string MaNhanVienGiao { get; set; }
        public DateTime? NgayGuiGiao { get; set; }
        public DateTime? NgayGiaoThanhCong { get; set; }
        public string TrangThaiGiao { get; set; }
        public string DonViVanChuyen { get; set; }
        public decimal PhiVanChuyen { get; set; }
        public string GhiChuGiao { get; set; }
    }

    public class SoBaoHanhDTO
    {
        public string MaSoBaoHanh { get; set; }
        public DateTime NgayKichHoat { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string SoHoaDon { get; set; }
        public string MaDongHo { get; set; }
    }

    public class LichSuBaoHanhDTO
    {
        public string MaLuotBaoHanh { get; set; }
        public DateTime NgayTiepNhan { get; set; }
        public string YeuCauKhachHang { get; set; }
        public string KetQuaXuLy { get; set; }
        public decimal ChiPhiPhatSinh { get; set; }
        public string NhanVienPhuTrach { get; set; }
        public string MaNhanVien { get; set; }
        public string MaSoBaoHanh { get; set; }
    }

    public class NhatKyCSKHDTO
    {
        public string MaCSKH { get; set; }
        public DateTime NgayLienHe { get; set; }
        public string HinhThucLienHe { get; set; }
        public string NoiDungChamSoc { get; set; }
        public string PhanHoiKhachHang { get; set; }
        public int? MucDoHaiLong { get; set; }
        public string TrangThaiXuLy { get; set; }
        public string MaKhachHang { get; set; }
        public string MaNhanVien { get; set; }
        public string SoHoaDon { get; set; }
    }
}
