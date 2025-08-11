use master
go

CREATE DATABASE QLKhachSan;
GO

USE QLKhachSan;
GO

-- Bảng nhân viên
CREATE TABLE NhanVien (
    MaNV INT PRIMARY KEY IDENTITY,
    HoTen NVARCHAR(100),
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    SoDienThoai NVARCHAR(20),
    CMND NVARCHAR(20),
    DiaChi NVARCHAR(200)
);

-- Bảng tài khoản đăng nhập
CREATE TABLE TaiKhoan (
    TenDangNhap NVARCHAR(50) PRIMARY KEY,
    MatKhau NVARCHAR(100),
    MaNV INT UNIQUE,
    VaiTro NVARCHAR(20), -- 'Lễ tân', 'Quản lý'
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

select *
from TaiKhoan
-- Bảng khách hàng
CREATE TABLE KhachHang (
    MaKH INT PRIMARY KEY IDENTITY,
    HoTen NVARCHAR(100),
    CMND NVARCHAR(20),
    SoDienThoai NVARCHAR(20),
    DiaChi NVARCHAR(200),
    QuocTich NVARCHAR(50)
);

-- Bảng loại phòng
CREATE TABLE LoaiPhong (
    MaLoai INT PRIMARY KEY IDENTITY,
    TenLoai NVARCHAR(50), -- Phòng đơn, đôi, VIP...
    SoNguoiToiDa INT
);

-- Bảng phòng
CREATE TABLE Phong (
    MaPhong INT PRIMARY KEY IDENTITY,
    TenPhong NVARCHAR(50),
    MaLoai INT,
    TinhTrang NVARCHAR(20), -- Trống, Đang sử dụng, Đặt trước, Bảo trì
    MoTa NVARCHAR(200),
    FOREIGN KEY (MaLoai) REFERENCES LoaiPhong(MaLoai)
);

-- Giá phòng theo mùa vụ
CREATE TABLE GiaPhongTheoMua (
    MaGia INT PRIMARY KEY IDENTITY,
    MaLoai INT,
    Gia DECIMAL(18, 2),
    TuNgay DATE,
    DenNgay DATE,
    FOREIGN KEY (MaLoai) REFERENCES LoaiPhong(MaLoai)
);

-- Đặt phòng
CREATE TABLE DatPhong (
    MaDatPhong INT PRIMARY KEY IDENTITY,
    NgayDat DATE,
    NgayDen DATE,
    NgayDi DATE,
    MaNV INT,
    TrangThai NVARCHAR(30), -- Đặt trước, Đã nhận phòng, Đã hủy, Đã thanh toán
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
ALTER TABLE DatPhong
ADD MaKH INT;

ALTER TABLE DatPhong
ADD CONSTRAINT FK_DatPhong_KhachHang
FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH);

DROP TABLE ChiTietDatPhong
CREATE TABLE ChiTietDatPhong (
    MaDatPhong INT,
    MaPhong INT,
    PRIMARY KEY (MaDatPhong, MaPhong),
    FOREIGN KEY (MaDatPhong) REFERENCES DatPhong(MaDatPhong),
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);

-- Chi tiết đặt phòng
CREATE TABLE ChiTietDatPhong (
    MaDatPhong INT,
    MaPhong INT,
    MaKH INT,
    PRIMARY KEY (MaDatPhong, MaPhong, MaKH),
    FOREIGN KEY (MaDatPhong) REFERENCES DatPhong(MaDatPhong),
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

-- Thanh toán
CREATE TABLE ThanhToan (
    MaThanhToan INT PRIMARY KEY IDENTITY,
    MaDatPhong INT,
    NgayThanhToan DATE,
    TongTien DECIMAL(18,2),
    HinhThuc NVARCHAR(50), -- Tiền mặt, thẻ, v.v.
    FOREIGN KEY (MaDatPhong) REFERENCES DatPhong(MaDatPhong)
);

-- XÓA dữ liệu từ các bảng con trước (bảng có khóa ngoại phụ thuộc)
DELETE FROM ThanhToan;
DELETE FROM ChiTietDatPhong;
DELETE FROM DatPhong;
DELETE FROM TaiKhoan;
DELETE FROM Phong;
DELETE FROM GiaPhongTheoMua;
DELETE FROM LoaiPhong;
DELETE FROM KhachHang;
DELETE FROM NhanVien;

-- Reset IDENTITY cho các bảng có cột tự tăng
DBCC CHECKIDENT ('NhanVien', RESEED, 0);
DBCC CHECKIDENT ('KhachHang', RESEED, 0);
DBCC CHECKIDENT ('LoaiPhong', RESEED, 0);
DBCC CHECKIDENT ('Phong', RESEED, 0);
DBCC CHECKIDENT ('GiaPhongTheoMua', RESEED, 0);
DBCC CHECKIDENT ('DatPhong', RESEED, 0);
DBCC CHECKIDENT ('ThanhToan', RESEED, 0);

INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SoDienThoai, CMND, DiaChi)
VALUES 
(N'Nguyễn Thanh Thanh', '1985-05-12', N'Nữ', '0934589245', '32532311', N'An Giang'),
(N'Lê Thị Nhi', '1992-03-10', N'Nữ', '0925332222', '27321322', N'Hồ Chí Minh'),
(N'Phan Văn Thành Nam', '1995-11-17', N'Nam', '0911742681', '11247313', N'Nha Trang'),
(N'Lâm Tinh Nhan', '2000-05-12', N'Nữ', '0911174732', '19874641', N'Đồng Tháp');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaNV, VaiTro)
VALUES 
('admin', 'admin123', 1, N'Quản lý'),
('letan1', '123456', 2, N'Lễ tân');

