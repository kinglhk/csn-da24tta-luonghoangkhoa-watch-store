using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QLDongHo.DTO;

namespace QLDongHo.DAL
{
    public class DonDatHangDAL
    {
        public DataTable GetAll(string keyword = "", string trangThai = "")
        {
            string sql = @"SELECT d.MaDonHang, d.NgayDat, d.KenhDatHang, d.TrangThaiDon, d.GhiChu,
                                  d.MaKhachHang, kh.TenKhachHang, kh.SdtKhachHang,
                                  d.MaDiaChi, dc.TenDiaDiem,
                                  d.MaNhanVien, nv.TenNhanVien,
                                  ISNULL((SELECT SUM(ct.SoLuong * ct.DonGiaDuKien)
                                          FROM CHITIETDONDATHANG ct WHERE ct.MaDonHang = d.MaDonHang), 0) AS TongDuKien
                           FROM DONDATHANG d
                           INNER JOIN KHACHHANG kh ON kh.MaKhachHang = d.MaKhachHang
                           INNER JOIN DIACHIGIAOHANG dc ON dc.MaDiaChi = d.MaDiaChi
                           INNER JOIN NHANVIEN nv ON nv.MaNhanVien = d.MaNhanVien
                           WHERE (@Kw = N'' OR d.MaDonHang LIKE N'%' + @Kw + N'%'
                                            OR kh.TenKhachHang LIKE N'%' + @Kw + N'%'
                                            OR kh.SdtKhachHang LIKE N'%' + @Kw + N'%')
                             AND (@TT = N'' OR d.TrangThaiDon = @TT)
                           ORDER BY d.NgayDat DESC, d.MaDonHang DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Kw", keyword ?? string.Empty),
                new SqlParameter("@TT", trangThai ?? string.Empty));
        }

