/* =====================================================================
   CSDL CHÍNH THỨC: QLDongHo - HỆ THỐNG QUẢN LÝ CỬA HÀNG BÁN ĐỒNG HỒ
   Chạy trên Microsoft SQL Server (SSMS 2016 trở lên).
   Đồng bộ đầy đủ theo:
     - Đề cương chi tiết Đồ án cơ sở ngành (3-Tier Architecture)
     - Sơ đồ ERD v8 (10 thực thể cốt lõi)
     - Biểu đồ Phân rã Chức năng (FHD 1.x - 4.x)
     - Biểu đồ Use Case Tổng quát (Nhân viên cửa hàng / Quản lý)

   LƯU Ý: Chạy lại toàn bộ file sẽ XÓA và tạo lại các bảng.
   ===================================================================== */

IF DB_ID(N'QLDongHo') IS NULL
BEGIN
    CREATE DATABASE QLDongHo;
END
GO

USE QLDongHo;
GO

/* =====================================================================
   1. XÓA TRIGGER, PROC, VIEW, BẢNG CŨ (THEO THỨ TỰ KHÓA NGOẠI)
   ===================================================================== */
IF OBJECT_ID(N'TRG_BAN_CapNhatTonKhoVaTongTien', N'TR') IS NOT NULL
    DROP TRIGGER TRG_BAN_CapNhatTonKhoVaTongTien;
GO

IF OBJECT_ID(N'sp_ThongKeDoanhThuTheoQuy', N'P') IS NOT NULL DROP PROCEDURE sp_ThongKeDoanhThuTheoQuy;
IF OBJECT_ID(N'sp_ThongKeDoanhThuTheoThang', N'P') IS NOT NULL DROP PROCEDURE sp_ThongKeDoanhThuTheoThang;
IF OBJECT_ID(N'sp_ThongKeSanPhamBanChay', N'P') IS NOT NULL DROP PROCEDURE sp_ThongKeSanPhamBanChay;
IF OBJECT_ID(N'sp_BaoCaoKeToan', N'P') IS NOT NULL DROP PROCEDURE sp_BaoCaoKeToan;
GO

IF OBJECT_ID(N'NHATKYCSKH', N'U')        IS NOT NULL DROP TABLE NHATKYCSKH;
IF OBJECT_ID(N'LICHSUBAOHANH', N'U')     IS NOT NULL DROP TABLE LICHSUBAOHANH;
IF OBJECT_ID(N'SOBAOHANH', N'U')         IS NOT NULL DROP TABLE SOBAOHANH;
IF OBJECT_ID(N'PHIEUGIAOHANG', N'U')     IS NOT NULL DROP TABLE PHIEUGIAOHANG;
IF OBJECT_ID(N'BAN', N'U')               IS NOT NULL DROP TABLE BAN;
IF OBJECT_ID(N'HOADON', N'U')            IS NOT NULL DROP TABLE HOADON;
IF OBJECT_ID(N'CHITIETDONDATHANG', N'U') IS NOT NULL DROP TABLE CHITIETDONDATHANG;
IF OBJECT_ID(N'DONDATHANG', N'U')        IS NOT NULL DROP TABLE DONDATHANG;
IF OBJECT_ID(N'TAIKHOAN', N'U')          IS NOT NULL DROP TABLE TAIKHOAN;
IF OBJECT_ID(N'DONGHO', N'U')            IS NOT NULL DROP TABLE DONGHO;
IF OBJECT_ID(N'DIACHIGIAOHANG', N'U')    IS NOT NULL DROP TABLE DIACHIGIAOHANG;
IF OBJECT_ID(N'KHACHHANG', N'U')         IS NOT NULL DROP TABLE KHACHHANG;
IF OBJECT_ID(N'NHANVIEN', N'U')          IS NOT NULL DROP TABLE NHANVIEN;
IF OBJECT_ID(N'NHANHIEU', N'U')          IS NOT NULL DROP TABLE NHANHIEU;
IF OBJECT_ID(N'NHACUNGCAP', N'U')        IS NOT NULL DROP TABLE NHACUNGCAP;
GO

/* =====================================================================
   2. NHÓM BẢNG DANH MỤC (FHD 1.x & 2.1, 2.2)
   ===================================================================== */

-- 1.3 Nhà cung cấp
CREATE TABLE NHACUNGCAP (
    MaNCC       VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenNCC      NVARCHAR(100) NOT NULL,
    DiaChiNCC   NVARCHAR(200) NULL,
    SdtNCC      VARCHAR(15)   NULL,
    EmailNCC    VARCHAR(100)  NULL,
    MaSoThue    VARCHAR(20)   NULL
);

-- 1.2 Nhãn hiệu
CREATE TABLE NHANHIEU (
    MaNhanHieu    VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenNhanHieu   NVARCHAR(50)  NOT NULL,
    XuatXu        NVARCHAR(50)  NULL,
    MoTaNhanHieu  NVARCHAR(300) NULL
);

