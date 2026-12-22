# Hệ thống Quản lý Cửa hàng Bán Đồng hồ (`QLDongHo`)

Ứng dụng Desktop Windows Forms C# (.NET Framework 4.8) xây dựng theo **kiến trúc 3 lớp (3-Tier)** kết hợp **SQL Server**, đồng bộ đầy đủ theo:
- **Đề cương chi tiết** Đồ án cơ sở ngành
- **Sơ đồ ERD v8**
- **Biểu đồ phân rã chức năng (FHD 1.x – 4.x)**
- **Biểu đồ Use Case tổng quát**

---

## 1. Cấu trúc Solution (Kiến trúc 3 lớp)

- **`Database/QLDongHo_Official.sql`**: File CSDL chính thức (chạy trên SQL Server Management Studio).
- **`QLDongHo.DTO`**: Các lớp đối tượng truyền dữ liệu (Entities/DTO).
- **`QLDongHo.DAL`**: Lớp truy xuất CSDL (`DatabaseHelper` dùng `SqlParameter`, `SqlTransaction` và các lớp DAL theo phân hệ).
- **`QLDongHo.BUS`**: Lớp xử lý nghiệp vụ, kiểm tra ràng buộc và quản lý phiên đăng nhập (`SessionContext`).
- **`QLDongHo.GUI`**: Lớp giao diện Windows Forms chính thức (`FormMain` + đầy đủ 17 form chức năng).

---

## 2. Những điểm đã nâng cấp từ file SQL tạm thời sang `QLDongHo_Official.sql`

1. **Giữ nguyên 100% 10 thực thể cốt lõi trong ERD v8**: `NHACUNGCAP`, `NHANHIEU`, `DONGHO`, `KHACHHANG`, `DIACHIGIAOHANG`, `NHANVIEN`, `HOADON`, `BAN`, `SOBAOHANH`, `LICHSUBAOHANH`.
2. **Bổ sung Sổ địa chỉ gắn Khách hàng (`2.2`)**: Thêm `MaKhachHang`, `NguoiNhan`, `SdtNguoiNhan`, `LaMacDinh` vào `DIACHIGIAOHANG` (giữ `DC00` dùng chung cho nhận tại quầy).
3. **Bổ sung Đơn đặt hàng (`3.1`)**: Thêm `DONDATHANG` và `CHITIETDONDATHANG` hỗ trợ kênh đặt `Trực tiếp` / `Điện thoại`, liên kết tùy chọn `HOADON.MaDonHang`.
4. **Bổ sung Phiếu giao hàng (`3.3`)**: Thêm `PHIEUGIAOHANG` để điều phối nhân viên giao, đơn vị vận chuyển, phí vận chuyển và cập nhật trạng thái giao hàng.
5. **Bổ sung Nhật ký CSKH (`2.4`)**: Thêm `NHATKYCSKH` theo dõi liên hệ sau bán, phản hồi và điểm hài lòng (1–5).
6. **Bổ sung Phân quyền Use Case (`TAIKHOAN`)**: Phân tách `QuanLy` (Quản lý / Chủ cửa hàng) và `NhanVien` (Nhân viên cửa hàng).
7. **Nâng cấp Trigger & Stored Procedures (`4.1 – 4.3`)**:
   - `TRG_BAN_CapNhatTonKhoVaTongTien` xử lý đầy đủ `INSERT / UPDATE / DELETE`, chặn âm tồn kho và tự tính lại `HOADON.TongTien`.
   - Các thủ tục báo cáo chuẩn Quý/Năm: `sp_ThongKeDoanhThuTheoQuy`, `sp_ThongKeDoanhThuTheoThang`, `sp_ThongKeSanPhamBanChay`, `sp_BaoCaoKeToan`.
   - Dữ liệu mẫu phủ đủ 4 Quý năm 2026.

---

## 3. Hướng dẫn chạy

1. Mở **SSMS**, chạy file `Database/QLDongHo_Official.sql`.
2. Mở `QLDongHo.sln` bằng **Visual Studio** (hoặc chạy `QLDongHo.GUI\bin\Debug\QLDongHo.GUI.exe`).
3. Nếu SQL Server dùng tên instance khác `.` (ví dụ `.\SQLEXPRESS`), có thể bấm nút **Cấu hình CSDL** ngay tại màn hình đăng nhập hoặc sửa `QLDongHo.GUI\App.config`.
4. **Tài khoản đăng nhập mẫu**:
   - **Quản lý / Chủ cửa hàng** (đầy đủ mọi chức năng + Báo cáo Quý/Năm + Nhân viên): `admin` / `123456`
   - **Nhân viên cửa hàng** (phân hệ 1, 2, 3): `nv01` / `123456`
