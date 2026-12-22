using System;
using System.Data;
using System.Data.SqlClient;
using QLDongHo.DTO;

namespace QLDongHo.DAL
{
    public class BaoHanhDAL
    {
        public DataTable GetAllWarrantyBooks(string keyword = "", string trangThai = "")
        {
            string sql = @"SELECT s.MaSoBaoHanh, s.SoHoaDon, s.MaDongHo, d.TenDongHo, d.ThoiHanBaoHanh,
                                  kh.MaKhachHang, kh.TenKhachHang, kh.SdtKhachHang,
                                  s.NgayKichHoat, s.NgayHetHan,
                                  CASE WHEN s.NgayHetHan >= CAST(GETDATE() AS DATE) THEN N'Còn hạn' ELSE N'Hết hạn' END AS TrangThaiBaoHanh
                           FROM SOBAOHANH s
                           INNER JOIN BAN b ON b.SoHoaDon = s.SoHoaDon AND b.MaDongHo = s.MaDongHo
                           INNER JOIN HOADON h ON h.SoHoaDon = b.SoHoaDon
                           INNER JOIN KHACHHANG kh ON kh.MaKhachHang = h.MaKhachHang
                           INNER JOIN DONGHO d ON d.MaDongHo = b.MaDongHo
                           WHERE (@Kw = N'' OR s.MaSoBaoHanh LIKE N'%' + @Kw + N'%'
                                            OR s.SoHoaDon LIKE N'%' + @Kw + N'%'
                                            OR kh.TenKhachHang LIKE N'%' + @Kw + N'%'
                                            OR kh.SdtKhachHang LIKE N'%' + @Kw + N'%'
                                            OR d.TenDongHo LIKE N'%' + @Kw + N'%')
                             AND (@TT = N'' OR (@TT = N'Còn hạn' AND s.NgayHetHan >= CAST(GETDATE() AS DATE))
                                            OR (@TT = N'Hết hạn' AND s.NgayHetHan < CAST(GETDATE() AS DATE)))
                           ORDER BY s.NgayKichHoat DESC, s.MaSoBaoHanh DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Kw", keyword ?? string.Empty),
                new SqlParameter("@TT", trangThai ?? string.Empty));
        }

        public DataTable GetEligibleInvoiceItems()
        {
            string sql = @"SELECT b.SoHoaDon, b.MaDongHo, d.TenDongHo, d.ThoiHanBaoHanh, kh.TenKhachHang, h.NgayLap,
                                  (b.SoHoaDon + ' - ' + b.MaDongHo + ' (' + d.TenDongHo + ')') AS HienThi
                           FROM BAN b
                           INNER JOIN HOADON h ON h.SoHoaDon = b.SoHoaDon
                           INNER JOIN KHACHHANG kh ON kh.MaKhachHang = h.MaKhachHang
                           INNER JOIN DONGHO d ON d.MaDongHo = b.MaDongHo
                           WHERE h.TrangThaiHoaDon <> N'Đã hủy'
                           ORDER BY h.NgayLap DESC";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public string GenerateWarrantyBookCode()
        {
            return DatabaseHelper.GenerateNextCode("SOBAOHANH", "MaSoBaoHanh", "SBH", 3);
        }

        public int InsertWarrantyBook(SoBaoHanhDTO sbh)
        {
            string sql = @"INSERT INTO SOBAOHANH (MaSoBaoHanh, NgayKichHoat, NgayHetHan, SoHoaDon, MaDongHo)
                           VALUES (@Ma, @KH, @HH, @SoHD, @MaDH)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Ma", sbh.MaSoBaoHanh),
                new SqlParameter("@KH", sbh.NgayKichHoat.Date),
                new SqlParameter("@HH", sbh.NgayHetHan.Date),
                new SqlParameter("@SoHD", sbh.SoHoaDon),
                new SqlParameter("@MaDH", sbh.MaDongHo));
        }

