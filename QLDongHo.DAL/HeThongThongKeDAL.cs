using System;
using System.Data;
using System.Data.SqlClient;
using QLDongHo.DTO;

namespace QLDongHo.DAL
{
    public class NhanVienDAL
    {
        public DataTable GetAll(string keyword = "")
        {
            string sql = @"SELECT nv.MaNhanVien, nv.TenNhanVien, nv.ChucVu, nv.PhongBan,
                                  nv.SdtNhanVien, nv.EmailNhanVien, nv.NgayVaoLam,
                                  tk.TenDangNhap, tk.VaiTro, tk.TrangThai
                           FROM NHANVIEN nv
                           LEFT JOIN TAIKHOAN tk ON tk.MaNhanVien = nv.MaNhanVien
                           WHERE (@Kw = N'' OR nv.MaNhanVien LIKE N'%' + @Kw + N'%'
                                            OR nv.TenNhanVien LIKE N'%' + @Kw + N'%'
                                            OR ISNULL(nv.ChucVu, N'') LIKE N'%' + @Kw + N'%')
                           ORDER BY nv.MaNhanVien";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Kw", keyword ?? string.Empty));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("NHANVIEN", "MaNhanVien", "NV", 2);
        }

        public bool Exists(string maNV)
        {
            var obj = DatabaseHelper.ExecuteScalar("SELECT COUNT(1) FROM NHANVIEN WHERE MaNhanVien = @Ma", new SqlParameter("@Ma", maNV));
            return Convert.ToInt32(obj) > 0;
        }

        public int Insert(NhanVienDTO nv, TaiKhoanDTO tk = null)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    string sql = @"INSERT INTO NHANVIEN (MaNhanVien, TenNhanVien, ChucVu, PhongBan, SdtNhanVien, EmailNhanVien, NgayVaoLam)
                                   VALUES (@Ma, @Ten, @ChucVu, @PhongBan, @Sdt, @Email, @NgayVao)";
                    using (var cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Ma", nv.MaNhanVien);
                        cmd.Parameters.AddWithValue("@Ten", nv.TenNhanVien);
                        cmd.Parameters.AddWithValue("@ChucVu", DatabaseHelper.DbVal(nv.ChucVu));
                        cmd.Parameters.AddWithValue("@PhongBan", DatabaseHelper.DbVal(nv.PhongBan));
                        cmd.Parameters.AddWithValue("@Sdt", DatabaseHelper.DbVal(nv.SdtNhanVien));
                        cmd.Parameters.AddWithValue("@Email", DatabaseHelper.DbVal(nv.EmailNhanVien));
                        cmd.Parameters.AddWithValue("@NgayVao", nv.NgayVaoLam.HasValue ? (object)nv.NgayVaoLam.Value.Date : DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    if (tk != null && !string.IsNullOrWhiteSpace(tk.TenDangNhap))
                    {
                        string sqlTK = @"INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, TrangThai, MaNhanVien)
                                         VALUES (@User, @Pass, @Role, @Status, @MaNV)";
                        using (var cmd = new SqlCommand(sqlTK, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@User", tk.TenDangNhap);
                            cmd.Parameters.AddWithValue("@Pass", string.IsNullOrWhiteSpace(tk.MatKhau) ? "123456" : tk.MatKhau);
                            cmd.Parameters.AddWithValue("@Role", string.IsNullOrWhiteSpace(tk.VaiTro) ? "NhanVien" : tk.VaiTro);
                            cmd.Parameters.AddWithValue("@Status", tk.TrangThai);
                            cmd.Parameters.AddWithValue("@MaNV", nv.MaNhanVien);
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

        public int Update(NhanVienDTO nv, TaiKhoanDTO tk = null)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    string sql = @"UPDATE NHANVIEN
                                   SET TenNhanVien = @Ten, ChucVu = @ChucVu, PhongBan = @PhongBan,
                                       SdtNhanVien = @Sdt, EmailNhanVien = @Email, NgayVaoLam = @NgayVao
                                   WHERE MaNhanVien = @Ma";
                    using (var cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Ma", nv.MaNhanVien);
                        cmd.Parameters.AddWithValue("@Ten", nv.TenNhanVien);
                        cmd.Parameters.AddWithValue("@ChucVu", DatabaseHelper.DbVal(nv.ChucVu));
                        cmd.Parameters.AddWithValue("@PhongBan", DatabaseHelper.DbVal(nv.PhongBan));
                        cmd.Parameters.AddWithValue("@Sdt", DatabaseHelper.DbVal(nv.SdtNhanVien));
                        cmd.Parameters.AddWithValue("@Email", DatabaseHelper.DbVal(nv.EmailNhanVien));
                        cmd.Parameters.AddWithValue("@NgayVao", nv.NgayVaoLam.HasValue ? (object)nv.NgayVaoLam.Value.Date : DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    if (tk != null && !string.IsNullOrWhiteSpace(tk.TenDangNhap))
                    {
                        int exists;
                        using (var chk = new SqlCommand("SELECT COUNT(1) FROM TAIKHOAN WHERE MaNhanVien = @MaNV", conn, tran))
                        {
                            chk.Parameters.AddWithValue("@MaNV", nv.MaNhanVien);
                            exists = Convert.ToInt32(chk.ExecuteScalar());
                        }

                        if (exists > 0)
                        {
                            string sqlTK = @"UPDATE TAIKHOAN
                                             SET TenDangNhap = @User, VaiTro = @Role, TrangThai = @Status
                                                 " + (string.IsNullOrWhiteSpace(tk.MatKhau) ? "" : ", MatKhau = @Pass ") + @"
                                             WHERE MaNhanVien = @MaNV";
                            using (var cmd = new SqlCommand(sqlTK, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@User", tk.TenDangNhap);
                                cmd.Parameters.AddWithValue("@Role", tk.VaiTro);
                                cmd.Parameters.AddWithValue("@Status", tk.TrangThai);
                                cmd.Parameters.AddWithValue("@MaNV", nv.MaNhanVien);
                                if (!string.IsNullOrWhiteSpace(tk.MatKhau))
                                    cmd.Parameters.AddWithValue("@Pass", tk.MatKhau);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string sqlTK = @"INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, TrangThai, MaNhanVien)
                                             VALUES (@User, @Pass, @Role, @Status, @MaNV)";
                            using (var cmd = new SqlCommand(sqlTK, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@User", tk.TenDangNhap);
                                cmd.Parameters.AddWithValue("@Pass", string.IsNullOrWhiteSpace(tk.MatKhau) ? "123456" : tk.MatKhau);
                                cmd.Parameters.AddWithValue("@Role", tk.VaiTro);
                                cmd.Parameters.AddWithValue("@Status", tk.TrangThai);
                                cmd.Parameters.AddWithValue("@MaNV", nv.MaNhanVien);
                                cmd.ExecuteNonQuery();
                            }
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

        public int Delete(string maNV)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    using (var cmdTK = new SqlCommand("DELETE FROM TAIKHOAN WHERE MaNhanVien = @Ma", conn, tran))
                    {
                        cmdTK.Parameters.AddWithValue("@Ma", maNV);
                        cmdTK.ExecuteNonQuery();
                    }
                    using (var cmdNV = new SqlCommand("DELETE FROM NHANVIEN WHERE MaNhanVien = @Ma", conn, tran))
                    {
                        cmdNV.Parameters.AddWithValue("@Ma", maNV);
                        int rows = cmdNV.ExecuteNonQuery();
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
    }

    public class TaiKhoanDAL
    {
        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"SELECT tk.TenDangNhap, tk.VaiTro, tk.TrangThai, tk.MaNhanVien, nv.TenNhanVien, nv.ChucVu
                           FROM TAIKHOAN tk
                           INNER JOIN NHANVIEN nv ON nv.MaNhanVien = tk.MaNhanVien
                           WHERE tk.TenDangNhap = @User AND tk.MatKhau = @Pass";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@User", tenDangNhap),
                new SqlParameter("@Pass", matKhau));

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new TaiKhoanDTO
            {
                TenDangNhap = r["TenDangNhap"].ToString(),
                VaiTro = r["VaiTro"].ToString(),
                TrangThai = Convert.ToBoolean(r["TrangThai"]),
                MaNhanVien = r["MaNhanVien"].ToString(),
                TenNhanVien = r["TenNhanVien"].ToString(),
                ChucVu = r["ChucVu"] == DBNull.Value ? "" : r["ChucVu"].ToString()
            };
        }

        public int DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            string sql = @"UPDATE TAIKHOAN
                           SET MatKhau = @NewPass
                           WHERE TenDangNhap = @User AND MatKhau = @OldPass";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@NewPass", matKhauMoi),
                new SqlParameter("@User", tenDangNhap),
                new SqlParameter("@OldPass", matKhauCu));
        }
    }

    public class ThongKeDAL
    {
        public DataTable GetDoanhThuTheoQuy(int nam)
        {
            return DatabaseHelper.ExecuteProcedure("sp_ThongKeDoanhThuTheoQuy",
                new SqlParameter("@Nam", nam));
        }

        public DataTable GetDoanhThuTheoThang(int nam)
        {
            return DatabaseHelper.ExecuteProcedure("sp_ThongKeDoanhThuTheoThang",
                new SqlParameter("@Nam", nam));
        }

        public DataTable GetSanPhamBanChay(int nam, int? quy, int topN = 10)
        {
            return DatabaseHelper.ExecuteProcedure("sp_ThongKeSanPhamBanChay",
                new SqlParameter("@Nam", nam),
                new SqlParameter("@Quy", quy.HasValue ? (object)quy.Value : DBNull.Value),
                new SqlParameter("@TopN", topN));
        }

        public DataTable GetBaoCaoKeToan(int nam, int? quy)
        {
            return DatabaseHelper.ExecuteProcedure("sp_BaoCaoKeToan",
                new SqlParameter("@Nam", nam),
                new SqlParameter("@Quy", quy.HasValue ? (object)quy.Value : DBNull.Value));
        }

        public DataTable GetDashboardSummary()
        {
            string sql = @"SELECT
                            (SELECT COUNT(1) FROM DONGHO) AS TongMauDongHo,
                            (SELECT ISNULL(SUM(SoLuongTon), 0) FROM DONGHO) AS TongTonKho,
                            (SELECT COUNT(1) FROM KHACHHANG) AS TongKhachHang,
                            (SELECT COUNT(1) FROM DONDATHANG WHERE TrangThaiDon IN (N'Chờ xác nhận', N'Đã xác nhận')) AS DonChoXuLy,
                            (SELECT COUNT(1) FROM PHIEUGIAOHANG WHERE TrangThaiGiao IN (N'Chờ điều phối', N'Đang giao')) AS PhieuDangGiao,
                            (SELECT ISNULL(SUM(TongTien), 0) FROM HOADON WHERE TrangThaiHoaDon <> N'Đã hủy' AND YEAR(NgayLap) = YEAR(GETDATE())) AS DoanhThuNamNay";
            return DatabaseHelper.ExecuteQuery(sql);
        }
    }
}
