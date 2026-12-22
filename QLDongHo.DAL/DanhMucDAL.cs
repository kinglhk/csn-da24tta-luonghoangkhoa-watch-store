using System;
using System.Data;
using System.Data.SqlClient;
using QLDongHo.DTO;

namespace QLDongHo.DAL
{
    public class NhaCungCapDAL
    {
        public DataTable GetAll(string keyword = "")
        {
            string sql = @"SELECT MaNCC, TenNCC, DiaChiNCC, SdtNCC, EmailNCC, MaSoThue
                           FROM NHACUNGCAP
                           WHERE (@Kw = N'' OR MaNCC LIKE N'%' + @Kw + N'%' OR TenNCC LIKE N'%' + @Kw + N'%' OR SdtNCC LIKE N'%' + @Kw + N'%')
                           ORDER BY MaNCC";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Kw", keyword ?? string.Empty));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("NHACUNGCAP", "MaNCC", "NCC", 2);
        }

        public bool Exists(string maNCC)
        {
            var obj = DatabaseHelper.ExecuteScalar("SELECT COUNT(1) FROM NHACUNGCAP WHERE MaNCC = @Ma", new SqlParameter("@Ma", maNCC));
            return Convert.ToInt32(obj) > 0;
        }

        public int Insert(NhaCungCapDTO ncc)
        {
            string sql = @"INSERT INTO NHACUNGCAP (MaNCC, TenNCC, DiaChiNCC, SdtNCC, EmailNCC, MaSoThue)
                           VALUES (@MaNCC, @TenNCC, @DiaChiNCC, @SdtNCC, @EmailNCC, @MaSoThue)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaNCC", ncc.MaNCC),
                new SqlParameter("@TenNCC", ncc.TenNCC),
                new SqlParameter("@DiaChiNCC", DatabaseHelper.DbVal(ncc.DiaChiNCC)),
                new SqlParameter("@SdtNCC", DatabaseHelper.DbVal(ncc.SdtNCC)),
                new SqlParameter("@EmailNCC", DatabaseHelper.DbVal(ncc.EmailNCC)),
                new SqlParameter("@MaSoThue", DatabaseHelper.DbVal(ncc.MaSoThue)));
        }

        public int Update(NhaCungCapDTO ncc)
        {
            string sql = @"UPDATE NHACUNGCAP
                           SET TenNCC = @TenNCC, DiaChiNCC = @DiaChiNCC, SdtNCC = @SdtNCC, EmailNCC = @EmailNCC, MaSoThue = @MaSoThue
                           WHERE MaNCC = @MaNCC";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaNCC", ncc.MaNCC),
                new SqlParameter("@TenNCC", ncc.TenNCC),
                new SqlParameter("@DiaChiNCC", DatabaseHelper.DbVal(ncc.DiaChiNCC)),
                new SqlParameter("@SdtNCC", DatabaseHelper.DbVal(ncc.SdtNCC)),
                new SqlParameter("@EmailNCC", DatabaseHelper.DbVal(ncc.EmailNCC)),
                new SqlParameter("@MaSoThue", DatabaseHelper.DbVal(ncc.MaSoThue)));
        }

        public int Delete(string maNCC)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM NHACUNGCAP WHERE MaNCC = @MaNCC", new SqlParameter("@MaNCC", maNCC));
        }
    }

    public class NhanHieuDAL
    {
        public DataTable GetAll(string keyword = "")
        {
            string sql = @"SELECT MaNhanHieu, TenNhanHieu, XuatXu, MoTaNhanHieu
                           FROM NHANHIEU
                           WHERE (@Kw = N'' OR MaNhanHieu LIKE N'%' + @Kw + N'%' OR TenNhanHieu LIKE N'%' + @Kw + N'%' OR XuatXu LIKE N'%' + @Kw + N'%')
                           ORDER BY MaNhanHieu";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Kw", keyword ?? string.Empty));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("NHANHIEU", "MaNhanHieu", "NH", 2);
        }

        public bool Exists(string maNH)
        {
            var obj = DatabaseHelper.ExecuteScalar("SELECT COUNT(1) FROM NHANHIEU WHERE MaNhanHieu = @Ma", new SqlParameter("@Ma", maNH));
            return Convert.ToInt32(obj) > 0;
        }

        public int Insert(NhanHieuDTO nh)
        {
            string sql = @"INSERT INTO NHANHIEU (MaNhanHieu, TenNhanHieu, XuatXu, MoTaNhanHieu)
                           VALUES (@MaNhanHieu, @TenNhanHieu, @XuatXu, @MoTaNhanHieu)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaNhanHieu", nh.MaNhanHieu),
                new SqlParameter("@TenNhanHieu", nh.TenNhanHieu),
                new SqlParameter("@XuatXu", DatabaseHelper.DbVal(nh.XuatXu)),
                new SqlParameter("@MoTaNhanHieu", DatabaseHelper.DbVal(nh.MoTaNhanHieu)));
        }

        public int Update(NhanHieuDTO nh)
        {
            string sql = @"UPDATE NHANHIEU
                           SET TenNhanHieu = @TenNhanHieu, XuatXu = @XuatXu, MoTaNhanHieu = @MoTaNhanHieu
                           WHERE MaNhanHieu = @MaNhanHieu";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaNhanHieu", nh.MaNhanHieu),
                new SqlParameter("@TenNhanHieu", nh.TenNhanHieu),
                new SqlParameter("@XuatXu", DatabaseHelper.DbVal(nh.XuatXu)),
                new SqlParameter("@MoTaNhanHieu", DatabaseHelper.DbVal(nh.MoTaNhanHieu)));
        }

        public int Delete(string maNH)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM NHANHIEU WHERE MaNhanHieu = @Ma", new SqlParameter("@Ma", maNH));
        }
    }

    public class DongHoDAL
    {
        public DataTable GetAll(string keyword = "")
        {
            string sql = @"SELECT d.MaDongHo, d.TenDongHo, d.GiaBan, d.SoLuongTon, d.ThoiHanBaoHanh,
                                  d.MaNhanHieu, nh.TenNhanHieu, d.MaNCC, ncc.TenNCC,
                                  d.DuongKinhMat, d.ChatLieuDay, d.DoChiuNuoc, d.MoTaDongHo, d.HinhAnh
                           FROM DONGHO d
                           INNER JOIN NHANHIEU nh ON nh.MaNhanHieu = d.MaNhanHieu
                           INNER JOIN NHACUNGCAP ncc ON ncc.MaNCC = d.MaNCC
                           WHERE (@Kw = N'' OR d.MaDongHo LIKE N'%' + @Kw + N'%'
                                            OR d.TenDongHo LIKE N'%' + @Kw + N'%'
                                            OR nh.TenNhanHieu LIKE N'%' + @Kw + N'%'
                                            OR ncc.TenNCC LIKE N'%' + @Kw + N'%')
                           ORDER BY d.MaDongHo";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Kw", keyword ?? string.Empty));
        }

        public string GenerateCode()
        {
            return DatabaseHelper.GenerateNextCode("DONGHO", "MaDongHo", "DH", 3);
        }

        public bool Exists(string maDongHo)
        {
            var obj = DatabaseHelper.ExecuteScalar("SELECT COUNT(1) FROM DONGHO WHERE MaDongHo = @Ma", new SqlParameter("@Ma", maDongHo));
            return Convert.ToInt32(obj) > 0;
        }

        public int Insert(DongHoDTO dh)
        {
            string sql = @"INSERT INTO DONGHO
                           (MaDongHo, TenDongHo, GiaBan, SoLuongTon, MoTaDongHo, DuongKinhMat, ChatLieuDay, DoChiuNuoc, HinhAnh, ThoiHanBaoHanh, MaNhanHieu, MaNCC)
                           VALUES
                           (@MaDongHo, @TenDongHo, @GiaBan, @SoLuongTon, @MoTaDongHo, @DuongKinhMat, @ChatLieuDay, @DoChiuNuoc, @HinhAnh, @ThoiHanBaoHanh, @MaNhanHieu, @MaNCC)";
            return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(dh));
        }

        public int Update(DongHoDTO dh)
        {
            string sql = @"UPDATE DONGHO
                           SET TenDongHo = @TenDongHo,
                               GiaBan = @GiaBan,
                               SoLuongTon = @SoLuongTon,
                               MoTaDongHo = @MoTaDongHo,
                               DuongKinhMat = @DuongKinhMat,
                               ChatLieuDay = @ChatLieuDay,
                               DoChiuNuoc = @DoChiuNuoc,
                               HinhAnh = @HinhAnh,
                               ThoiHanBaoHanh = @ThoiHanBaoHanh,
                               MaNhanHieu = @MaNhanHieu,
                               MaNCC = @MaNCC
                           WHERE MaDongHo = @MaDongHo";
            return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(dh));
        }

        public int Delete(string maDongHo)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM DONGHO WHERE MaDongHo = @Ma", new SqlParameter("@Ma", maDongHo));
        }

        private static SqlParameter[] BuildParams(DongHoDTO dh)
        {
            return new[]
            {
                new SqlParameter("@MaDongHo", dh.MaDongHo),
                new SqlParameter("@TenDongHo", dh.TenDongHo),
                new SqlParameter("@GiaBan", dh.GiaBan),
                new SqlParameter("@SoLuongTon", dh.SoLuongTon),
                new SqlParameter("@MoTaDongHo", DatabaseHelper.DbVal(dh.MoTaDongHo)),
                new SqlParameter("@DuongKinhMat", dh.DuongKinhMat.HasValue ? (object)dh.DuongKinhMat.Value : DBNull.Value),
                new SqlParameter("@ChatLieuDay", DatabaseHelper.DbVal(dh.ChatLieuDay)),
                new SqlParameter("@DoChiuNuoc", DatabaseHelper.DbVal(dh.DoChiuNuoc)),
                new SqlParameter("@HinhAnh", DatabaseHelper.DbVal(dh.HinhAnh)),
                new SqlParameter("@ThoiHanBaoHanh", dh.ThoiHanBaoHanh),
                new SqlParameter("@MaNhanHieu", dh.MaNhanHieu),
                new SqlParameter("@MaNCC", dh.MaNCC)
            };
        }
    }
}