INSERT INTO KhachHang (HoTen, CMND, SoDienThoai, DiaChi, QuocTich)
VALUES 
(N'Nguyễn Văn A', '1234335389', '0909125756', N'123 Lê Lợi, Q1, TP.HCM', N'Việt Nam'),
(N'Trần Thị B', '234335890', '0912125556', N'45 Hai Bà Trưng, Q5, TP.HCM', N'Việt Nam'),
(N'Lâm Văn C', '123643389', '0339124556', N'39 Âu Cơ, Q3, TP.HCM', N'Việt Nam'),
(N'Thái Thị B', '275567890', '0912199956', N'759 Nguyễn Bình, Q7, TP.HCM', N'Việt Nam');

INSERT INTO LoaiPhong (TenLoai, SoNguoiToiDa)
VALUES 
(N'Phòng đơn', 2),
(N'Phòng đôi', 4),
(N'Phòng VIP', 2);

INSERT INTO Phong (TenPhong, MaLoai, TinhTrang, MoTa)
VALUES 
(N'101', 1, N'Trống', N'Phòng đơn có cửa sổ'),
(N'102', 2, N'Trống', N'Phòng đôi có ban công'),
(N'103', 2, N'Trống', N'Phòng đôi có ban công'),
(N'201', 1, N'Trống', N'Phòng đơn có cửa sổ'),
(N'202', 2, N'Trống', N'Phòng đôi có ban công'),
(N'203', 1, N'Trống', N'Phòng đơn có cửa sổ'),
(N'301', 3, N'Trống', N'Phòng VIP view biển'),
(N'401', 3, N'Trống', N'Phòng VIP view núi'),
(N'501', 3, N'Trống', N'Phòng VIP view biển');
INSERT INTO GiaPhongTheoMua (MaLoai, Gia, TuNgay, DenNgay)
VALUES 
(1, 500000, '2025-01-01', '2025-12-31'),
(2, 800000, '2025-01-01', '2025-12-31'),
(3, 1600000, '2025-01-01', '2025-12-31');


CREATE TABLE DichVu (
    MaDV INT PRIMARY KEY IDENTITY,
    TenDV NVARCHAR(100),
    DonGia DECIMAL(18, 2)
);
INSERT INTO DichVu (TenDV, DonGia)
VALUES 
(N'Nước suối', 10000),
(N'Nước ngọt', 20000),
(N'Bánh snack', 20000),
(N'Trái cây', 30000),
(N'Giặt ủi', 50000),
(N'Gọi taxi hộ', 20000),
(N'Buffet sáng', 100000);
CREATE TABLE PhuThuPhong (
    MaDatPhong INT PRIMARY KEY,
    SoNgayTre INT,
    TienPhat DECIMAL(18, 2),
    FOREIGN KEY (MaDatPhong) REFERENCES DatPhong(MaDatPhong)
);
select *
from ThanhToan
ALTER TABLE ThanhToan
ADD TienDichVu DECIMAL(18, 2) DEFAULT 0,
    TienPhat DECIMAL(18, 2) DEFAULT 0;
CREATE TABLE ChiTietDichVu (
    MaDatPhong INT,
    MaDV INT,
    SoLuong INT,
    PRIMARY KEY (MaDatPhong, MaDV),
    FOREIGN KEY (MaDatPhong) REFERENCES DatPhong(MaDatPhong),
    FOREIGN KEY (MaDV) REFERENCES DichVu(MaDV)
);

CREATE TABLE KhachHangPhuThuoc (
    MaKHPhuThuoc INT PRIMARY KEY IDENTITY,
    HoTen NVARCHAR(100) NOT NULL,
    CMND NVARCHAR(20) NOT NULL
);
CREATE TABLE KhachHangPhuThuoc_DatPhong (
    MaDatPhong INT NOT NULL,
    MaKHPhuThuoc INT NOT NULL,
    PRIMARY KEY (MaDatPhong, MaKHPhuThuoc),
    FOREIGN KEY (MaDatPhong) REFERENCES DatPhong(MaDatPhong),
    FOREIGN KEY (MaKHPhuThuoc) REFERENCES KhachHangPhuThuoc(MaKHPhuThuoc)
);

select *
from KhachHangPhuThuoc
select *
from KhachHangPhuThuoc_DatPhong