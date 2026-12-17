IF DB_ID('QUANLICAFE') IS NULL
BEGIN
    CREATE DATABASE QUANLICAFE;
END
GO

USE QUANLICAFE;
GO

DROP TABLE IF EXISTS ChiTietHoaDon;
DROP TABLE IF EXISTS HoaDon;
DROP TABLE IF EXISTS ThucUong;
DROP TABLE IF EXISTS DanhMucThucUong;
DROP TABLE IF EXISTS Users;
GO

-- Bảng Users
CREATE TABLE Users (
    maUser VARCHAR(10) PRIMARY KEY,
    tenUser NVARCHAR(100) NOT NULL,
    tenDN NVARCHAR(50) NOT NULL UNIQUE,
    matkhau NVARCHAR(255) NOT NULL,
    LoaiUser NVARCHAR(50),
    ngaysinh DATE,
    gioitinh NVARCHAR(10),
    diachi NVARCHAR(255),
    email NVARCHAR(100),
    sdt NVARCHAR(15),
    ngayThem DATETIME DEFAULT GETDATE(),
    nguoiThem NVARCHAR(100),
    ngaySua DATETIME,
    nguoiSua NVARCHAR(100)
);
GO

-- Bảng DanhMucThucUong
CREATE TABLE DanhMucThucUong (
    maDM VARCHAR(10) PRIMARY KEY,
    tenDM NVARCHAR(100) NOT NULL,
    mota NVARCHAR(255),
    ngayThem DATETIME DEFAULT GETDATE(),
    nguoiThem NVARCHAR(100),
    ngaySua DATETIME,
    nguoiSua NVARCHAR(100)
);
GO

-- Bảng ThucUong
CREATE TABLE ThucUong (
    maTU VARCHAR(10) PRIMARY KEY,
    tenTU NVARCHAR(100) NOT NULL,
    gia DECIMAL(18, 0) NOT NULL,
    maDM VARCHAR(10),
    ngayThem DATETIME DEFAULT GETDATE(),
    nguoiThem NVARCHAR(100),
    ngaySua DATETIME,
    nguoiSua NVARCHAR(100),
    trangThai NVARCHAR(50) NOT NULL DEFAULT N'Còn hàng',
    FOREIGN KEY (maDM) REFERENCES DanhMucThucUong(maDM)
);
GO

-- Bảng HoaDon
CREATE TABLE HoaDon (
    maHD VARCHAR(10) PRIMARY KEY,
    ngaytao DATETIME NOT NULL DEFAULT GETDATE(),
    maUser VARCHAR(10),
    ghiChu NVARCHAR(255),
    tinhTrang NVARCHAR(255),
    nguoiThem NVARCHAR(100),
    ngaySua DATETIME,
    nguoiSua NVARCHAR(100),
    FOREIGN KEY (maUser) REFERENCES Users(maUser)
);
GO

-- Bảng ChiTietHoaDon
CREATE TABLE ChiTietHoaDon (
    maCTHD VARCHAR(10) PRIMARY KEY,
    maTU VARCHAR(10),
    soluong INT NOT NULL,
    maHD VARCHAR(10),
    FOREIGN KEY (maTU) REFERENCES ThucUong(maTU),
    FOREIGN KEY (maHD) REFERENCES HoaDon(maHD)
);
GO

