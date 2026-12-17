/* =============================================================
   CSDL: QuanLyKhoHang  -  Đồ án môn Công nghệ XML - Nhóm 09
   Hệ quản trị: Microsoft SQL Server (LocalDB / Express)
   ============================================================= */
USE master;
GO
IF DB_ID(N'QuanLyKhoHang') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyKhoHang SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyKhoHang;
END
GO
CREATE DATABASE QuanLyKhoHang;
GO
USE QuanLyKhoHang;
GO

CREATE TABLE LoaiHang (
    MaLoai      VARCHAR(10)    NOT NULL PRIMARY KEY,
    TenLoai     NVARCHAR(100)  NOT NULL,
    MoTa        NVARCHAR(255)  NULL
);

CREATE TABLE NhaCungCap (
    MaNCC       VARCHAR(10)    NOT NULL PRIMARY KEY,
    TenNCC      NVARCHAR(150)  NOT NULL,
    DiaChi      NVARCHAR(255)  NOT NULL,
    SoDienThoai VARCHAR(11)    NOT NULL,
    Email       VARCHAR(100)   NULL
);

CREATE TABLE NhanVien (
    MaNV        VARCHAR(10)    NOT NULL PRIMARY KEY,
    HoTen       NVARCHAR(100)  NOT NULL,
    GioiTinh    NVARCHAR(5)    NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    NgaySinh    DATE           NOT NULL,
    SoDienThoai VARCHAR(11)    NOT NULL,
    DiaChi      NVARCHAR(255)  NOT NULL,
    ChucVu      NVARCHAR(50)   NOT NULL
);

CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(30)    NOT NULL PRIMARY KEY,
    MatKhau     VARCHAR(64)    NOT NULL,            -- SHA-256 (hex)
    MaNV        VARCHAR(10)    NOT NULL UNIQUE REFERENCES NhanVien(MaNV),
    Quyen       VARCHAR(10)    NOT NULL CHECK (Quyen IN ('Admin', 'NhanVien'))
);

CREATE TABLE HangHoa (
    MaHang         VARCHAR(10)    NOT NULL PRIMARY KEY,
    TenHang        NVARCHAR(150)  NOT NULL,
    MaLoai         VARCHAR(10)    NOT NULL REFERENCES LoaiHang(MaLoai),
    DonViTinh      NVARCHAR(20)   NOT NULL,
    DonGia         DECIMAL(18,0)  NOT NULL CHECK (DonGia >= 0),
    SoLuongTon     INT            NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    MucTonToiThieu INT            NOT NULL DEFAULT 0 CHECK (MucTonToiThieu >= 0)
);

CREATE TABLE PhieuNhap (
    MaPN        VARCHAR(10)    NOT NULL PRIMARY KEY,
    NgayNhap    DATE           NOT NULL,
    MaNCC       VARCHAR(10)    NOT NULL REFERENCES NhaCungCap(MaNCC),
    MaNV        VARCHAR(10)    NOT NULL REFERENCES NhanVien(MaNV),
    GhiChu      NVARCHAR(255)  NULL
);

CREATE TABLE ChiTietPhieuNhap (
    MaPN        VARCHAR(10)    NOT NULL REFERENCES PhieuNhap(MaPN),
    MaHang      VARCHAR(10)    NOT NULL REFERENCES HangHoa(MaHang),
    SoLuong     INT            NOT NULL CHECK (SoLuong > 0),
    DonGiaNhap  DECIMAL(18,0)  NOT NULL CHECK (DonGiaNhap >= 0),
    PRIMARY KEY (MaPN, MaHang)
);

CREATE TABLE PhieuXuat (
    MaPX        VARCHAR(10)    NOT NULL PRIMARY KEY,
    NgayXuat    DATE           NOT NULL,
    MaNV        VARCHAR(10)    NOT NULL REFERENCES NhanVien(MaNV),
    NoiNhan     NVARCHAR(255)  NOT NULL,
    GhiChu      NVARCHAR(255)  NULL
);

CREATE TABLE ChiTietPhieuXuat (
    MaPX        VARCHAR(10)    NOT NULL REFERENCES PhieuXuat(MaPX),
    MaHang      VARCHAR(10)    NOT NULL REFERENCES HangHoa(MaHang),
    SoLuong     INT            NOT NULL CHECK (SoLuong > 0),
    DonGiaXuat  DECIMAL(18,0)  NOT NULL CHECK (DonGiaXuat >= 0),
    PRIMARY KEY (MaPX, MaHang)
);
GO


