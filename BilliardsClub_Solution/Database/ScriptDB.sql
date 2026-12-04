-- =============================================
-- BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ
-- Cơ sở dữ liệu: BilliardsDB
-- =============================================
USE master;
GO
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'BilliardsDB')
BEGIN
    ALTER DATABASE BilliardsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BilliardsDB;
END
GO
CREATE DATABASE BilliardsDB;
GO
USE BilliardsDB;
GO

-- 1.1 Bảng BanBida
CREATE TABLE BanBida (
    MaBan INT PRIMARY KEY IDENTITY(1,1),
    TenBan NVARCHAR(50) NOT NULL,
    LoaiBan NVARCHAR(30) NOT NULL,
    GiaTheoGio DECIMAL(18,2) NOT NULL,
    TrangThai NVARCHAR(20) DEFAULT N'Trống' CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

-- 1.2 Bảng MenuDichVu
CREATE TABLE MenuDichVu (
    MaDV INT PRIMARY KEY IDENTITY(1,1),
    TenDV NVARCHAR(100) NOT NULL,
    LoaiDV NVARCHAR(30) NOT NULL, -- N'Đồ uống', N'Đồ ăn', N'Phụ kiện'
    DonGia DECIMAL(18,2) NOT NULL,
    TonKho INT DEFAULT 0
);
GO

-- 1.3 Bảng HoaDon
CREATE TABLE HoaDon (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    MaBan INT FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau DATETIME NOT NULL,
    GioKetThuc DATETIME NULL,
    TienGioChoi DECIMAL(18,2) DEFAULT 0,
    TienDichVu DECIMAL(18,2) DEFAULT 0,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    TrangThai BIT DEFAULT 0 -- 0: Chưa thanh toán, 1: Đã thanh toán
);
GO

-- 1.4 Bảng ChiTietHoaDon
CREATE TABLE ChiTietHoaDon (
    MaHD INT FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaDV INT FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong INT CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaHD, MaDV)
);
GO

-- =============================================
-- DỮ LIỆU MẪU (SAMPLE DATA)
-- =============================================
INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Lỗ 02', N'Pool (Lỗ)', 60000, N'Trống'),
(N'Bàn Lỗ 03', N'Pool (Lỗ)', 65000, N'Trống'),
(N'Bàn Lỗ 04', N'Pool (Lỗ)', 65000, N'Bảo trì'),
(N'Bàn Carom 01', N'Carom (Phăng)', 80000, N'Trống'),
(N'Bàn Carom 02', N'Carom (Phăng)', 80000, N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker', 120000, N'Trống'),
(N'Bàn Snooker VIP 02', N'Snooker', 120000, N'Trống');
GO

INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting Dâu', N'Đồ uống', 15000, 8),
(N'Bò húc (RedBull Thái)', N'Đồ uống', 18000, 7),
(N'Nước suối Aquafina', N'Đồ uống', 10000, 50),
(N'Trà xanh Không Độ', N'Đồ uống', 15000, 35),
(N'Mì xào bò trứng', N'Đồ ăn', 35000, 5),
(N'Cơm chiên dương châu', N'Đồ ăn', 40000, 15),
(N'Khoai tây chiên', N'Đồ ăn', 25000, 20),
(N'Khăn lạnh cao cấp', N'Đồ uống', 5000, 9),
(N'Thuê gậy Carbon Pro', N'Phụ kiện', 50000, 12),
(N'Lơ (Phấn) bida cao cấp', N'Phụ kiện', 10000, 30);
GO

-- Thêm một số hóa đơn lịch sử đã thanh toán để phục vụ Thống Kê & Báo Cáo
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1, DATEADD(HOUR, -50, GETDATE()), DATEADD(HOUR, -48, GETDATE()), 120000, 65000, 0, 1),
(2, DATEADD(HOUR, -46, GETDATE()), DATEADD(HOUR, -44, GETDATE()), 120000, 45000, 10000, 1),
(5, DATEADD(HOUR, -28, GETDATE()), DATEADD(HOUR, -25, GETDATE()), 240000, 110000, 20000, 1),
(7, DATEADD(HOUR, -22, GETDATE()), DATEADD(HOUR, -20, GETDATE()), 240000, 150000, 0, 1),
(1, DATEADD(HOUR, -5, GETDATE()), DATEADD(HOUR, -3, GETDATE()), 120000, 80000, 0, 1);
GO

INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(1, 1, 2, 15000), (1, 5, 1, 35000),
(2, 2, 2, 18000), (2, 8, 2, 5000),
(3, 1, 4, 15000), (3, 9, 1, 50000),
(4, 6, 2, 40000), (4, 2, 3, 18000),
(5, 1, 3, 15000), (5, 5, 1, 35000);
GO
