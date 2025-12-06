CREATE DATABASE QuanLyBanHang;
GO

USE QuanLyBanHang;
GO

CREATE TABLE tbl_KhachHang (
    MaKhachHang NVARCHAR(20) NOT NULL PRIMARY KEY,
    TenKH NVARCHAR(100),
    DiaChi NVARCHAR(200),
    SoDienThoai VARCHAR(15)
);
GO

CREATE TABLE tbl_SanPham (
    MaSanPham NVARCHAR(20) NOT NULL PRIMARY KEY,
    TenSP NVARCHAR(100),
    Dongia DECIMAL(18, 0), 
    HinhAnh NVARCHAR(200), 
    MoTa NVARCHAR(200),
    SoLuongTon INT
);
GO

CREATE TABLE tbl_HoaDon (
    MaHoaDon NVARCHAR(20) NOT NULL PRIMARY KEY,
    NgayHoaDon DATETIME,
    MaKH NVARCHAR(20) ,
	NgayGiao DATETIME,     
    TinhTrang NVARCHAR(50),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKH) REFERENCES tbl_KhachHang(MaKhachHang)
);
GO

CREATE TABLE tbl_ChiTiet (
    MaHD NVARCHAR(20) NOT NULL,
    MaSP NVARCHAR(20) NOT NULL,
    SoLuong INT,
	NgayThanhToan DATETIME,
    CONSTRAINT PK_ChiTiet PRIMARY KEY (MaHD, MaSP),
    CONSTRAINT FK_ChiTiet_HoaDon FOREIGN KEY (MaHD) REFERENCES tbl_HoaDon(MaHoaDon),
    CONSTRAINT FK_ChiTiet_SanPham FOREIGN KEY (MaSP) REFERENCES tbl_SanPham(MaSanPham)
);
GO

INSERT INTO tbl_KhachHang (MaKhachHang, TenKH, DiaChi, SoDienThoai) VALUES
(N'KH001', N'Nguyễn Văn An', N'123 Lê Lợi, TP.HCM', '0901234567'),
(N'KH002', N'Trần Thị Bích', N'456 Hai Bà Trưng, Hà Nội', '0912345678'),
(N'KH003', N'Lê Hoàng Nam', N'789 Nguyễn Trãi, Đà Nẵng', '0987654321'),
(N'KH004', N'Phạm Minh Tuấn', N'321 Cầu Giấy, Hà Nội', '0909090909'),
(N'KH005', N'Vũ Thị Lan', N'654 Trần Hưng Đạo, Cần Thơ', '0933445566');

INSERT INTO tbl_SanPham (MaSanPham, TenSP, Dongia, HinhAnh, MoTa, SoLuongTon) VALUES
(N'SP001', N'Laptop Dell XPS 13', 25000000, N'dell_xps.jpg', N'Laptop mỏng nhẹ cao cấp', 10),
(N'SP002', N'Chuột Logitech G502', 1200000, N'logitech_g502.jpg', N'Chuột gaming độ nhạy cao', 50),
(N'SP003', N'Bàn phím cơ Keychron', 2100000, N'keychron_k2.jpg', N'Bàn phím cơ không dây', 30),
(N'SP004', N'Màn hình LG UltraGear', 8500000, N'lg_screen.jpg', N'Màn hình 144Hz 27 inch', 15),
(N'SP005', N'Tai nghe Sony WH-1000XM5', 7900000, N'sony_headphone.jpg', N'Tai nghe chống ồn chủ động', 20);

INSERT INTO tbl_HoaDon (MaHoaDon, NgayHoaDon, MaKH, NgayGiao, TinhTrang) VALUES
(N'HD001', '2023-10-01', N'KH001', '2023-10-03', N'Đã giao'), 
(N'HD002', '2023-10-02', N'KH002', '2023-10-05', N'Đã giao'),
(N'HD003', '2023-10-05', N'KH001', NULL, N'Chưa giao'),       
(N'HD004', '2023-10-10', N'KH003', '2023-10-12', N'Đang giao'),
(N'HD005', '2023-10-12', N'KH005', NULL, N'Chưa giao');

INSERT INTO tbl_ChiTiet (MaHD, MaSP, SoLuong, NgayThanhToan) VALUES
(N'HD001', N'SP001', 1, NULL), 
(N'HD001', N'SP002', 2, NULL), 
(N'HD002', N'SP003', 1, NULL), 
(N'HD003', N'SP004', 2, NULL), 
(N'HD004', N'SP005', 1, NULL);
GO
select * from tbl_HoaDon
drop table tbl_ChiTiet
drop table tbl_HoaDon
drop table tbl_KhachHang
drop table tbl_SanPham