        public int UpdateWarrantyBook(SoBaoHanhDTO sbh)
        {
            string sql = @"UPDATE SOBAOHANH
                           SET NgayKichHoat = @KH, NgayHetHan = @HH
                           WHERE MaSoBaoHanh = @Ma";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Ma", sbh.MaSoBaoHanh),
                new SqlParameter("@KH", sbh.NgayKichHoat.Date),
                new SqlParameter("@HH", sbh.NgayHetHan.Date));
        }

        public int DeleteWarrantyBook(string maSBH)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM SOBAOHANH WHERE MaSoBaoHanh = @Ma", new SqlParameter("@Ma", maSBH));
        }

        public DataTable GetWarrantyHistory(string maSoBaoHanh = "", string keyword = "")
        {
            string sql = @"SELECT ls.MaLuotBaoHanh, ls.MaSoBaoHanh, s.SoHoaDon, d.TenDongHo,
                                  kh.TenKhachHang, kh.SdtKhachHang,
                                  ls.NgayTiepNhan, ls.YeuCauKhachHang, ls.KetQuaXuLy,
                                  ls.ChiPhiPhatSinh, ls.NhanVienPhuTrach, ls.MaNhanVien
                           FROM LICHSUBAOHANH ls
                           INNER JOIN SOBAOHANH s ON s.MaSoBaoHanh = ls.MaSoBaoHanh
                           INNER JOIN DONGHO d ON d.MaDongHo = s.MaDongHo
                           INNER JOIN HOADON h ON h.SoHoaDon = s.SoHoaDon
                           INNER JOIN KHACHHANG kh ON kh.MaKhachHang = h.MaKhachHang
                           WHERE (@MaSBH = '' OR ls.MaSoBaoHanh = @MaSBH)
                             AND (@Kw = N'' OR ls.MaLuotBaoHanh LIKE N'%' + @Kw + N'%'
                                            OR ls.MaSoBaoHanh LIKE N'%' + @Kw + N'%'
                                            OR kh.TenKhachHang LIKE N'%' + @Kw + N'%'
                                            OR kh.SdtKhachHang LIKE N'%' + @Kw + N'%'
                                            OR ls.YeuCauKhachHang LIKE N'%' + @Kw + N'%')
                           ORDER BY ls.NgayTiepNhan DESC, ls.MaLuotBaoHanh DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@MaSBH", maSoBaoHanh ?? string.Empty),
                new SqlParameter("@Kw", keyword ?? string.Empty));
        }

        public string GenerateHistoryCode()
        {
            return DatabaseHelper.GenerateNextCode("LICHSUBAOHANH", "MaLuotBaoHanh", "LS", 3);
        }

        public int InsertHistory(LichSuBaoHanhDTO ls)
        {
            string sql = @"INSERT INTO LICHSUBAOHANH
                           (MaLuotBaoHanh, NgayTiepNhan, YeuCauKhachHang, KetQuaXuLy, ChiPhiPhatSinh, NhanVienPhuTrach, MaNhanVien, MaSoBaoHanh)
                           VALUES
                           (@Ma, @Ngay, @YeuCau, @KetQua, @ChiPhi, @TenNV, @MaNV, @MaSBH)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Ma", ls.MaLuotBaoHanh),
                new SqlParameter("@Ngay", ls.NgayTiepNhan.Date),
                new SqlParameter("@YeuCau", ls.YeuCauKhachHang),
                new SqlParameter("@KetQua", DatabaseHelper.DbVal(ls.KetQuaXuLy)),
                new SqlParameter("@ChiPhi", ls.ChiPhiPhatSinh),
                new SqlParameter("@TenNV", DatabaseHelper.DbVal(ls.NhanVienPhuTrach)),
                new SqlParameter("@MaNV", DatabaseHelper.DbVal(ls.MaNhanVien)),
                new SqlParameter("@MaSBH", ls.MaSoBaoHanh));
        }

        public int UpdateHistory(LichSuBaoHanhDTO ls)
        {
            string sql = @"UPDATE LICHSUBAOHANH
                           SET NgayTiepNhan = @Ngay,
                               YeuCauKhachHang = @YeuCau,
                               KetQuaXuLy = @KetQua,
                               ChiPhiPhatSinh = @ChiPhi,
                               NhanVienPhuTrach = @TenNV,
                               MaNhanVien = @MaNV,
                               MaSoBaoHanh = @MaSBH
                           WHERE MaLuotBaoHanh = @Ma";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Ma", ls.MaLuotBaoHanh),
                new SqlParameter("@Ngay", ls.NgayTiepNhan.Date),
                new SqlParameter("@YeuCau", ls.YeuCauKhachHang),
                new SqlParameter("@KetQua", DatabaseHelper.DbVal(ls.KetQuaXuLy)),
                new SqlParameter("@ChiPhi", ls.ChiPhiPhatSinh),
                new SqlParameter("@TenNV", DatabaseHelper.DbVal(ls.NhanVienPhuTrach)),
                new SqlParameter("@MaNV", DatabaseHelper.DbVal(ls.MaNhanVien)),
                new SqlParameter("@MaSBH", ls.MaSoBaoHanh));
        }

        public int DeleteHistory(string maLuot)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM LICHSUBAOHANH WHERE MaLuotBaoHanh = @Ma", new SqlParameter("@Ma", maLuot));
        }
    }

    public class NhatKyCSKHDAL
    {
        public DataTable GetAll(string keyword = "", string trangThai = "")
        {
            string sql = @"SELECT nk.MaCSKH, nk.NgayLienHe, nk.HinhThucLienHe,
                                  nk.MaKhachHang, kh.TenKhachHang, kh.SdtKhachHang,
                                  nk.SoHoaDon, nk.NoiDungChamSoc, nk.PhanHoiKhachHang,
                                  nk.MucDoHaiLong, nk.TrangThaiXuLy,
                                  nk.MaNhanVien, nv.TenNhanVien
                           FROM NHATKYCSKH nk
                           INNER JOIN KHACHHANG kh ON kh.MaKhachHang = nk.MaKhachHang
                           INNER JOIN NHANVIEN nv ON nv.MaNhanVien = nk.MaNhanVien
                           WHERE (@Kw = N'' OR nk.MaCSKH LIKE N'%' + @Kw + N'%'
                                            OR kh.TenKhachHang LIKE N'%' + @Kw + N'%'
                                            OR kh.SdtKhachHang LIKE N'%' + @Kw + N'%'
                                            OR nk.NoiDungChamSoc LIKE N'%' + @Kw + N'%')
                             AND (@TT = N'' OR nk.TrangThaiXuLy = @TT)
                           ORDER BY nk.NgayLienHe DESC, nk.MaCSKH DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Kw", keyword ?? string.Empty),
                new SqlParameter("@TT", trangThai ?? string.Empty));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("NHATKYCSKH", "MaCSKH", "CS", 3);
        }

        public int Insert(NhatKyCSKHDTO nk)
        {
            string sql = @"INSERT INTO NHATKYCSKH
                           (MaCSKH, NgayLienHe, HinhThucLienHe, NoiDungChamSoc, PhanHoiKhachHang, MucDoHaiLong, TrangThaiXuLy, MaKhachHang, MaNhanVien, SoHoaDon)
                           VALUES
                           (@Ma, @Ngay, @HinhThuc, @NoiDung, @PhanHoi, @HaiLong, @TrangThai, @MaKH, @MaNV, @SoHD)";
            return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(nk));
        }

        public int Update(NhatKyCSKHDTO nk)
        {
            string sql = @"UPDATE NHATKYCSKH
                           SET NgayLienHe = @Ngay,
                               HinhThucLienHe = @HinhThuc,
                               NoiDungChamSoc = @NoiDung,
                               PhanHoiKhachHang = @PhanHoi,
                               MucDoHaiLong = @HaiLong,
                               TrangThaiXuLy = @TrangThai,
                               MaKhachHang = @MaKH,
                               MaNhanVien = @MaNV,
                               SoHoaDon = @SoHD
                           WHERE MaCSKH = @Ma";
            return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(nk));
        }

        public int Delete(string maCSKH)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM NHATKYCSKH WHERE MaCSKH = @Ma", new SqlParameter("@Ma", maCSKH));
        }

        private static SqlParameter[] BuildParams(NhatKyCSKHDTO nk)
        {
            return new[]
            {
                new SqlParameter("@Ma", nk.MaCSKH),
                new SqlParameter("@Ngay", nk.NgayLienHe),
                new SqlParameter("@HinhThuc", nk.HinhThucLienHe),
                new SqlParameter("@NoiDung", nk.NoiDungChamSoc),
                new SqlParameter("@PhanHoi", DatabaseHelper.DbVal(nk.PhanHoiKhachHang)),
                new SqlParameter("@HaiLong", nk.MucDoHaiLong.HasValue ? (object)nk.MucDoHaiLong.Value : DBNull.Value),
                new SqlParameter("@TrangThai", nk.TrangThaiXuLy),
                new SqlParameter("@MaKH", nk.MaKhachHang),
                new SqlParameter("@MaNV", nk.MaNhanVien),
                new SqlParameter("@SoHD", DatabaseHelper.DbVal(nk.SoHoaDon))
            };
        }
    }
}