/* ================= DỮ LIỆU MẪU ================= */

INSERT INTO LoaiHang VALUES (N'LH01', N'Thiết bị điện tử', N'Điện thoại, máy tính, phụ kiện điện tử');
INSERT INTO LoaiHang VALUES (N'LH02', N'Đồ gia dụng', N'Nồi cơm, quạt, ấm siêu tốc, đồ dùng nhà bếp');
INSERT INTO LoaiHang VALUES (N'LH03', N'Văn phòng phẩm', N'Giấy, bút, sổ, dụng cụ văn phòng');
INSERT INTO LoaiHang VALUES (N'LH04', N'Thực phẩm khô', N'Mì, gạo, đường, gia vị đóng gói');
INSERT INTO LoaiHang VALUES (N'LH05', N'Đồ uống', N'Nước suối, nước ngọt, cà phê đóng gói');

INSERT INTO NhaCungCap VALUES (N'NCC01', N'Công ty TNHH Điện tử Miền Trung', N'45 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', N'02363812345', N'lienhe@dientumientrung.vn');
INSERT INTO NhaCungCap VALUES (N'NCC02', N'Công ty CP Gia dụng Sơn Trà', N'120 Ngô Quyền, Sơn Trà, Đà Nẵng', N'02363955678', N'sales@giadungsontra.vn');
INSERT INTO NhaCungCap VALUES (N'NCC03', N'Nhà sách và VPP Hòa Khánh', N'210 Âu Cơ, Liên Chiểu, Đà Nẵng', N'0905123456', N'vpphoakhanh@gmail.com');
INSERT INTO NhaCungCap VALUES (N'NCC04', N'Công ty Thực phẩm Sông Hàn', N'18 Bạch Đằng, Hải Châu, Đà Nẵng', N'0935222333', N'kinhdoanh@songhanfood.vn');

INSERT INTO NhanVien VALUES (N'NV01', N'Trần Minh Quân', N'Nam', N'1990-05-12', N'0905111222', N'12 Lê Duẩn, Hải Châu, Đà Nẵng', N'Quản lý kho');
INSERT INTO NhanVien VALUES (N'NV02', N'Lê Thị Thu Hà', N'Nữ', N'1996-09-03', N'0914333444', N'56 Tôn Đức Thắng, Liên Chiểu, Đà Nẵng', N'Thủ kho');
INSERT INTO NhanVien VALUES (N'NV03', N'Phạm Văn Đức', N'Nam', N'1998-02-20', N'0935555666', N'89 Điện Biên Phủ, Thanh Khê, Đà Nẵng', N'Nhân viên kho');
INSERT INTO NhanVien VALUES (N'NV04', N'Võ Ngọc Ánh', N'Nữ', N'2000-11-15', N'0987777888', N'23 Hoàng Diệu, Hải Châu, Đà Nẵng', N'Nhân viên kho');