-- 1.1 Đồng hồ
CREATE TABLE DONGHO (
    MaDongHo        VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenDongHo       NVARCHAR(100) NOT NULL,
    GiaBan          DECIMAL(18,0) NOT NULL CHECK (GiaBan > 0),
    SoLuongTon      INT           NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    MoTaDongHo      NVARCHAR(500) NULL,
    DuongKinhMat    DECIMAL(4,1)  NULL CHECK (DuongKinhMat IS NULL OR DuongKinhMat > 0), -- mm
    ChatLieuDay     NVARCHAR(50)  NULL,
    DoChiuNuoc      NVARCHAR(30)  NULL,
    HinhAnh         NVARCHAR(260) NULL,
    ThoiHanBaoHanh  INT           NOT NULL DEFAULT 12 CHECK (ThoiHanBaoHanh >= 0), -- tháng
    MaNhanHieu      VARCHAR(10)   NOT NULL,
    MaNCC           VARCHAR(10)   NOT NULL,
    CONSTRAINT FK_DONGHO_NHANHIEU FOREIGN KEY (MaNhanHieu) REFERENCES NHANHIEU(MaNhanHieu),
    CONSTRAINT FK_DONGHO_NHACUNGCAP FOREIGN KEY (MaNCC) REFERENCES NHACUNGCAP(MaNCC)
);

-- 2.1 Hồ sơ thông tin Khách hàng
CREATE TABLE KHACHHANG (
    MaKhachHang     VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenKhachHang    NVARCHAR(100) NOT NULL,
    SdtKhachHang    VARCHAR(15)   NULL,
    EmailKhachHang  VARCHAR(100)  NULL,
    NgaySinhKH      DATE          NULL,
    GioiTinhKH      NVARCHAR(10)  NULL CHECK (GioiTinhKH IS NULL OR GioiTinhKH IN (N'Nam', N'Nữ', N'Khác'))
);

-- 2.2 Sổ địa chỉ giao hàng (gắn với Khách hàng; MaKhachHang NULL cho DC00 - Nhận tại cửa hàng)
CREATE TABLE DIACHIGIAOHANG (
    MaDiaChi     VARCHAR(10)   NOT NULL PRIMARY KEY,
    MaKhachHang  VARCHAR(10)   NULL,
    NguoiNhan    NVARCHAR(100) NULL,
    SdtNguoiNhan VARCHAR(15)   NULL,
    TinhThanh    NVARCHAR(50)  NULL,
    PhuongXa     NVARCHAR(50)  NULL,
    TenDiaDiem   NVARCHAR(100) NOT NULL,
    KhuToaNha    NVARCHAR(50)  NULL,
    PhongSo      NVARCHAR(30)  NULL,
    LaMacDinh    BIT           NOT NULL DEFAULT 0,
    CONSTRAINT FK_DIACHI_KHACHHANG FOREIGN KEY (MaKhachHang) REFERENCES KHACHHANG(MaKhachHang)
);

-- Nhân viên & Tài khoản phân quyền (Use Case: Nhân viên cửa hàng / Quản lý)
CREATE TABLE NHANVIEN (
    MaNhanVien     VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenNhanVien    NVARCHAR(100) NOT NULL,
    ChucVu         NVARCHAR(50)  NULL,
    PhongBan       NVARCHAR(50)  NULL,
    SdtNhanVien    VARCHAR(15)   NULL,
    EmailNhanVien  VARCHAR(100)  NULL,
    NgayVaoLam     DATE          NULL
);

CREATE TABLE TAIKHOAN (
    TenDangNhap  VARCHAR(50)  NOT NULL PRIMARY KEY,
    MatKhau      VARCHAR(100) NOT NULL,
    VaiTro       NVARCHAR(30) NOT NULL CHECK (VaiTro IN (N'QuanLy', N'NhanVien')),
    TrangThai    BIT          NOT NULL DEFAULT 1,
    MaNhanVien   VARCHAR(10)  NOT NULL UNIQUE,
    CONSTRAINT FK_TAIKHOAN_NHANVIEN FOREIGN KEY (MaNhanVien) REFERENCES NHANVIEN(MaNhanVien)
);

/* =====================================================================
   3. NHÓM BẢNG GIAO DỊCH & BÁN HÀNG (FHD 3.1, 3.2, 3.3)
   ===================================================================== */