-- Thêm dữ liệu vào bảng Users (AT.206 Coffee)
INSERT INTO Users (maUser, tenUser, tenDN, matkhau, LoaiUser, ngaysinh, gioitinh, diachi, email, sdt, ngayThem, nguoiThem, ngaySua, nguoiSua)
VALUES
('AD001', N'Đỗ Thị Thùy Trang', N'thuytrang', N'admin123', N'Admin', '2004-05-12', N'Nữ', N'Hải Châu, Đà Nẵng', N'thuytrang@at206coffee.vn', N'0905123456', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('AD002', N'Nguyễn Thị Ngọc Anh', N'ngocanh', N'admin123', N'Admin', '2004-08-20', N'Nữ', N'Thanh Khê, Đà Nẵng', N'ngocanh@at206coffee.vn', N'0905654321', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('NV001', N'Trần Quốc Bảo', N'quocbao', N'password123', N'Nhân viên', '2002-03-14', N'Nam', N'Sơn Trà, Đà Nẵng', N'quocbao@at206coffee.vn', N'0935111222', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('NV002', N'Lê Ngọc Khánh Vy', N'khanhvy', N'password123', N'Nhân viên', '2003-07-22', N'Nữ', N'Hội An, Quảng Nam', N'khanhvy@at206coffee.vn', N'0914222333', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N''),
('NV003', N'Phạm Gia Huy', N'giahuy', N'password123', N'Nhân viên', '2001-11-05', N'Nam', N'TP Huế, Thừa Thiên Huế', N'giahuy@at206coffee.vn', N'0978333444', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('NV004', N'Võ Thị Minh Thư', N'minhthu', N'password123', N'Nhân viên', '2003-01-19', N'Nữ', N'Cẩm Lệ, Đà Nẵng', N'minhthu@at206coffee.vn', N'0989444555', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N''),
('NV005', N'Huỳnh Nhật Nam', N'nhatnam', N'password123', N'Nhân viên', '2002-09-30', N'Nam', N'TP Quảng Ngãi', N'nhatnam@at206coffee.vn', N'0932555666', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('NV006', N'Bùi Thanh Thảo', N'thanhthao', N'password123', N'Nhân viên', '2004-04-08', N'Nữ', N'Liên Chiểu, Đà Nẵng', N'thanhthao@at206coffee.vn', N'0965666777', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N''),
('NV007', N'Đặng Minh Khôi', N'minhkhoi', N'password123', N'Nhân viên', '2001-06-27', N'Nam', N'Quy Nhơn, Bình Định', N'minhkhoi@at206coffee.vn', N'0945777888', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('NV008', N'Ngô Bảo Trâm', N'baotram', N'password123', N'Nhân viên', '2003-10-15', N'Nữ', N'Ngũ Hành Sơn, Đà Nẵng', N'baotram@at206coffee.vn', N'0916888999', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'');
GO

-- Thêm dữ liệu vào bảng DanhMucThucUong
INSERT INTO DanhMucThucUong (maDM, tenDM, mota, ngayThem, nguoiThem, ngaySua, nguoiSua) VALUES
('DM001', N'Cà phê', N'Các loại cà phê thơm ngon', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM002', N'Sinh tố', N'Các loại sinh tố trái cây bổ dưỡng', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM003', N'Trà sữa', N'Trà sữa các loại thạch và topping', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM004', N'Nhâm nhi', N'Trà, nước ép, bánh ngọt', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM005', N'Sữa tươi', N'Sữa tươi các loại', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM006', N'Nước ép', N'Nước ép hoa quả tươi', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM007', N'Cocktail', N'Cocktail các loại', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM008', N'Sữa chua', N'Sữa chua trái cây tươi', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM009', N'Bia', N'Bia các loại', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('DM010', N'Khác', N'Món uống khác', '2026-10-01T08:00:00', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N'');
GO

-- Thêm dữ liệu vào bảng ThucUong
INSERT INTO ThucUong (maTU, tenTU, gia, maDM, ngayThem, nguoiThem, ngaySua, nguoiSua, trangThai) VALUES
('TU001', N'Cà phê đen', 30000, 'DM001', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU002', N'Cà phê sữa', 35000, 'DM001', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU003', N'Sinh tố dâu', 32000, 'DM002', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU004', N'Sinh tố chuối', 32000, 'DM002', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU005', N'Trà sữa truyền thống', 25000, 'DM003', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU006', N'Trà sữa matcha', 27000, 'DM003', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU007', N'Nước ép cam', 18000, 'DM006', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU008', N'Nước ép táo', 20000, 'DM006', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU009', N'Sữa chua dẻo', 22000, 'DM008', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng'),
('TU010', N'Cocktail trái cây', 45000, 'DM007', '2026-10-01T08:00:00', N'Nguyễn Thị Ngọc Anh', '1900-01-01T00:00:00', N'', N'Còn hàng');
GO

-- Thêm dữ liệu vào bảng HoaDon
INSERT INTO HoaDon (maHD, ngaytao, maUser, ghiChu, tinhTrang, nguoiThem, ngaySua, nguoiSua) VALUES
('HD001', '2026-10-15T09:15:00', 'NV001', N'Giao hàng tận nơi', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD002', '2026-11-10T10:30:00', 'NV002', N'Khách đến tại quán', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD003', '2026-11-25T08:45:00', 'NV003', N'Giao hàng tại quán', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD004', '2026-12-01T14:20:00', 'NV004', N'Khách yêu cầu ít đá', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD005', '2026-12-02T11:00:00', 'NV005', N'Giao hàng tận nơi', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD006', '2026-12-03T15:10:00', 'NV006', N'Thêm món tráng miệng', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD007', '2026-12-04T16:30:00', 'NV007', N'Khách đến tại quán', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD008', '2026-12-05T09:00:00', 'NV008', N'Giao hàng tận nơi', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD009', '2026-12-05T13:45:00', 'AD002', N'Khách yêu cầu nhanh', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N''),
('HD010', '2026-12-06T14:41:27', 'NV001', N'Thêm nước ép', N'Hoàn thành', N'Đỗ Thị Thùy Trang', '1900-01-01T00:00:00', N'');
GO

-- Thêm dữ liệu vào bảng ChiTietHoaDon
INSERT INTO ChiTietHoaDon (maCTHD, maTU, soluong, maHD) VALUES
('CT001', 'TU001', 2, 'HD001'),
('CT002', 'TU002', 1, 'HD002'),
('CT003', 'TU003', 3, 'HD003'),
('CT004', 'TU004', 2, 'HD004'),
('CT005', 'TU005', 1, 'HD005'),
('CT006', 'TU006', 1, 'HD006'),
('CT007', 'TU007', 2, 'HD007'),
('CT008', 'TU008', 1, 'HD008'),
('CT009', 'TU009', 1, 'HD009'),
('CT010', 'TU010', 2, 'HD010');
GO