INSERT INTO TaiKhoan VALUES (N'admin', N'240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', N'NV01', N'Admin');
INSERT INTO TaiKhoan VALUES (N'thukho', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NV02', N'NhanVien');
INSERT INTO TaiKhoan VALUES (N'nhanvien', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NV03', N'NhanVien');

INSERT INTO HangHoa VALUES (N'HH001', N'Tai nghe Bluetooth Sony WH-CH520', N'LH01', N'Cái', 1290000, 12, 5);
INSERT INTO HangHoa VALUES (N'HH002', N'Chuột không dây Logitech M331', N'LH01', N'Cái', 390000, 35, 10);
INSERT INTO HangHoa VALUES (N'HH003', N'Bàn phím cơ Akko 3068B', N'LH01', N'Cái', 1590000, 3, 5);
INSERT INTO HangHoa VALUES (N'HH004', N'Sạc dự phòng Anker 10000mAh', N'LH01', N'Cái', 590000, 15, 8);
INSERT INTO HangHoa VALUES (N'HH005', N'Nồi cơm điện Sharp 1.8L', N'LH02', N'Cái', 990000, 3, 5);
INSERT INTO HangHoa VALUES (N'HH006', N'Ấm siêu tốc Sunhouse 1.7L', N'LH02', N'Cái', 290000, 12, 10);
INSERT INTO HangHoa VALUES (N'HH007', N'Quạt đứng Senko DH1600', N'LH02', N'Cái', 450000, 8, 5);
INSERT INTO HangHoa VALUES (N'HH008', N'Giấy in Double A A4 70gsm', N'LH03', N'Ram', 85000, 15, 20);
INSERT INTO HangHoa VALUES (N'HH009', N'Bút bi Thiên Long TL-027', N'LH03', N'Hộp', 60000, 50, 15);
INSERT INTO HangHoa VALUES (N'HH010', N'Sổ lò xo Campus A5', N'LH03', N'Quyển', 25000, 40, 30);
INSERT INTO HangHoa VALUES (N'HH011', N'Mì Hảo Hảo tôm chua cay', N'LH04', N'Thùng', 115000, 25, 20);
INSERT INTO HangHoa VALUES (N'HH012', N'Gạo ST25 túi 5kg', N'LH04', N'Túi', 185000, 10, 15);
INSERT INTO HangHoa VALUES (N'HH013', N'Đường tinh luyện Biên Hòa 1kg', N'LH04', N'Gói', 28000, 50, 25);
INSERT INTO HangHoa VALUES (N'HH014', N'Nước suối Lavie 500ml', N'LH05', N'Thùng', 95000, 30, 20);
INSERT INTO HangHoa VALUES (N'HH015', N'Cà phê G7 hòa tan 3in1', N'LH05', N'Hộp', 52000, 30, 20);

INSERT INTO PhieuNhap VALUES (N'PN001', N'2026-10-02', N'NCC01', N'NV02', N'Nhập hàng điện tử đầu tháng 10');
INSERT INTO PhieuNhap VALUES (N'PN002', N'2026-10-05', N'NCC02', N'NV02', N'Nhập đồ gia dụng');
INSERT INTO PhieuNhap VALUES (N'PN003', N'2026-10-10', N'NCC03', N'NV03', N'Nhập văn phòng phẩm quý IV');
INSERT INTO PhieuNhap VALUES (N'PN004', N'2026-10-18', N'NCC04', N'NV03', N'Nhập thực phẩm và đồ uống');
INSERT INTO PhieuNhap VALUES (N'PN005', N'2026-11-03', N'NCC01', N'NV02', N'Bổ sung hàng điện tử');

INSERT INTO ChiTietPhieuNhap VALUES (N'PN001', N'HH001', 20, 1050000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN001', N'HH002', 40, 300000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN001', N'HH003', 10, 1300000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN001', N'HH004', 25, 470000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN002', N'HH005', 12, 820000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN002', N'HH006', 30, 220000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN002', N'HH007', 8, 360000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN003', N'HH008', 100, 70000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN003', N'HH009', 50, 45000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN003', N'HH010', 120, 18000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN004', N'HH011', 60, 98000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN004', N'HH012', 40, 160000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN004', N'HH013', 80, 22000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN004', N'HH014', 70, 80000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN004', N'HH015', 50, 42000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN005', N'HH002', 20, 300000);
INSERT INTO ChiTietPhieuNhap VALUES (N'PN005', N'HH004', 10, 470000);

INSERT INTO PhieuXuat VALUES (N'PX001', N'2026-10-12', N'NV03', N'Cửa hàng số 1 - 78 Hùng Vương', N'Xuất bán lẻ');
INSERT INTO PhieuXuat VALUES (N'PX002', N'2026-10-20', N'NV04', N'Cửa hàng số 2 - 15 Nguyễn Lương Bằng', N'Xuất bổ sung quầy');
INSERT INTO PhieuXuat VALUES (N'PX003', N'2026-11-08', N'NV03', N'Công ty TNHH ABC - khách sỉ', N'Xuất theo đơn đặt hàng');
INSERT INTO PhieuXuat VALUES (N'PX004', N'2026-11-20', N'NV04', N'Cửa hàng số 1 - 78 Hùng Vương', N'Xuất hàng cuối tháng');

INSERT INTO ChiTietPhieuXuat VALUES (N'PX001', N'HH001', 8, 1290000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX001', N'HH002', 25, 390000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX001', N'HH006', 18, 290000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX002', N'HH008', 85, 85000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX002', N'HH010', 80, 25000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX002', N'HH011', 35, 115000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX003', N'HH003', 7, 1590000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX003', N'HH005', 9, 990000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX003', N'HH014', 40, 95000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX003', N'HH015', 20, 52000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX004', N'HH004', 20, 590000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX004', N'HH012', 30, 185000);
INSERT INTO ChiTietPhieuXuat VALUES (N'PX004', N'HH013', 30, 28000);

GO

-- Tài khoản mẫu: admin / admin123 (Admin),  thukho / 123456,  nhanvien / 123456 (NhanVien)