-- 3.1 Tiếp nhận đơn đặt hàng (Trực tiếp / Điện thoại)
CREATE TABLE DONDATHANG (
    MaDonHang     VARCHAR(10)   NOT NULL PRIMARY KEY,
    NgayDat       DATETIME      NOT NULL DEFAULT GETDATE(),
    KenhDatHang   NVARCHAR(30)  NOT NULL DEFAULT N'Trực tiếp'
                  CHECK (KenhDatHang IN (N'Trực tiếp', N'Điện thoại')),
    TrangThaiDon  NVARCHAR(30)  NOT NULL DEFAULT N'Chờ xác nhận'
                  CHECK (TrangThaiDon IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đã lập hóa đơn', N'Đã hủy')),
    GhiChu        NVARCHAR(300) NULL,
    MaKhachHang   VARCHAR(10)   NOT NULL,
    MaDiaChi      VARCHAR(10)   NOT NULL,
    MaNhanVien    VARCHAR(10)   NOT NULL,
    CONSTRAINT FK_DDH_KHACHHANG FOREIGN KEY (MaKhachHang) REFERENCES KHACHHANG(MaKhachHang),
    CONSTRAINT FK_DDH_DIACHI    FOREIGN KEY (MaDiaChi)    REFERENCES DIACHIGIAOHANG(MaDiaChi),
    CONSTRAINT FK_DDH_NHANVIEN  FOREIGN KEY (MaNhanVien)  REFERENCES NHANVIEN(MaNhanVien)
);

CREATE TABLE CHITIETDONDATHANG (
    MaDonHang      VARCHAR(10)   NOT NULL,
    MaDongHo       VARCHAR(10)   NOT NULL,
    SoLuong        INT           NOT NULL CHECK (SoLuong > 0),
    DonGiaDuKien   DECIMAL(18,0) NOT NULL CHECK (DonGiaDuKien > 0),
    PRIMARY KEY (MaDonHang, MaDongHo),
    CONSTRAINT FK_CTDDH_DDH    FOREIGN KEY (MaDonHang) REFERENCES DONDATHANG(MaDonHang) ON DELETE CASCADE,
    CONSTRAINT FK_CTDDH_DONGHO FOREIGN KEY (MaDongHo)  REFERENCES DONGHO(MaDongHo)
);

-- 3.2 Hóa đơn thanh toán (ERD v8: HOADON + liên kết tùy chọn từ DONDATHANG)
CREATE TABLE HOADON (
    SoHoaDon             VARCHAR(10)   NOT NULL PRIMARY KEY,
    NgayLap              DATETIME      NOT NULL DEFAULT GETDATE(),
    PhuongThucThanhToan  NVARCHAR(30)  NOT NULL
                         CHECK (PhuongThucThanhToan IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ')),
    TrangThaiHoaDon      NVARCHAR(30)  NOT NULL DEFAULT N'Hoàn tất'
                         CHECK (TrangThaiHoaDon IN (N'Chờ thanh toán', N'Đang giao', N'Hoàn tất', N'Đã hủy')),
    TongTien             DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
    MaKhachHang          VARCHAR(10)   NOT NULL,
    MaDiaChi             VARCHAR(10)   NOT NULL,
    MaNhanVien           VARCHAR(10)   NOT NULL,
    MaDonHang            VARCHAR(10)   NULL,
    CONSTRAINT FK_HOADON_KHACHHANG FOREIGN KEY (MaKhachHang) REFERENCES KHACHHANG(MaKhachHang),
    CONSTRAINT FK_HOADON_DIACHI    FOREIGN KEY (MaDiaChi)    REFERENCES DIACHIGIAOHANG(MaDiaChi),
    CONSTRAINT FK_HOADON_NHANVIEN  FOREIGN KEY (MaNhanVien)  REFERENCES NHANVIEN(MaNhanVien),
    CONSTRAINT FK_HOADON_DDH       FOREIGN KEY (MaDonHang)   REFERENCES DONDATHANG(MaDonHang)
);

-- Chi tiết Bán (ERD v8: mối kết hợp Bán giữa HOADON và DONGHO)
CREATE TABLE BAN (
    SoHoaDon   VARCHAR(10)   NOT NULL,
    MaDongHo   VARCHAR(10)   NOT NULL,
    SoLuong    INT           NOT NULL CHECK (SoLuong > 0),
    DonGiaBan  DECIMAL(18,0) NOT NULL CHECK (DonGiaBan > 0),
    PRIMARY KEY (SoHoaDon, MaDongHo),
    CONSTRAINT FK_BAN_HOADON FOREIGN KEY (SoHoaDon) REFERENCES HOADON(SoHoaDon),
    CONSTRAINT FK_BAN_DONGHO FOREIGN KEY (MaDongHo) REFERENCES DONGHO(MaDongHo)
);

-- 3.3 Phiếu điều phối & cập nhật giao hàng cho KH
CREATE TABLE PHIEUGIAOHANG (
    MaPhieuGiao       VARCHAR(10)   NOT NULL PRIMARY KEY,
    SoHoaDon          VARCHAR(10)   NOT NULL UNIQUE,
    MaDiaChi          VARCHAR(10)   NOT NULL,
    MaNhanVienGiao    VARCHAR(10)   NULL,
    NgayGuiGiao       DATETIME      NULL,
    NgayGiaoThanhCong DATETIME      NULL,
    TrangThaiGiao     NVARCHAR(30)  NOT NULL DEFAULT N'Chờ điều phối'
                      CHECK (TrangThaiGiao IN (N'Chờ điều phối', N'Đang giao', N'Giao thành công', N'Giao thất bại')),
    DonViVanChuyen    NVARCHAR(100) NULL DEFAULT N'Nội bộ cửa hàng',
    PhiVanChuyen      DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (PhiVanChuyen >= 0),
    GhiChuGiao        NVARCHAR(300) NULL,
    CONSTRAINT FK_PGH_HOADON   FOREIGN KEY (SoHoaDon)       REFERENCES HOADON(SoHoaDon),
    CONSTRAINT FK_PGH_DIACHI   FOREIGN KEY (MaDiaChi)       REFERENCES DIACHIGIAOHANG(MaDiaChi),
    CONSTRAINT FK_PGH_NHANVIEN FOREIGN KEY (MaNhanVienGiao) REFERENCES NHANVIEN(MaNhanVien)
);

/* =====================================================================
   4. NHÓM BẢNG BẢO HÀNH & CHĂM SÓC KHÁCH HÀNG (FHD 2.3, 2.4, 3.4)
   ===================================================================== */

-- 2.3 Sổ bảo hành
CREATE TABLE SOBAOHANH (
    MaSoBaoHanh   VARCHAR(10) NOT NULL PRIMARY KEY,
    NgayKichHoat  DATE        NOT NULL,
    NgayHetHan    DATE        NOT NULL,
    SoHoaDon      VARCHAR(10) NOT NULL,
    MaDongHo      VARCHAR(10) NOT NULL,
    CONSTRAINT CK_SBH_NGAY CHECK (NgayHetHan >= NgayKichHoat),
    CONSTRAINT FK_SBH_BAN  FOREIGN KEY (SoHoaDon, MaDongHo) REFERENCES BAN(SoHoaDon, MaDongHo)
);

-- 3.4 Lịch sử tiếp nhận & xử lý bảo hành
CREATE TABLE LICHSUBAOHANH (
    MaLuotBaoHanh     VARCHAR(10)   NOT NULL PRIMARY KEY,
    NgayTiepNhan      DATE          NOT NULL DEFAULT GETDATE(),
    YeuCauKhachHang   NVARCHAR(300) NOT NULL,
    KetQuaXuLy        NVARCHAR(300) NULL,
    ChiPhiPhatSinh    DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (ChiPhiPhatSinh >= 0),
    NhanVienPhuTrach  NVARCHAR(100) NULL,
    MaNhanVien        VARCHAR(10)   NULL,
    MaSoBaoHanh       VARCHAR(10)   NOT NULL,
    CONSTRAINT FK_LSBH_SBH      FOREIGN KEY (MaSoBaoHanh) REFERENCES SOBAOHANH(MaSoBaoHanh),
    CONSTRAINT FK_LSBH_NHANVIEN FOREIGN KEY (MaNhanVien)  REFERENCES NHANVIEN(MaNhanVien)
);

-- 2.4 Nhật ký chăm sóc khách hàng
CREATE TABLE NHATKYCSKH (
    MaCSKH            VARCHAR(10)   NOT NULL PRIMARY KEY,
    NgayLienHe        DATETIME      NOT NULL DEFAULT GETDATE(),
    HinhThucLienHe    NVARCHAR(30)  NOT NULL
                      CHECK (HinhThucLienHe IN (N'Điện thoại', N'Zalo', N'Email', N'Trực tiếp')),
    NoiDungChamSoc    NVARCHAR(400) NOT NULL,
    PhanHoiKhachHang  NVARCHAR(400) NULL,
    MucDoHaiLong      INT           NULL CHECK (MucDoHaiLong IS NULL OR (MucDoHaiLong BETWEEN 1 AND 5)),
    TrangThaiXuLy     NVARCHAR(30)  NOT NULL DEFAULT N'Đã hoàn tất'
                      CHECK (TrangThaiXuLy IN (N'Cần theo dõi', N'Đã hoàn tất')),
    MaKhachHang       VARCHAR(10)   NOT NULL,
    MaNhanVien        VARCHAR(10)   NOT NULL,
    SoHoaDon          VARCHAR(10)   NULL,
    CONSTRAINT FK_CSKH_KHACHHANG FOREIGN KEY (MaKhachHang) REFERENCES KHACHHANG(MaKhachHang),
    CONSTRAINT FK_CSKH_NHANVIEN  FOREIGN KEY (MaNhanVien)  REFERENCES NHANVIEN(MaNhanVien),
    CONSTRAINT FK_CSKH_HOADON    FOREIGN KEY (SoHoaDon)    REFERENCES HOADON(SoHoaDon)
);
GO

/* =====================================================================
   5. TRIGGER NGHIỆP VỤ: TỒN KHO & TỔNG TIỀN HÓA ĐƠN
   ===================================================================== */
CREATE TRIGGER TRG_BAN_CapNhatTonKhoVaTongTien
ON BAN
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Hoàn trả tồn kho từ các dòng cũ (deleted) và trừ tồn kho cho các dòng mới (inserted)
    ;WITH Delta AS (
        SELECT MaDongHo, SUM(DeltaSL) AS TongThayDoi
        FROM (
            SELECT MaDongHo, -SoLuong AS DeltaSL FROM inserted
            UNION ALL
            SELECT MaDongHo, +SoLuong AS DeltaSL FROM deleted
        ) t
        GROUP BY MaDongHo
    )
    UPDATE d
    SET d.SoLuongTon = d.SoLuongTon + dt.TongThayDoi
    FROM DONGHO d
    INNER JOIN Delta dt ON dt.MaDongHo = d.MaDongHo;

    -- Kiểm tra không cho phép âm tồn kho
    IF EXISTS (SELECT 1 FROM DONGHO WHERE SoLuongTon < 0)
    BEGIN
        RAISERROR(N'Số lượng tồn kho của đồng hồ không đủ để xuất bán!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Cập nhật lại TongTien cho các hóa đơn bị ảnh hưởng
    ;WITH AffectedInvoices AS (
        SELECT SoHoaDon FROM inserted
        UNION
        SELECT SoHoaDon FROM deleted
    )
    UPDATE h
    SET h.TongTien = ISNULL((
        SELECT SUM(b.SoLuong * b.DonGiaBan)
        FROM BAN b
        WHERE b.SoHoaDon = h.SoHoaDon
    ), 0)
    FROM HOADON h
    INNER JOIN AffectedInvoices a ON a.SoHoaDon = h.SoHoaDon;
END;
GO

/* =====================================================================
   6. STORED PROCEDURES BÁO CÁO & THỐNG KÊ KẾ TOÁN (FHD 4.1, 4.2, 4.3)
   ===================================================================== */

-- 4.1 Thống kê doanh thu theo Quý trong năm
CREATE PROCEDURE sp_ThongKeDoanhThuTheoQuy
    @Nam INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH QuyCuaNam AS (
        SELECT 1 AS Quy UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
    )
    SELECT
        q.Quy,
        N'Quý ' + CAST(q.Quy AS NVARCHAR(2)) + N'/' + CAST(@Nam AS NVARCHAR(4)) AS TenQuy,
        COUNT(DISTINCT h.SoHoaDon) AS SoHoaDon,
        ISNULL(SUM(b.SoLuong), 0) AS TongSanPhamBan,
        ISNULL(SUM(b.SoLuong * b.DonGiaBan), 0) AS DoanhThuBanHang,
        ISNULL((
            SELECT SUM(p.PhiVanChuyen)
            FROM PHIEUGIAOHANG p
            INNER JOIN HOADON hd ON hd.SoHoaDon = p.SoHoaDon
            WHERE YEAR(hd.NgayLap) = @Nam
              AND DATEPART(QUARTER, hd.NgayLap) = q.Quy
              AND hd.TrangThaiHoaDon <> N'Đã hủy'
        ), 0) AS TongPhiVanChuyen
    FROM QuyCuaNam q
    LEFT JOIN HOADON h
        ON YEAR(h.NgayLap) = @Nam
       AND DATEPART(QUARTER, h.NgayLap) = q.Quy
       AND h.TrangThaiHoaDon <> N'Đã hủy'
    LEFT JOIN BAN b ON b.SoHoaDon = h.SoHoaDon
    GROUP BY q.Quy
    ORDER BY q.Quy;
END;
GO

-- 4.1b Thống kê doanh thu theo Tháng trong năm
CREATE PROCEDURE sp_ThongKeDoanhThuTheoThang
    @Nam INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH ThangCuaNam AS (
        SELECT 1 AS Thang UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8
        UNION ALL SELECT 9 UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL SELECT 12
    )
    SELECT
        t.Thang,
        N'Tháng ' + CAST(t.Thang AS NVARCHAR(2)) AS TenThang,
        COUNT(DISTINCT h.SoHoaDon) AS SoHoaDon,
        ISNULL(SUM(b.SoLuong), 0) AS TongSanPhamBan,
        ISNULL(SUM(b.SoLuong * b.DonGiaBan), 0) AS DoanhThu
    FROM ThangCuaNam t
    LEFT JOIN HOADON h
        ON YEAR(h.NgayLap) = @Nam
       AND MONTH(h.NgayLap) = t.Thang
       AND h.TrangThaiHoaDon <> N'Đã hủy'
    LEFT JOIN BAN b ON b.SoHoaDon = h.SoHoaDon
    GROUP BY t.Thang
    ORDER BY t.Thang;
END;
GO

-- 4.2 Thống kê sản phẩm bán chạy (theo Năm hoặc Quý/Năm)
CREATE PROCEDURE sp_ThongKeSanPhamBanChay
    @Nam INT,
    @Quy INT = NULL,
    @TopN INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@TopN)
        d.MaDongHo,
        d.TenDongHo,
        nh.TenNhanHieu,
        d.GiaBan AS GiaNiemYet,
        d.SoLuongTon,
        ISNULL(SUM(b.SoLuong), 0) AS TongSoLuongBan,
        ISNULL(SUM(b.SoLuong * b.DonGiaBan), 0) AS TongDoanhThu
    FROM DONGHO d
    INNER JOIN NHANHIEU nh ON nh.MaNhanHieu = d.MaNhanHieu
    INNER JOIN BAN b ON b.MaDongHo = d.MaDongHo
    INNER JOIN HOADON h ON h.SoHoaDon = b.SoHoaDon
    WHERE YEAR(h.NgayLap) = @Nam
      AND (@Quy IS NULL OR DATEPART(QUARTER, h.NgayLap) = @Quy)
      AND h.TrangThaiHoaDon <> N'Đã hủy'
    GROUP BY d.MaDongHo, d.TenDongHo, nh.TenNhanHieu, d.GiaBan, d.SoLuongTon
    ORDER BY TongSoLuongBan DESC, TongDoanhThu DESC;
END;
GO

-- 4.3 Kết xuất báo cáo kế toán chuẩn theo Quý / Năm
CREATE PROCEDURE sp_BaoCaoKeToan
    @Nam INT,
    @Quy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.SoHoaDon,
        h.NgayLap,
        DATEPART(QUARTER, h.NgayLap) AS Quy,
        YEAR(h.NgayLap) AS Nam,
        kh.MaKhachHang,
        kh.TenKhachHang,
        nv.TenNhanVien AS NhanVienLap,
        h.PhuongThucThanhToan,
        h.TrangThaiHoaDon,
        ISNULL((SELECT SUM(b.SoLuong) FROM BAN b WHERE b.SoHoaDon = h.SoHoaDon), 0) AS TongSoLuong,
        h.TongTien AS DoanhThuHangHoa,
        ISNULL(p.PhiVanChuyen, 0) AS PhiVanChuyen,
        ISNULL((
            SELECT SUM(ls.ChiPhiPhatSinh)
            FROM SOBAOHANH sbh
            INNER JOIN LICHSUBAOHANH ls ON ls.MaSoBaoHanh = sbh.MaSoBaoHanh
            WHERE sbh.SoHoaDon = h.SoHoaDon
        ), 0) AS ThuPhiBaoHanh,
        (h.TongTien + ISNULL(p.PhiVanChuyen, 0) + ISNULL((
            SELECT SUM(ls.ChiPhiPhatSinh)
            FROM SOBAOHANH sbh
            INNER JOIN LICHSUBAOHANH ls ON ls.MaSoBaoHanh = sbh.MaSoBaoHanh
            WHERE sbh.SoHoaDon = h.SoHoaDon
        ), 0)) AS TongCongKeToan
    FROM HOADON h
    INNER JOIN KHACHHANG kh ON kh.MaKhachHang = h.MaKhachHang
    INNER JOIN NHANVIEN nv ON nv.MaNhanVien = h.MaNhanVien
    LEFT JOIN PHIEUGIAOHANG p ON p.SoHoaDon = h.SoHoaDon
    WHERE YEAR(h.NgayLap) = @Nam
      AND (@Quy IS NULL OR DATEPART(QUARTER, h.NgayLap) = @Quy)
      AND h.TrangThaiHoaDon <> N'Đã hủy'
    ORDER BY h.NgayLap ASC, h.SoHoaDon ASC;
END;
GO

/* =====================================================================
   7. DỮ LIỆU MẪU CHÍNH THỨC (PHỦ ĐỦ 4 QUÝ NĂM 2026 & MỌI PHÂN HỆ)
   ===================================================================== */

INSERT INTO NHACUNGCAP (MaNCC, TenNCC, DiaChiNCC, SdtNCC, EmailNCC, MaSoThue) VALUES
('NCC01', N'Công ty Phân phối Thời Gian', N'Quận 1, TP. Hồ Chí Minh', '0281234567', 'lienhe@thoigian.example.com', '0312345678'),
('NCC02', N'Công ty Đồng hồ Á Châu',     N'Hoàn Kiếm, Hà Nội',        '0247654321', 'sales@achau.example.com',      '0109876543'),
('NCC03', N'Đại lý Chính Hãng Miền Tây',  N'Ninh Kiều, Cần Thơ',       '0292111222', 'info@mientay.example.com',     '1800123456');

INSERT INTO NHANHIEU (MaNhanHieu, TenNhanHieu, XuatXu, MoTaNhanHieu) VALUES
('NH01', N'Tissot',    N'Thụy Sĩ',  N'Đồng hồ Thụy Sĩ tầm trung đến cao cấp, máy cơ Powermatic 80'),
('NH02', N'Seiko',     N'Nhật Bản', N'Thương hiệu đồng hồ cơ và quartz nổi tiếng của Nhật Bản'),
('NH03', N'Orient',    N'Nhật Bản', N'Đồng hồ cơ thanh lịch, thiết kế cổ điển dễ tiếp cận'),
('NH04', N'Casio',     N'Nhật Bản', N'Đồng hồ điện tử, thể thao G-Shock siêu bền, chịu va đập'),
('NH05', N'OMEGA',     N'Thụy Sĩ',  N'Thương hiệu đồng hồ xa xỉ Thụy Sĩ nổi tiếng với bộ máy Co-Axial Master Chronometer'),
('NH06', N'TAG Heuer', N'Thụy Sĩ',  N'Đồng hồ thể thao và bấm giờ Chronograph cao cấp lấy cảm hứng từ đường đua'),
('NH07', N'Longines',  N'Thụy Sĩ',  N'Thương hiệu đồng hồ Thụy Sĩ lâu đời mang phong cách cổ điển và thanh lịch');

INSERT INTO DONGHO (MaDongHo, TenDongHo, GiaBan, SoLuongTon, MoTaDongHo, DuongKinhMat, ChatLieuDay, DoChiuNuoc, HinhAnh, ThoiHanBaoHanh, MaNhanHieu, MaNCC) VALUES
('DH001', N'Tissot PRX Powermatic 80',          17500000, 12, N'Thiết kế dây tích hợp cổ điển thập niên 70, trữ cót 80 giờ',                       40.0, N'Thép không gỉ', N'100m', N'Resources\Watches\dh001.png', 24, 'NH01', 'NCC01'),
('DH002', N'Orient Bambino Gen 4',               6200000, 18, N'Mặt kính cong quyến rũ, phong cách dress watch thanh lịch',                        40.5, N'Da bê',         N'30m',  N'Resources\Watches\dh002.png', 12, 'NH03', 'NCC02'),
('DH003', N'Seiko 5 Sports SRPD55',              7800000, 15, N'Đồng hồ cơ tự động thể thao, bezel xoay một chiều',                                42.5, N'Thép không gỉ', N'100m', N'Resources\Watches\dh003.png', 12, 'NH02', 'NCC02'),
('DH004', N'Casio G-Shock GA-2100',              3200000, 25, N'Cấu trúc lõi Carbon Core Guard siêu nhẹ chống sốc',                                45.4, N'Nhựa resin',    N'200m', N'Resources\Watches\dh004.png', 12, 'NH04', 'NCC03'),
('DH005', N'Tissot Gentleman Open Heart',       21500000,  8, N'Lộ cơ tinh xảo góc 12 giờ, kính sapphire chống trầy',                              40.0, N'Thép không gỉ', N'100m', N'Resources\Watches\dh005.png', 24, 'NH01', 'NCC01'),
('DH006', N'Seiko Presage Cocktail Time',       13900000, 10, N'Mặt số chải tia sunburst lấy cảm hứng từ cocktail Nhật',                           40.5, N'Da',            N'50m',  N'Resources\Watches\dh006.png', 12, 'NH02', 'NCC02'),
('DH007', N'OMEGA Seamaster Diver 300M',       158000000,  4, N'Đồng hồ lặn cao cấp Co-Axial Master Chronometer, mặt sóng ceramic, van thoát heli',42.0, N'Thép không gỉ', N'300m', N'Resources\Watches\dh007.png', 60, 'NH05', 'NCC01'),
('DH008', N'TAG Heuer Carrera Chronograph',    145000000,  5, N'Đồng hồ bấm giờ thể thao cao cấp bộ máy cơ Heuer 02, lấy cảm hứng đường đua',      42.0, N'Thép không gỉ', N'100m', N'Resources\Watches\dh008.png', 24, 'NH06', 'NCC01'),
('DH009', N'Longines Master Collection Moonphase',68500000,6, N'Đồng hồ cổ điển Thụy Sĩ, lịch tuần trăng góc 6 giờ, kim xanh nung đặc trưng',     40.0, N'Da cá sấu',     N'30m',  N'Resources\Watches\dh009.png', 60, 'NH07', 'NCC01');

INSERT INTO KHACHHANG (MaKhachHang, TenKhachHang, SdtKhachHang, EmailKhachHang, NgaySinhKH, GioiTinhKH) VALUES
('KH01', N'Lê Minh Tuấn',   '0901234567', 'tuan.le@example.com',  '1999-05-20', N'Nam'),
('KH02', N'Phạm Thu Hà',    '0912345678', 'ha.pham@example.com',  '2001-02-14', N'Nữ'),
('KH03', N'Võ Hoàng Long',  '0987654321', 'long.vo@example.com',  '1995-11-03', N'Nam'),
('KH04', N'Nguyễn Ngọc Mai','0939888777', 'mai.ng@example.com',   '1998-08-19', N'Nữ');

/* DC00 dùng chung cho khách mua trực tiếp và nhận tại cửa hàng */
INSERT INTO DIACHIGIAOHANG (MaDiaChi, MaKhachHang, NguoiNhan, SdtNguoiNhan, TinhThanh, PhuongXa, TenDiaDiem, KhuToaNha, PhongSo, LaMacDinh) VALUES
('DC00', NULL,   N'Khách nhận tại quầy', NULL,         NULL,         NULL,          N'Nhận tại cửa hàng',        NULL,     NULL,     0),
('DC01', 'KH01', N'Lê Minh Tuấn',        '0901234567', N'Trà Vinh',  N'Phường 5',   N'Trường Đại học Trà Vinh',  N'Khu C7', N'C7.201', 1),
('DC02', 'KH01', N'Lê Minh Tuấn',        '0901234567', N'Trà Vinh',  N'Phường 2',   N'Nhà riêng đường Nguyễn Đáng', NULL,  N'Số 45',  0),
('DC03', 'KH02', N'Phạm Thu Hà',         '0912345678', N'Cần Thơ',   N'Ninh Kiều',  N'Chung cư Hưng Phú',        N'Block B', N'B12.04', 1),
('DC04', 'KH03', N'Võ Hoàng Long',       '0987654321', N'Vĩnh Long', N'Phường 1',   N'Văn phòng Công ty Mekong', N'Tầng 3', N'P.302',  1);

INSERT INTO NHANVIEN (MaNhanVien, TenNhanVien, ChucVu, PhongBan, SdtNhanVien, EmailNhanVien, NgayVaoLam) VALUES
('NV00', N'Lương Hoàng Khoa', N'Quản lý cửa hàng',   N'Ban Giám Đốc', '0799696306', 'khoa.ql@watchstore.vn',  '2023-01-10'),
('NV01', N'Nguyễn Văn An',    N'Nhân viên bán hàng', N'Kinh doanh',   '0933111222', 'an.nv@watchstore.vn',    '2024-03-01'),
('NV02', N'Trần Thị Bình',    N'Nhân viên giao nhận',N'Kho & Vận chuyển','0933333444','binh.nv@watchstore.vn','2024-06-15'),
('NV03', N'Đỗ Quốc Cường',    N'Kỹ thuật viên',      N'Bảo hành',     '0933555666', 'cuong.kt@watchstore.vn', '2023-09-10');

INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, TrangThai, MaNhanVien) VALUES
('admin', '123456', N'QuanLy',   1, 'NV00'),
('nv01',  '123456', N'NhanVien', 1, 'NV01'),
('nv02',  '123456', N'NhanVien', 1, 'NV02');

/* Đơn đặt hàng (3.1) - bao gồm đơn qua điện thoại & đơn trực tiếp */
INSERT INTO DONDATHANG (MaDonHang, NgayDat, KenhDatHang, TrangThaiDon, GhiChu, MaKhachHang, MaDiaChi, MaNhanVien) VALUES
('DDH001', '2026-02-15 09:30', N'Điện thoại', N'Đã lập hóa đơn', N'Khách gọi đặt giao tận phòng học',  'KH01', 'DC01', 'NV01'),
('DDH002', '2026-05-10 14:15', N'Điện thoại', N'Đã lập hóa đơn', N'Gói quà sinh nhật giúp khách',       'KH02', 'DC03', 'NV01'),
('DDH003', '2026-11-20 10:00', N'Điện thoại', N'Đã lập hóa đơn', N'Giao giờ hành chính tại văn phòng', 'KH03', 'DC04', 'NV01'),
('DDH004', '2026-12-01 16:20', N'Điện thoại', N'Chờ xác nhận',   N'Khách hẹn xác nhận lại địa chỉ',   'KH04', 'DC00', 'NV01');

INSERT INTO CHITIETDONDATHANG (MaDonHang, MaDongHo, SoLuong, DonGiaDuKien) VALUES
('DDH001', 'DH001', 1, 17500000),
('DDH001', 'DH004', 2,  3200000),
('DDH002', 'DH005', 1, 21500000),
('DDH003', 'DH003', 1,  7800000),
('DDH003', 'DH006', 1, 13900000),
('DDH004', 'DH002', 1,  6200000);

/* Hóa đơn (3.2) rải đều 4 Quý năm 2026 để phục vụ Thống kê Quý / Năm */
INSERT INTO HOADON (SoHoaDon, NgayLap, PhuongThucThanhToan, TrangThaiHoaDon, TongTien, MaKhachHang, MaDiaChi, MaNhanVien, MaDonHang) VALUES
('HD0001', '2026-02-15 10:00', N'Chuyển khoản', N'Hoàn tất',  0, 'KH01', 'DC01', 'NV01', 'DDH001'),
('HD0002', '2026-05-10 15:00', N'Chuyển khoản', N'Hoàn tất',  0, 'KH02', 'DC03', 'NV01', 'DDH002'),
('HD0003', '2026-08-18 11:20', N'Tiền mặt',     N'Hoàn tất',  0, 'KH02', 'DC00', 'NV01', NULL),
('HD0004', '2026-10-12 09:45', N'Thẻ',          N'Hoàn tất',  0, 'KH01', 'DC00', 'NV01', NULL),
('HD0005', '2026-11-20 11:00', N'Chuyển khoản', N'Đang giao', 0, 'KH03', 'DC04', 'NV02', 'DDH003');

/* Chi tiết bán (Trigger sẽ tự trừ tồn kho và tự tính HOADON.TongTien) */
INSERT INTO BAN (SoHoaDon, MaDongHo, SoLuong, DonGiaBan) VALUES
('HD0001', 'DH001', 1, 17500000),
('HD0001', 'DH004', 2,  3200000),
('HD0002', 'DH005', 1, 21500000),
('HD0003', 'DH002', 2,  6200000),
('HD0004', 'DH004', 1,  3200000),
('HD0005', 'DH003', 1,  7800000),
('HD0005', 'DH006', 1, 13900000);

/* Phiếu giao hàng (3.3) cho các hóa đơn giao tận nơi */
INSERT INTO PHIEUGIAOHANG (MaPhieuGiao, SoHoaDon, MaDiaChi, MaNhanVienGiao, NgayGuiGiao, NgayGiaoThanhCong, TrangThaiGiao, DonViVanChuyen, PhiVanChuyen, GhiChuGiao) VALUES
('PGH001', 'HD0001', 'DC01', 'NV02', '2026-02-15 13:30', '2026-02-15 16:00', N'Giao thành công', N'Nội bộ cửa hàng', 30000, N'Đã ký nhận tại phòng C7.201'),
('PGH002', 'HD0002', 'DC03', 'NV02', '2026-05-10 16:00', '2026-05-11 10:30', N'Giao thành công', N'Viettel Post',    45000, N'Giao tận tay người nhận'),
('PGH003', 'HD0005', 'DC04', 'NV02', '2026-11-20 13:00', NULL,               N'Đang giao',       N'Nội bộ cửa hàng', 35000, N'Nhân viên đang trên đường giao');

/* Sổ bảo hành (2.3) */
INSERT INTO SOBAOHANH (MaSoBaoHanh, NgayKichHoat, NgayHetHan, SoHoaDon, MaDongHo) VALUES
('SBH001', '2026-02-15', '2028-02-15', 'HD0001', 'DH001'),
('SBH002', '2026-02-15', '2027-02-15', 'HD0001', 'DH004'),
('SBH003', '2026-05-10', '2028-05-10', 'HD0002', 'DH005'),
('SBH004', '2026-08-18', '2027-08-18', 'HD0003', 'DH002'),
('SBH005', '2026-10-12', '2027-10-12', 'HD0004', 'DH004');

/* Lịch sử tiếp nhận & xử lý bảo hành (3.4) */
INSERT INTO LICHSUBAOHANH (MaLuotBaoHanh, NgayTiepNhan, YeuCauKhachHang, KetQuaXuLy, ChiPhiPhatSinh, NhanVienPhuTrach, MaNhanVien, MaSoBaoHanh) VALUES
('LS001', '2026-09-25', N'Khách báo dây da bị bong mép do thấm nước', N'Đã thay dây da mới theo yêu cầu', 150000, N'Đỗ Quốc Cường', 'NV03', 'SBH004'),
('LS002', '2026-11-10', N'Kiểm tra sai số chạy nhanh +15 giây/ngày',  N'Đã căn chỉnh bộ thoát và khử từ',      0, N'Đỗ Quốc Cường', 'NV03', 'SBH001');

/* Nhật ký chăm sóc khách hàng (2.4) */
INSERT INTO NHATKYCSKH (MaCSKH, NgayLienHe, HinhThucLienHe, NoiDungChamSoc, PhanHoiKhachHang, MucDoHaiLong, TrangThaiXuLy, MaKhachHang, MaNhanVien, SoHoaDon) VALUES
('CS001', '2026-02-20 09:00', N'Điện thoại', N'Gọi hỏi thăm tình trạng đồng hồ Tissot PRX sau 5 ngày sử dụng', N'Khách hài lòng với thiết kế và tốc độ giao hàng', 5, N'Đã hoàn tất', 'KH01', 'NV01', 'HD0001'),
('CS002', '2026-05-18 14:30', N'Zalo',       N'Nhắn tin hướng dẫn bảo quản dây và cách lên cót tay',              N'Cảm ơn shop hỗ trợ nhiệt tình',                   5, N'Đã hoàn tất', 'KH02', 'NV01', 'HD0002'),
('CS003', '2026-11-28 10:15', N'Điện thoại', N'Tư vấn lịch bảo dưỡng định kỳ cho dòng đồng hồ cơ',            N'Khách hẹn cuối tuần ghé cửa hàng',                4, N'Cần theo dõi','KH03', 'NV01', 'HD0005');
GO

/* =====================================================================
   8. KIỂM TRA NHANH SAU KHI CHẠY SCRIPT
   ===================================================================== */
SELECT MaDongHo, TenDongHo, SoLuongTon FROM DONGHO ORDER BY MaDongHo;
EXEC sp_ThongKeDoanhThuTheoQuy @Nam = 2026;
EXEC sp_ThongKeSanPhamBanChay @Nam = 2026, @Quy = NULL, @TopN = 5;
EXEC sp_BaoCaoKeToan @Nam = 2026, @Quy = NULL;
GO