        public DataTable GetDetails(string maDonHang)
        {
            string sql = @"SELECT ct.MaDongHo, dh.TenDongHo, ct.SoLuong, ct.DonGiaDuKien,
                                  (ct.SoLuong * ct.DonGiaDuKien) AS ThanhTien, dh.SoLuongTon, dh.ThoiHanBaoHanh
                           FROM CHITIETDONDATHANG ct
                           INNER JOIN DONGHO dh ON dh.MaDongHo = ct.MaDongHo
                           WHERE ct.MaDonHang = @Ma";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Ma", maDonHang));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("DONDATHANG", "MaDonHang", "DDH", 3);
        }

        public int InsertWithDetails(DonDatHangDTO ddh)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(ddh.MaDonHang))
                        ddh.MaDonHang = DatabaseHelper.GenerateNextCode("DONDATHANG", "MaDonHang", "DDH", 3, conn, tran);

                    string sqlHead = @"INSERT INTO DONDATHANG
                                       (MaDonHang, NgayDat, KenhDatHang, TrangThaiDon, GhiChu, MaKhachHang, MaDiaChi, MaNhanVien)
                                       VALUES
                                       (@MaDonHang, @NgayDat, @KenhDatHang, @TrangThaiDon, @GhiChu, @MaKhachHang, @MaDiaChi, @MaNhanVien)";
                    using (var cmd = new SqlCommand(sqlHead, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaDonHang", ddh.MaDonHang);
                        cmd.Parameters.AddWithValue("@NgayDat", ddh.NgayDat);
                        cmd.Parameters.AddWithValue("@KenhDatHang", ddh.KenhDatHang);
                        cmd.Parameters.AddWithValue("@TrangThaiDon", ddh.TrangThaiDon);
                        cmd.Parameters.AddWithValue("@GhiChu", DatabaseHelper.DbVal(ddh.GhiChu));
                        cmd.Parameters.AddWithValue("@MaKhachHang", ddh.MaKhachHang);
                        cmd.Parameters.AddWithValue("@MaDiaChi", ddh.MaDiaChi);
                        cmd.Parameters.AddWithValue("@MaNhanVien", ddh.MaNhanVien);
                        cmd.ExecuteNonQuery();
                    }

                    string sqlLine = @"INSERT INTO CHITIETDONDATHANG (MaDonHang, MaDongHo, SoLuong, DonGiaDuKien)
                                       VALUES (@MaDonHang, @MaDongHo, @SoLuong, @DonGiaDuKien)";
                    foreach (var ct in ddh.ChiTiet)
                    {
                        using (var cmd = new SqlCommand(sqlLine, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaDonHang", ddh.MaDonHang);
                            cmd.Parameters.AddWithValue("@MaDongHo", ct.MaDongHo);
                            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                            cmd.Parameters.AddWithValue("@DonGiaDuKien", ct.DonGiaDuKien);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    return 1;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public int UpdateStatus(string maDonHang, string trangThaiMoi, string ghiChu = null)
        {
            string sql = @"UPDATE DONDATHANG
                           SET TrangThaiDon = @TT,
                               GhiChu = COALESCE(@GhiChu, GhiChu)
                           WHERE MaDonHang = @Ma";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TT", trangThaiMoi),
                new SqlParameter("@GhiChu", DatabaseHelper.DbVal(ghiChu)),
                new SqlParameter("@Ma", maDonHang));
        }
    }

    public class HoaDonDAL
    {
        public DataTable GetAll(string keyword = "", string trangThai = "")
        {
            string sql = @"SELECT h.SoHoaDon, h.NgayLap, h.PhuongThucThanhToan, h.TrangThaiHoaDon, h.TongTien,
                                  h.MaKhachHang, kh.TenKhachHang, kh.SdtKhachHang,
                                  h.MaDiaChi, dc.TenDiaDiem,
                                  h.MaNhanVien, nv.TenNhanVien, h.MaDonHang
                           FROM HOADON h
                           INNER JOIN KHACHHANG kh ON kh.MaKhachHang = h.MaKhachHang
                           INNER JOIN DIACHIGIAOHANG dc ON dc.MaDiaChi = h.MaDiaChi
                           INNER JOIN NHANVIEN nv ON nv.MaNhanVien = h.MaNhanVien
                           WHERE (@Kw = N'' OR h.SoHoaDon LIKE N'%' + @Kw + N'%'
                                            OR kh.TenKhachHang LIKE N'%' + @Kw + N'%'
                                            OR kh.SdtKhachHang LIKE N'%' + @Kw + N'%')
                             AND (@TT = N'' OR h.TrangThaiHoaDon = @TT)
                           ORDER BY h.NgayLap DESC, h.SoHoaDon DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Kw", keyword ?? string.Empty),
                new SqlParameter("@TT", trangThai ?? string.Empty));
        }

        public DataTable GetDetails(string soHoaDon)
        {
            string sql = @"SELECT b.MaDongHo, dh.TenDongHo, b.SoLuong, b.DonGiaBan,
                                  (b.SoLuong * b.DonGiaBan) AS ThanhTien, dh.ThoiHanBaoHanh
                           FROM BAN b
                           INNER JOIN DONGHO dh ON dh.MaDongHo = b.MaDongHo
                           WHERE b.SoHoaDon = @SoHD";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@SoHD", soHoaDon));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("HOADON", "SoHoaDon", "HD", 4);
        }

        public string CreateInvoiceTransaction(HoaDonDTO hd)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(hd.SoHoaDon))
                        hd.SoHoaDon = DatabaseHelper.GenerateNextCode("HOADON", "SoHoaDon", "HD", 4, conn, tran);

                    string sqlHead = @"INSERT INTO HOADON
                                       (SoHoaDon, NgayLap, PhuongThucThanhToan, TrangThaiHoaDon, TongTien, MaKhachHang, MaDiaChi, MaNhanVien, MaDonHang)
                                       VALUES
                                       (@SoHoaDon, @NgayLap, @PTTT, @TrangThai, 0, @MaKH, @MaDC, @MaNV, @MaDDH)";
                    using (var cmd = new SqlCommand(sqlHead, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@SoHoaDon", hd.SoHoaDon);
                        cmd.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
                        cmd.Parameters.AddWithValue("@PTTT", hd.PhuongThucThanhToan);
                        cmd.Parameters.AddWithValue("@TrangThai", hd.TrangThaiHoaDon);
                        cmd.Parameters.AddWithValue("@MaKH", hd.MaKhachHang);
                        cmd.Parameters.AddWithValue("@MaDC", hd.MaDiaChi);
                        cmd.Parameters.AddWithValue("@MaNV", hd.MaNhanVien);
                        cmd.Parameters.AddWithValue("@MaDDH", DatabaseHelper.DbVal(hd.MaDonHang));
                        cmd.ExecuteNonQuery();
                    }

                    string sqlLine = @"INSERT INTO BAN (SoHoaDon, MaDongHo, SoLuong, DonGiaBan)
                                       VALUES (@SoHoaDon, @MaDongHo, @SoLuong, @DonGiaBan)";
                    foreach (var item in hd.ChiTiet)
                    {
                        using (var cmd = new SqlCommand(sqlLine, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@SoHoaDon", hd.SoHoaDon);
                            cmd.Parameters.AddWithValue("@MaDongHo", item.MaDongHo);
                            cmd.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                            cmd.Parameters.AddWithValue("@DonGiaBan", item.DonGiaBan);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(hd.MaDonHang))
                    {
                        using (var cmd = new SqlCommand("UPDATE DONDATHANG SET TrangThaiDon = N'Đã lập hóa đơn' WHERE MaDonHang = @MaDDH", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaDDH", hd.MaDonHang);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (!string.Equals(hd.MaDiaChi, "DC00", StringComparison.OrdinalIgnoreCase))
                    {
                        string maPGH = DatabaseHelper.GenerateNextCode("PHIEUGIAOHANG", "MaPhieuGiao", "PGH", 3, conn, tran);
                        string trangThaiGiao = hd.TrangThaiHoaDon == "Hoàn tất" ? "Giao thành công" : "Chờ điều phối";
                        string sqlPGH = @"INSERT INTO PHIEUGIAOHANG
                                          (MaPhieuGiao, SoHoaDon, MaDiaChi, MaNhanVienGiao, NgayGuiGiao, NgayGiaoThanhCong, TrangThaiGiao, DonViVanChuyen, PhiVanChuyen, GhiChuGiao)
                                          VALUES
                                          (@MaPGH, @SoHD, @MaDC, NULL, @NgayGui, @NgayXong, @TT, @DVVC, @Phi, @GhiChu)";
                        using (var cmd = new SqlCommand(sqlPGH, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaPGH", maPGH);
                            cmd.Parameters.AddWithValue("@SoHD", hd.SoHoaDon);
                            cmd.Parameters.AddWithValue("@MaDC", hd.MaDiaChi);
                            cmd.Parameters.AddWithValue("@NgayGui", hd.TrangThaiHoaDon == "Hoàn tất" ? (object)hd.NgayLap : DBNull.Value);
                            cmd.Parameters.AddWithValue("@NgayXong", hd.TrangThaiHoaDon == "Hoàn tất" ? (object)hd.NgayLap : DBNull.Value);
                            cmd.Parameters.AddWithValue("@TT", trangThaiGiao);
                            cmd.Parameters.AddWithValue("@DVVC", string.IsNullOrWhiteSpace(hd.DonViVanChuyenMacDinh) ? "Nội bộ cửa hàng" : hd.DonViVanChuyenMacDinh);
                            cmd.Parameters.AddWithValue("@Phi", hd.PhiVanChuyenMacDinh);
                            cmd.Parameters.AddWithValue("@GhiChu", "Tạo tự động khi lập hóa đơn");
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (hd.TrangThaiHoaDon == "Hoàn tất")
                    {
                        ActivateWarrantyForInvoiceInTran(hd.SoHoaDon, hd.NgayLap.Date, conn, tran);
                    }

                    tran.Commit();
                    return hd.SoHoaDon;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public static void ActivateWarrantyForInvoiceInTran(string soHoaDon, DateTime ngayKichHoat, SqlConnection conn, SqlTransaction tran)
        {
            var items = new List<Tuple<string, int, int>>();
            string sqlGet = @"SELECT b.MaDongHo, b.SoLuong, d.ThoiHanBaoHanh
                              FROM BAN b
                              INNER JOIN DONGHO d ON d.MaDongHo = b.MaDongHo
                              WHERE b.SoHoaDon = @SoHD";
            using (var cmd = new SqlCommand(sqlGet, conn, tran))
            {
                cmd.Parameters.AddWithValue("@SoHD", soHoaDon);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        items.Add(Tuple.Create(rd.GetString(0), rd.GetInt32(1), rd.GetInt32(2)));
                    }
                }
            }

            foreach (var item in items)
            {
                int existingCount;
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM SOBAOHANH WHERE SoHoaDon = @SoHD AND MaDongHo = @MaDH", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@SoHD", soHoaDon);
                    cmd.Parameters.AddWithValue("@MaDH", item.Item1);
                    existingCount = Convert.ToInt32(cmd.ExecuteScalar());
                }

                for (int i = existingCount; i < item.Item2; i++)
                {
                    string maSBH = DatabaseHelper.GenerateNextCode("SOBAOHANH", "MaSoBaoHanh", "SBH", 3, conn, tran);
                    DateTime hetHan = ngayKichHoat.AddMonths(item.Item3);
                    using (var ins = new SqlCommand(
                        "INSERT INTO SOBAOHANH (MaSoBaoHanh, NgayKichHoat, NgayHetHan, SoHoaDon, MaDongHo) VALUES (@Ma, @KH, @HH, @SoHD, @MaDH)",
                        conn, tran))
                    {
                        ins.Parameters.AddWithValue("@Ma", maSBH);
                        ins.Parameters.AddWithValue("@KH", ngayKichHoat);
                        ins.Parameters.AddWithValue("@HH", hetHan);
                        ins.Parameters.AddWithValue("@SoHD", soHoaDon);
                        ins.Parameters.AddWithValue("@MaDH", item.Item1);
                        ins.ExecuteNonQuery();
                    }
                }
            }
        }

        public int UpdateStatus(string soHoaDon, string trangThaiMoi)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd = new SqlCommand("UPDATE HOADON SET TrangThaiHoaDon = @TT WHERE SoHoaDon = @SoHD", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@TT", trangThaiMoi);
                        cmd.Parameters.AddWithValue("@SoHD", soHoaDon);
                        cmd.ExecuteNonQuery();
                    }

                    if (trangThaiMoi == "Hoàn tất")
                    {
                        ActivateWarrantyForInvoiceInTran(soHoaDon, DateTime.Today, conn, tran);
                    }
                    else if (trangThaiMoi == "Đã hủy")
                    {
                        // Hoàn trả tồn kho bằng cách xóa hoặc giữ lịch sử? Nếu xóa BAN, trigger tự hoàn kho nhưng mất chi tiết.
                        // Ở đồ án thực tế, chỉ cho phép hủy nếu chưa phát sinh bảo hành:
                        using (var cmd = new SqlCommand("DELETE FROM BAN WHERE SoHoaDon = @SoHD", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@SoHD", soHoaDon);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    return 1;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }

    public class PhieuGiaoHangDAL
    {
        public DataTable GetAll(string keyword = "", string trangThai = "")
        {
            string sql = @"SELECT p.MaPhieuGiao, p.SoHoaDon, hd.TongTien, hd.TrangThaiHoaDon,
                                  kh.MaKhachHang, kh.TenKhachHang, kh.SdtKhachHang,
                                  p.MaDiaChi,
                                  (ISNULL(dc.NguoiNhan, kh.TenKhachHang) + N' - ' + dc.TenDiaDiem
                                   + CASE WHEN dc.TinhThanh IS NOT NULL THEN N', ' + dc.TinhThanh ELSE N'' END) AS DiaChiNhan,
                                  p.MaNhanVienGiao, nv.TenNhanVien AS NhanVienGiao,
                                  p.DonViVanChuyen, p.PhiVanChuyen, p.NgayGuiGiao, p.NgayGiaoThanhCong,
                                  p.TrangThaiGiao, p.GhiChuGiao
                           FROM PHIEUGIAOHANG p
                           INNER JOIN HOADON hd ON hd.SoHoaDon = p.SoHoaDon
                           INNER JOIN KHACHHANG kh ON kh.MaKhachHang = hd.MaKhachHang
                           INNER JOIN DIACHIGIAOHANG dc ON dc.MaDiaChi = p.MaDiaChi
                           LEFT JOIN NHANVIEN nv ON nv.MaNhanVien = p.MaNhanVienGiao
                           WHERE (@Kw = N'' OR p.MaPhieuGiao LIKE N'%' + @Kw + N'%'
                                            OR p.SoHoaDon LIKE N'%' + @Kw + N'%'
                                            OR kh.TenKhachHang LIKE N'%' + @Kw + N'%'
                                            OR kh.SdtKhachHang LIKE N'%' + @Kw + N'%')
                             AND (@TT = N'' OR p.TrangThaiGiao = @TT)
                           ORDER BY CASE p.TrangThaiGiao
                                        WHEN N'Chờ điều phối' THEN 1
                                        WHEN N'Đang giao' THEN 2
                                        WHEN N'Giao thất bại' THEN 3
                                        ELSE 4 END, p.MaPhieuGiao DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Kw", keyword ?? string.Empty),
                new SqlParameter("@TT", trangThai ?? string.Empty));
        }

        public int UpdateDelivery(PhieuGiaoHangDTO p)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    string sql = @"UPDATE PHIEUGIAOHANG
                                   SET MaNhanVienGiao = @MaNV,
                                       NgayGuiGiao = @NgayGui,
                                       NgayGiaoThanhCong = @NgayXong,
                                       TrangThaiGiao = @TT,
                                       DonViVanChuyen = @DVVC,
                                       PhiVanChuyen = @Phi,
                                       GhiChuGiao = @GhiChu
                                   WHERE MaPhieuGiao = @MaPGH";
                    using (var cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", DatabaseHelper.DbVal(p.MaNhanVienGiao));
                        cmd.Parameters.AddWithValue("@NgayGui", p.NgayGuiGiao.HasValue ? (object)p.NgayGuiGiao.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@NgayXong", p.NgayGiaoThanhCong.HasValue ? (object)p.NgayGiaoThanhCong.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@TT", p.TrangThaiGiao);
                        cmd.Parameters.AddWithValue("@DVVC", DatabaseHelper.DbVal(p.DonViVanChuyen));
                        cmd.Parameters.AddWithValue("@Phi", p.PhiVanChuyen);
                        cmd.Parameters.AddWithValue("@GhiChu", DatabaseHelper.DbVal(p.GhiChuGiao));
                        cmd.Parameters.AddWithValue("@MaPGH", p.MaPhieuGiao);
                        cmd.ExecuteNonQuery();
                    }

                    if (p.TrangThaiGiao == "Đang giao")
                    {
                        using (var cmd = new SqlCommand("UPDATE HOADON SET TrangThaiHoaDon = N'Đang giao' WHERE SoHoaDon = @SoHD AND TrangThaiHoaDon <> N'Đã hủy'", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@SoHD", p.SoHoaDon);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (p.TrangThaiGiao == "Giao thành công")
                    {
                        using (var cmd = new SqlCommand("UPDATE HOADON SET TrangThaiHoaDon = N'Hoàn tất' WHERE SoHoaDon = @SoHD AND TrangThaiHoaDon <> N'Đã hủy'", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@SoHD", p.SoHoaDon);
                            cmd.ExecuteNonQuery();
                        }

                        DateTime actDate = p.NgayGiaoThanhCong.HasValue ? p.NgayGiaoThanhCong.Value.Date : DateTime.Today;
                        HoaDonDAL.ActivateWarrantyForInvoiceInTran(p.SoHoaDon, actDate, conn, tran);
                    }

                    tran.Commit();
                    return 1;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}
