using System;
using System.Data;
using System.Data.SqlClient;
using QLDongHo.DTO;

namespace QLDongHo.DAL
{
    public class KhachHangDAL
    {
        public DataTable GetAll(string keyword = "")
        {
            string sql = @"SELECT MaKhachHang, TenKhachHang, SdtKhachHang, EmailKhachHang, NgaySinhKH, GioiTinhKH
                           FROM KHACHHANG
                           WHERE (@Kw = N'' OR MaKhachHang LIKE N'%' + @Kw + N'%'
                                            OR TenKhachHang LIKE N'%' + @Kw + N'%'
                                            OR SdtKhachHang LIKE N'%' + @Kw + N'%'
                                            OR EmailKhachHang LIKE N'%' + @Kw + N'%')
                           ORDER BY MaKhachHang";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Kw", keyword ?? string.Empty));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("KHACHHANG", "MaKhachHang", "KH", 2);
        }

        public bool Exists(string maKH)
        {
            var obj = DatabaseHelper.ExecuteScalar("SELECT COUNT(1) FROM KHACHHANG WHERE MaKhachHang = @Ma", new SqlParameter("@Ma", maKH));
            return Convert.ToInt32(obj) > 0;
        }

        public int Insert(KhachHangDTO kh)
        {
            string sql = @"INSERT INTO KHACHHANG (MaKhachHang, TenKhachHang, SdtKhachHang, EmailKhachHang, NgaySinhKH, GioiTinhKH)
                           VALUES (@MaKhachHang, @TenKhachHang, @SdtKhachHang, @EmailKhachHang, @NgaySinhKH, @GioiTinhKH)";
            return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(kh));
        }

        public int Update(KhachHangDTO kh)
        {
            string sql = @"UPDATE KHACHHANG
                           SET TenKhachHang = @TenKhachHang,
                               SdtKhachHang = @SdtKhachHang,
                               EmailKhachHang = @EmailKhachHang,
                               NgaySinhKH = @NgaySinhKH,
                               GioiTinhKH = @GioiTinhKH
                           WHERE MaKhachHang = @MaKhachHang";
            return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(kh));
        }

        public int Delete(string maKH)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM KHACHHANG WHERE MaKhachHang = @Ma", new SqlParameter("@Ma", maKH));
        }

        private static SqlParameter[] BuildParams(KhachHangDTO kh)
        {
            return new[]
            {
                new SqlParameter("@MaKhachHang", kh.MaKhachHang),
                new SqlParameter("@TenKhachHang", kh.TenKhachHang),
                new SqlParameter("@SdtKhachHang", DatabaseHelper.DbVal(kh.SdtKhachHang)),
                new SqlParameter("@EmailKhachHang", DatabaseHelper.DbVal(kh.EmailKhachHang)),
                new SqlParameter("@NgaySinhKH", kh.NgaySinhKH.HasValue ? (object)kh.NgaySinhKH.Value.Date : DBNull.Value),
                new SqlParameter("@GioiTinhKH", DatabaseHelper.DbVal(kh.GioiTinhKH))
            };
        }
    }

    public class DiaChiGiaoHangDAL
    {
        public DataTable GetAll(string maKhachHang = "", string keyword = "")
        {
            string sql = @"SELECT dc.MaDiaChi, dc.MaKhachHang, ISNULL(kh.TenKhachHang, N'(Dùng chung)') AS TenKhachHang,
                                  dc.NguoiNhan, dc.SdtNguoiNhan, dc.TenDiaDiem, dc.KhuToaNha, dc.PhongSo,
                                  dc.PhuongXa, dc.TinhThanh, dc.LaMacDinh,
                                  (dc.TenDiaDiem
                                    + CASE WHEN dc.KhuToaNha IS NOT NULL THEN N', ' + dc.KhuToaNha ELSE N'' END
                                    + CASE WHEN dc.PhongSo IS NOT NULL THEN N', ' + dc.PhongSo ELSE N'' END
                                    + CASE WHEN dc.PhuongXa IS NOT NULL THEN N', ' + dc.PhuongXa ELSE N'' END
                                    + CASE WHEN dc.TinhThanh IS NOT NULL THEN N', ' + dc.TinhThanh ELSE N'' END) AS DiaChiDayDu
                           FROM DIACHIGIAOHANG dc
                           LEFT JOIN KHACHHANG kh ON kh.MaKhachHang = dc.MaKhachHang
                           WHERE (@MaKH = '' OR dc.MaKhachHang = @MaKH OR dc.MaDiaChi = 'DC00')
                             AND (@Kw = N'' OR dc.MaDiaChi LIKE N'%' + @Kw + N'%'
                                            OR dc.TenDiaDiem LIKE N'%' + @Kw + N'%'
                                            OR dc.TinhThanh LIKE N'%' + @Kw + N'%'
                                            OR ISNULL(dc.NguoiNhan, N'') LIKE N'%' + @Kw + N'%'
                                            OR ISNULL(kh.TenKhachHang, N'') LIKE N'%' + @Kw + N'%')
                           ORDER BY CASE WHEN dc.MaDiaChi = 'DC00' THEN 0 ELSE 1 END, dc.LaMacDinh DESC, dc.MaDiaChi";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@MaKH", maKhachHang ?? string.Empty),
                new SqlParameter("@Kw", keyword ?? string.Empty));
        }

        public DataTable GetByCustomerForOrder(string maKhachHang)
        {
            string sql = @"SELECT MaDiaChi,
                                  CASE WHEN MaDiaChi = 'DC00' THEN N'[Tại quầy] Nhận tại cửa hàng'
                                       ELSE (ISNULL(NguoiNhan, N'') + N' - ' + TenDiaDiem
                                             + CASE WHEN KhuToaNha IS NOT NULL THEN N', ' + KhuToaNha ELSE N'' END
                                             + CASE WHEN PhongSo IS NOT NULL THEN N', ' + PhongSo ELSE N'' END
                                             + CASE WHEN PhuongXa IS NOT NULL THEN N', ' + PhuongXa ELSE N'' END
                                             + CASE WHEN TinhThanh IS NOT NULL THEN N', ' + TinhThanh ELSE N'' END)
                                  END AS HienThiDiaChi
                           FROM DIACHIGIAOHANG
                           WHERE MaKhachHang = @MaKH OR MaDiaChi = 'DC00'
                           ORDER BY LaMacDinh DESC, CASE WHEN MaDiaChi = 'DC00' THEN 1 ELSE 0 END, MaDiaChi";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@MaKH", maKhachHang ?? string.Empty));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("DIACHIGIAOHANG", "MaDiaChi", "DC", 2);
        }

        public bool Exists(string maDC)
        {
            var obj = DatabaseHelper.ExecuteScalar("SELECT COUNT(1) FROM DIACHIGIAOHANG WHERE MaDiaChi = @Ma", new SqlParameter("@Ma", maDC));
            return Convert.ToInt32(obj) > 0;
        }

        public int Insert(DiaChiGiaoHangDTO dc)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    if (dc.LaMacDinh && !string.IsNullOrWhiteSpace(dc.MaKhachHang))
                    {
                        using (var resetCmd = new SqlCommand("UPDATE DIACHIGIAOHANG SET LaMacDinh = 0 WHERE MaKhachHang = @MaKH", conn, tran))
                        {
                            resetCmd.Parameters.AddWithValue("@MaKH", dc.MaKhachHang);
                            resetCmd.ExecuteNonQuery();
                        }
                    }

                    string sql = @"INSERT INTO DIACHIGIAOHANG
                                   (MaDiaChi, MaKhachHang, NguoiNhan, SdtNguoiNhan, TinhThanh, PhuongXa, TenDiaDiem, KhuToaNha, PhongSo, LaMacDinh)
                                   VALUES
                                   (@MaDiaChi, @MaKhachHang, @NguoiNhan, @SdtNguoiNhan, @TinhThanh, @PhuongXa, @TenDiaDiem, @KhuToaNha, @PhongSo, @LaMacDinh)";
                    using (var cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddRange(BuildParams(dc));
                        int rows = cmd.ExecuteNonQuery();
                        tran.Commit();
                        return rows;
                    }
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public int Update(DiaChiGiaoHangDTO dc)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    if (dc.LaMacDinh && !string.IsNullOrWhiteSpace(dc.MaKhachHang))
                    {
                        using (var resetCmd = new SqlCommand("UPDATE DIACHIGIAOHANG SET LaMacDinh = 0 WHERE MaKhachHang = @MaKH", conn, tran))
                        {
                            resetCmd.Parameters.AddWithValue("@MaKH", dc.MaKhachHang);
                            resetCmd.ExecuteNonQuery();
                        }
                    }

                    string sql = @"UPDATE DIACHIGIAOHANG
                                   SET MaKhachHang = @MaKhachHang,
                                       NguoiNhan = @NguoiNhan,
                                       SdtNguoiNhan = @SdtNguoiNhan,
                                       TinhThanh = @TinhThanh,
                                       PhuongXa = @PhuongXa,
                                       TenDiaDiem = @TenDiaDiem,
                                       KhuToaNha = @KhuToaNha,
                                       PhongSo = @PhongSo,
                                       LaMacDinh = @LaMacDinh
                                   WHERE MaDiaChi = @MaDiaChi";
                    using (var cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddRange(BuildParams(dc));
                        int rows = cmd.ExecuteNonQuery();
                        tran.Commit();
                        return rows;
                    }
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public int Delete(string maDiaChi)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM DIACHIGIAOHANG WHERE MaDiaChi = @Ma", new SqlParameter("@Ma", maDiaChi));
        }

        private static SqlParameter[] BuildParams(DiaChiGiaoHangDTO dc)
        {
            return new[]
            {
                new SqlParameter("@MaDiaChi", dc.MaDiaChi),
                new SqlParameter("@MaKhachHang", DatabaseHelper.DbVal(dc.MaKhachHang)),
                new SqlParameter("@NguoiNhan", DatabaseHelper.DbVal(dc.NguoiNhan)),
                new SqlParameter("@SdtNguoiNhan", DatabaseHelper.DbVal(dc.SdtNguoiNhan)),
                new SqlParameter("@TinhThanh", DatabaseHelper.DbVal(dc.TinhThanh)),
                new SqlParameter("@PhuongXa", DatabaseHelper.DbVal(dc.PhuongXa)),
                new SqlParameter("@TenDiaDiem", dc.TenDiaDiem),
                new SqlParameter("@KhuToaNha", DatabaseHelper.DbVal(dc.KhuToaNha)),
                new SqlParameter("@PhongSo", DatabaseHelper.DbVal(dc.PhongSo)),
                new SqlParameter("@LaMacDinh", dc.LaMacDinh)
            };
        }
    }
}
