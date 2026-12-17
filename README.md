# AT.206 Coffee – Hệ thống Quản lý Cửa hàng Cà phê (Công Nghệ XML)

Đồ án môn học **Công Nghệ XML** – Lớp học phần `126TCNX02`  
Trường Đại học Sư phạm Kỹ thuật – Đại học Đà Nẵng  
Giảng viên hướng dẫn: **ThS. Ngô Lê Quân**

## Thành viên Nhóm 26
- **Đỗ Thị Thuỳ Trang** (`2415053122142`) – Nhóm trưởng
- **Nguyễn Thị Ngọc Anh** (`2415053122201`) – Thành viên

## Công nghệ sử dụng
- **Ngôn ngữ & Nền tảng:** C# Windows Forms (.NET Framework 4.7.2, tương thích Visual Studio 2017+)
- **Công nghệ XML:** 6 tệp dữ liệu XML, 6 lược đồ kiểm tra hợp lệ XSD, 3 mẫu chuyển đổi HTML XSLT (`ThucDon.xslt`, `BaoCaoHoaDon.xslt`, `BaristaTicket.xslt`), truy vấn XPath
- **Cơ sở dữ liệu:** Đồng bộ hai chiều giữa XML và SQL Server (`Database/QUANLICAFE.sql`)
- **Tính năng nổi bật:** Phân quyền Admin/Nhân viên, Khóa món hết nguyên liệu, Sinh mã VietQR chuẩn NAPAS 247 theo từng đơn hàng, Xuất hóa đơn PDF tiếng Việt nhúng VietQR, Pha chế theo yêu cầu & Lưu công thức khách quen
