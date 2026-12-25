# XÂY DỰNG ỨNG DỤNG QUẢN LÝ CỬA HÀNG BÁN ĐỒNG HỒ

**Đồ án Cơ sở ngành – Khoa Công nghệ Thông tin**  
Trường Kỹ thuật và Công nghệ – Trường Đại học Trà Vinh (Năm 2026)

## Thông tin sinh viên thực hiện
- **Họ và tên:** Lương Hoàng Khoa
- **MSSV:** 110124222
- **Lớp:** DA24TTA
- **Giảng viên hướng dẫn:** Nguyễn Trần Diễm Hạnh
- **Số điện thoại:** 0799696306
- **Email:** Kingkey.lhk@gmail.com

## Giới thiệu đề tài
Ứng dụng desktop chạy trên Windows hỗ trợ quản lý cửa hàng bán đồng hồ: quản lý danh mục đồng hồ, nhãn hiệu, nhà cung cấp; quản lý khách hàng, sổ địa chỉ giao hàng chi tiết (tên địa điểm, khu/tòa nhà, số phòng), sổ bảo hành theo từng chiếc đồng hồ và nhật ký CSKH; tiếp nhận đơn đặt hàng, lập hóa đơn thanh toán, điều phối giao hàng, tiếp nhận và xử lý bảo hành; thống kê doanh thu quý/tháng, sản phẩm bán chạy và kết xuất báo cáo kế toán (CSV, bản in HTML).

## Công nghệ sử dụng
- **Ngôn ngữ và nền tảng:** C# (.NET Framework 4.8), Windows Forms (MDI), ADO.NET
- **Kiến trúc:** 3 lớp (4 project: `QLDongHo.GUI`, `QLDongHo.BUS`, `QLDongHo.DAL`, `QLDongHo.DTO`)
- **Cơ sở dữ liệu:** Microsoft SQL Server (15 bảng chuẩn 3NF, 1 Trigger `TRG_BAN_CapNhatTonKhoVaTongTien`, 4 Stored Procedures báo cáo)
- **Công cụ:** Visual Studio 2022, SQL Server Management Studio (SSMS)

## Cấu trúc thư mục
```text
csn-da24tta-luonghoangkhoa-watch-store/
├── setup/                  # Script SQL khởi tạo CSDL QLDongHo_Official.sql
├── scr/                    # Mã nguồn Visual Studio (QLDongHo.sln và 4 project)
├── progress-report/        # Báo cáo tiến độ thực hiện đồ án
├── thesis/
│   ├── doc/                # Báo cáo đồ án bản Word (.docx)
│   ├── pdf/                # Báo cáo đồ án bản PDF (.pdf)
│   ├── html/               # Tài liệu web (nếu có)
│   ├── abs/                # Poster 60x90cm (.png) và Slide báo cáo (.pptx)
│   └── refs/               # Tài liệu tham khảo
└── README.md
```

## Hướng dẫn cài đặt và chạy chương trình
1. Mở **SQL Server Management Studio (SSMS)**, kết nối tới máy chủ cục bộ `.\SQLEXPRESS` (hoặc tên máy chủ SQL trên máy bạn).
2. Mở và chạy toàn bộ tệp `setup/QLDongHo_Official.sql` để tạo cơ sở dữ liệu `QLDongHo` kèm dữ liệu mẫu năm 2026.
3. Mở giải pháp `QLDongHo.sln` bằng **Visual Studio 2022**.
4. Kiểm tra chuỗi kết nối `QLDongHoConnection` trong `QLDongHo.GUI/App.config` (hoặc cấu hình trực tiếp bằng nút **Cấu hình CSDL** trên màn hình đăng nhập).
5. Đặt `QLDongHo.GUI` làm **Startup Project** và nhấn **F5** để chạy ứng dụng.

### Tài khoản đăng nhập mẫu
- **Quản lý / Chủ cửa hàng:** `admin` / `123456`
- **Nhân viên bán hàng:** `nv01` / `123456`
- **Nhân viên giao nhận:** `nv02` / `123456`
