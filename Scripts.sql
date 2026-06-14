-- ============================================================
-- Database: QLHangTonKho
-- ============================================================

-- ============================================================
-- 1. TẠO DATABASE
-- ============================================================
CREATE DATABASE QLHangTonKho;
GO

USE QLHangTonKho;
GO

-- ============================================================
-- 2. BẢNG NGHIỆP VỤ CHÍNH 
-- ============================================================

-- BẢNG 1: DANH MỤC (LoaiHang)
CREATE TABLE LoaiHang (
    MaLoai      INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai     NVARCHAR(100)   NOT NULL,
    MoTa        NVARCHAR(255)   NULL
);
GO

-- BẢNG 2: ĐƠN VỊ TÍNH (DonViTinh)
CREATE TABLE DonViTinh (
    MaDVT       INT IDENTITY(1,1) PRIMARY KEY,
    TenDVT      NVARCHAR(50)    NOT NULL
);
GO

-- BẢNG 3: NHÀ CUNG CẤP (NhaCungCap)
CREATE TABLE NhaCungCap (
    MaNCC        INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC       NVARCHAR(150)   NOT NULL,
    DiaChi       NVARCHAR(255)   NULL,
    DienThoai    VARCHAR(20)     NULL,
    Email        VARCHAR(100)    NULL,
    TrangThai    BIT             NOT NULL DEFAULT 1
);
GO

-- BẢNG 4: HÀNG HÓA (HangHoa)
CREATE TABLE HangHoa (
    MaHang      INT IDENTITY(1,1) PRIMARY KEY,
    TenHang     NVARCHAR(200)   NOT NULL,
    MaLoai      INT             NOT NULL,
    MaDVT       INT             NOT NULL,
    GiaNhap     DECIMAL(18,2)   NOT NULL DEFAULT 0,
    GiaBan      DECIMAL(18,2)   NOT NULL DEFAULT 0,
    SoLuongTon  INT             NOT NULL DEFAULT 0,
    MucToiThieu INT             NOT NULL DEFAULT 5,
    MoTa        NVARCHAR(500)   NULL,
    TrangThai   BIT             NOT NULL DEFAULT 1,
    NgayTao     DATETIME        NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_HangHoa_LoaiHang   FOREIGN KEY (MaLoai) REFERENCES LoaiHang(MaLoai),
    CONSTRAINT FK_HangHoa_DonViTinh  FOREIGN KEY (MaDVT)  REFERENCES DonViTinh(MaDVT),
    CONSTRAINT CK_TonKho_KhongAm CHECK (SoLuongTon >= 0)
);
GO

-- BẢNG 5: PHIẾU NHẬP KHO (PhieuNhap)
CREATE TABLE PhieuNhap (
    MaPhieuNhap INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC       INT             NOT NULL,
    NgayNhap    DATETIME        NOT NULL DEFAULT GETDATE(),
    TongTien    DECIMAL(18,2)   NOT NULL DEFAULT 0,
    GhiChu      NVARCHAR(500)   NULL,

    CONSTRAINT FK_PhieuNhap_NCC FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);
GO

-- BẢNG 6: CHI TIẾT PHIẾU NHẬP (ChiTietNhap)
CREATE TABLE ChiTietNhap (
    MaCTNhap    INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieuNhap INT             NOT NULL,
    MaHang      INT             NOT NULL,
    SoLuong     INT             NOT NULL CHECK (SoLuong > 0),
    DonGia      DECIMAL(18,2)   NOT NULL CHECK (DonGia >= 0),
    ThanhTien   AS (SoLuong * DonGia) PERSISTED,

    CONSTRAINT FK_CTNhap_PhieuNhap FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhap(MaPhieuNhap),
    CONSTRAINT FK_CTNhap_HangHoa   FOREIGN KEY (MaHang)      REFERENCES HangHoa(MaHang)
);
GO

-- BẢNG 7: PHIẾU XUẤT KHO (PhieuXuat)
CREATE TABLE PhieuXuat (
    MaPhieuXuat INT IDENTITY(1,1) PRIMARY KEY,
    NgayXuat    DATETIME        NOT NULL DEFAULT GETDATE(),
    LyDo        NVARCHAR(255)   NULL,
    TongTien    DECIMAL(18,2)   NOT NULL DEFAULT 0,
    GhiChu      NVARCHAR(500)   NULL
);
GO

-- BẢNG 8: CHI TIẾT PHIẾU XUẤT (ChiTietXuat)
CREATE TABLE ChiTietXuat (
    MaCTXuat    INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieuXuat INT             NOT NULL,
    MaHang      INT             NOT NULL,
    SoLuong     INT             NOT NULL CHECK (SoLuong > 0),
    DonGia      DECIMAL(18,2)   NOT NULL CHECK (DonGia >= 0),
    ThanhTien   AS (SoLuong * DonGia) PERSISTED,

    CONSTRAINT FK_CTXuat_PhieuXuat FOREIGN KEY (MaPhieuXuat) REFERENCES PhieuXuat(MaPhieuXuat),
    CONSTRAINT FK_CTXuat_HangHoa   FOREIGN KEY (MaHang)      REFERENCES HangHoa(MaHang)
);
GO

-- ============================================================
-- 3. BẢNG PHÂN QUYỀN VÀ TÀI KHOẢN 
-- ============================================================

-- BẢNG 9: NHÓM QUYỀN (NhomQuyen)
CREATE TABLE NhomQuyen (
    MaNhom      INT IDENTITY(1,1) PRIMARY KEY,
    TenNhom     NVARCHAR(50)    NOT NULL,
    MoTa        NVARCHAR(200)   NULL,
    Quyen_XemHangHoa     BIT NOT NULL DEFAULT 1,
    Quyen_SuaHangHoa     BIT NOT NULL DEFAULT 0,
    Quyen_XemNCC         BIT NOT NULL DEFAULT 1,
    Quyen_SuaNCC         BIT NOT NULL DEFAULT 0,
    Quyen_XemPhieuNhap   BIT NOT NULL DEFAULT 1,
    Quyen_TaoPhieuNhap   BIT NOT NULL DEFAULT 0,
    Quyen_XemPhieuXuat   BIT NOT NULL DEFAULT 1,
    Quyen_TaoPhieuXuat   BIT NOT NULL DEFAULT 0,
    Quyen_XemBaoCao      BIT NOT NULL DEFAULT 1,
    Quyen_QuanLyTaiKhoan BIT NOT NULL DEFAULT 0
);
GO

-- BẢNG 10: TÀI KHOẢN NGƯỜI DÙNG (TaiKhoan)
CREATE TABLE TaiKhoan (
    MaTK        INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50)     NOT NULL UNIQUE,
    MatKhau     VARCHAR(256)    NOT NULL,
    HoTen       NVARCHAR(100)   NOT NULL,
    Email       VARCHAR(100)    NULL,
    MaNhom      INT             NOT NULL,
    TrangThai   BIT             NOT NULL DEFAULT 1,
    NgayTao     DATETIME        NOT NULL DEFAULT GETDATE(),
    NgayDangNhapCuoi DATETIME   NULL,

    CONSTRAINT FK_TaiKhoan_NhomQuyen FOREIGN KEY (MaNhom) REFERENCES NhomQuyen(MaNhom)
);
GO

-- ============================================================
-- 4. DỮ LIỆU MẪU
-- ============================================================

-- LoaiHang
INSERT INTO LoaiHang (TenLoai, MoTa) VALUES
(N'Điện tử',        N'Các thiết bị điện tử, điện gia dụng'),
(N'Văn phòng phẩm', N'Giấy, bút, dụng cụ văn phòng'),
(N'Thực phẩm',      N'Đồ ăn, đồ uống đóng gói'),
(N'May mặc',        N'Quần áo, phụ kiện thời trang'),
(N'Điện thoại', N'Smartphone, phụ kiện di động'),
(N'Mỹ phẩm', N'Sữa rửa mặt, kem dưỡng, trang điểm'),
(N'Đồ gia dụng', N'Nồi, chảo, máy xay, bếp từ'),
(N'Thể thao', N'Dụng cụ tập luyện, thảm, tạ'),
(N'Đồ chơi trẻ em', N'Lego, búp bê, xe điều khiển'),
(N'Thiết bị văn phòng', N'Máy in, mực in, máy chiếu'),
(N'Thực phẩm chức năng', N'Vitamin, Omega, canxi'),
(N'Phụ kiện ô tô', N'Camera lùi, thảm lót, gương'),
(N'Thời trang nam', N'Áo sơ mi, quần tây, thắt lưng'),
(N'Thời trang nữ', N'Váy, đầm, túi xách');
GO

-- DonViTinh
INSERT INTO DonViTinh (TenDVT) VALUES
(N'Cái'), (N'Hộp'), (N'Thùng'), (N'Kg'), (N'Lít'), (N'Bộ'),
(N'Chiếc'), (N'Túi'), (N'Lon'), (N'Chai'), (N'Cuộn'), (N'Tấm'), 
(N'Đôi'), (N'Bịch'), (N'Hũ'), (N'Lốc');
GO

-- NhaCungCap
INSERT INTO NhaCungCap (TenNCC, DiaChi, DienThoai, Email) VALUES
(N'Công ty TNHH ABC', N'123 Nguyễn Huệ, Q1, TP.HCM', '0901234567', 'abc@cty.vn'),
(N'Nhà phân phối XYZ', N'456 Lê Lợi, Q3, TP.HCM', '0907654321', 'xyz@npp.vn'),
(N'Công ty CP Phú Thịnh', N'789 CMT8, Tân Bình, TP.HCM', '0912345678', 'phuthinh@pt.vn'),
(N'Công ty TNHH Điện tử Bình Minh', N'12 Trần Hưng Đạo, Hà Nội', '0981112223', 'bm@dientu.vn'),
(N'Siêu thị Văn phòng phẩm Hồng Hà', N'56 Lê Duẩn, Đà Nẵng', '0913334445', 'hongha@vp.vn'),
(N'Nhà phân phối Thực phẩm sạch Xanh', N'89 Cách Mạng Tháng 8, Cần Thơ', '0975556667', 'xanh@thucpham.vn'),
(N'Công ty May mặc Á Châu', N'45 Nguyễn Trãi, Bình Dương', '0908889990', 'achau@may.vn'),
(N'Phân phối Mỹ phẩm Hàn Quốc', N'23 Lý Tự Trọng, Nha Trang', '0934445556', 'myphamkorea@han.vn'),
(N'Công ty CP Đồ gia dụng Việt', N'67 Phan Chu Trinh, Hải Phòng', '0967778889', 'dogiadung@viet.vn'),
(N'Thể thao ProSport', N'14 Võ Thị Sáu, TP.HCM', '0943334447', 'prosport@thethao.vn'),
(N'Đồ chơi Tuổi Thần Tiên', N'32 Nguyễn Huệ, Huế', '0971112224', 'dochoi@tientien.vn'),
(N'Thực phẩm chức năng NutriLife', N'78 Điện Biên Phủ, Quảng Ninh', '0985556668', 'nutrilife@tpcn.vn'),
(N'Phụ tùng ô tô Tân Phát', N'101 Giải Phóng, Vũng Tàu', '0912223336', 'tanphat@oto.vn');
GO

-- HangHoa
INSERT INTO HangHoa (TenHang, MaLoai, MaDVT, GiaNhap, GiaBan, SoLuongTon, MucToiThieu) VALUES
(N'Laptop Dell Inspiron 15',   1, 1,  18000000, 22000000, 10, 3),
(N'Chuột không dây Logitech',  1, 1,    200000,   350000, 50, 5),
(N'Bàn phím cơ Akko 3087',     1, 1,    700000,  1000000, 25, 5),
(N'Giấy A4 Double A 500 tờ',   2, 2,     70000,   100000, 80, 10),
(N'Bút bi Thiên Long FO-03',   2, 2,     20000,    35000,  0,  5),
(N'Mì gói Hảo Hảo (thùng)',    3, 3,    130000,   165000, 30,  5),
(N'Nước suối Lavie 500ml',      3, 6,     80000,   120000, 2,  5),
(N'Áo thun basic unisex',       4, 1,     80000,   180000, 0, 10),
(N'iPhone 14 Pro Max', 5, 1, 25000000, 29000000, 8, 2),
(N'Tai nghe Bluetooth Sony', 1, 1, 1200000, 1800000, 15, 3),
(N'Kéo cắt giấy Đài Loan', 2, 1, 15000, 30000, 40, 5),
(N'Sổ tay bìa da A5', 2, 1, 45000, 85000, 25, 4),
(N'Bánh quy Oreo 136g', 3, 4, 25000, 42000, 60, 10),
(N'Trà xanh C2 355ml', 3, 4, 7000, 12000, 200, 30),
(N'Quần jeans nam', 4, 1, 120000, 250000, 22, 5),
(N'Váy công sở nữ', 4, 1, 150000, 320000, 18, 4),
(N'Samsung Galaxy S23', 5, 1, 18000000, 23000000, 5, 2),
(N'Cáp sạc nhanh Type-C', 5, 1, 120000, 250000, 100, 15),
(N'Sữa rửa mặt Innisfree', 6, 4, 150000, 280000, 30, 5),
(N'Son môi 3CE', 6, 1, 180000, 350000, 45, 6),
(N'Máy xay sinh tố Philips', 7, 1, 800000, 1350000, 12, 3),
(N'Bếp từ đơn Sunhouse', 7, 1, 550000, 980000, 1, 3),
(N'Thảm tập yoga cao cấp', 8, 1, 180000, 350000, 0, 5),
(N'Tạ đơn 5kg', 8, 1, 250000, 450000, 18, 4),
(N'Lego thành trì', 9, 1, 450000, 780000, 0, 2),
(N'Búp bê Barbie', 9, 1, 220000, 450000, 20, 4),
(N'Máy in HP Laser', 10, 1, 2800000, 4200000, 6, 2),
(N'Mực in Canon 810', 10, 1, 280000, 550000, 15, 3),
(N'Omega 3-6-9 Nature', 11, 9, 320000, 590000, 12, 3),
(N'Vitamin C sủi', 11, 5, 90000, 180000, 40, 8),
(N'Camera lùi ô tô', 12, 1, 950000, 1850000, 7, 2),
(N'Thảm lót sàn 3D', 12, 8, 550000, 1100000, 10, 3),
(N'Áo sơ mi trắng cổ đức', 13, 1, 140000, 290000, 0, 5),
(N'Thắt lưng da bò', 13, 1, 180000, 380000, 20, 4),
(N'Túi xách thời trang', 14, 1, 320000, 750000, 12, 3),
(N'Đầm dự tiệc', 14, 1, 400000, 990000, 8, 2);
GO

-- NhomQuyen
INSERT INTO NhomQuyen (TenNhom, MoTa,
    Quyen_XemHangHoa, Quyen_SuaHangHoa,
    Quyen_XemNCC,     Quyen_SuaNCC,
    Quyen_XemPhieuNhap, Quyen_TaoPhieuNhap,
    Quyen_XemPhieuXuat, Quyen_TaoPhieuXuat,
    Quyen_XemBaoCao,  Quyen_QuanLyTaiKhoan)
VALUES
(N'Admin', N'Quản trị viên — toàn quyền hệ thống',
    1, 1,  1, 1,  1, 1,  1, 1,  1, 1),
(N'Nhân viên', N'Nhân viên kho — chỉ xem, không chỉnh sửa',
    1, 0,  1, 0,  1, 0,  1, 0,  1, 0);
GO

-- TaiKhoan (Mật khẩu: admin -> 'admin123', nhanvien -> '123')
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, Email, MaNhom) VALUES
('admin',  '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', N'Quản trị viên', 'admin@khohang.vn', 1),
('nhanvien1', 'bcb15f821479b4d5772bd0ca866c00ad5f926e3580720659cc80d39c9d09802a', N'Nguyễn Văn A', 'nva@khohang.vn', 2),
('nhanvien2', 'bcb15f821479b4d5772bd0ca866c00ad5f926e3580720659cc80d39c9d09802a', N'Trần Thị B', 'ttb@khohang.vn', 2),
('nhanvien3', 'bcb15f821479b4d5772bd0ca866c00ad5f926e3580720659cc80d39c9d09802a', N'Lê Văn C', 'nvc@khohang.vn', 2),
('nhanvien4', 'bcb15f821479b4d5772bd0ca866c00ad5f926e3580720659cc80d39c9d09802a', N'Phạm Thị D', 'ptd@khohang.vn', 2),
('nhanvien5', 'bcb15f821479b4d5772bd0ca866c00ad5f926e3580720659cc80d39c9d09802a', N'Hoàng Văn E', 'hve@khohang.vn', 2);
GO

-- ============================================================
-- THÊM DỮ LIỆU PHIẾU NHẬP MẪU
-- ============================================================

-- Phiếu nhập 1 (Nhập từ NCC ABC)
INSERT INTO PhieuNhap (MaNCC, NgayNhap, TongTien, GhiChu)
VALUES (1, '2024-06-01 10:30:00', 0, N'Nhập lô hàng mới');

-- Lấy ID phiếu nhập vừa tạo
DECLARE @PhieuNhap1 INT = SCOPE_IDENTITY();

-- Chi tiết phiếu nhập 1
INSERT INTO ChiTietNhap (MaPhieuNhap, MaHang, SoLuong, DonGia)
VALUES 
    (@PhieuNhap1, 1, 5, 18000000),
    (@PhieuNhap1, 2, 10, 200000),
    (@PhieuNhap1, 4, 20, 70000);

-- Cập nhật tổng tiền phiếu nhập 1
UPDATE PhieuNhap SET TongTien = (
    SELECT SUM(SoLuong * DonGia) FROM ChiTietNhap WHERE MaPhieuNhap = @PhieuNhap1
) WHERE MaPhieuNhap = @PhieuNhap1;

-- Phiếu nhập 2 (Nhập từ NCC XYZ)
INSERT INTO PhieuNhap (MaNCC, NgayNhap, TongTien, GhiChu)
VALUES (2, '2024-06-05 14:20:00', 0, N'Nhập thêm hàng tồn kho');

DECLARE @PhieuNhap2 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietNhap (MaPhieuNhap, MaHang, SoLuong, DonGia)
VALUES 
    (@PhieuNhap2, 6, 50, 130000),
    (@PhieuNhap2, 7, 30, 80000),
    (@PhieuNhap2, 9, 3, 25000000);

UPDATE PhieuNhap SET TongTien = (
    SELECT SUM(SoLuong * DonGia) FROM ChiTietNhap WHERE MaPhieuNhap = @PhieuNhap2
) WHERE MaPhieuNhap = @PhieuNhap2;

-- Phiếu nhập 3 (Nhập từ NCC Phú Thịnh)
INSERT INTO PhieuNhap (MaNCC, NgayNhap, TongTien, GhiChu)
VALUES (3, '2024-06-10 09:15:00', 0, N'Nhập hàng thời trang');

DECLARE @PhieuNhap3 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietNhap (MaPhieuNhap, MaHang, SoLuong, DonGia)
VALUES 
    (@PhieuNhap3, 15, 15, 120000),
    (@PhieuNhap3, 16, 10, 150000),
    (@PhieuNhap3, 18, 50, 120000);

UPDATE PhieuNhap SET TongTien = (
    SELECT SUM(SoLuong * DonGia) FROM ChiTietNhap WHERE MaPhieuNhap = @PhieuNhap3
) WHERE MaPhieuNhap = @PhieuNhap3;

-- ============================================================
-- THÊM DỮ LIỆU PHIẾU XUẤT MẪU
-- ============================================================

-- Phiếu xuất 1
INSERT INTO PhieuXuat (NgayXuat, LyDo, TongTien, GhiChu)
VALUES ('2024-06-02 15:30:00', N'Bán cho khách lẻ', 0, N'Đã thanh toán');

DECLARE @PhieuXuat1 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietXuat (MaPhieuXuat, MaHang, SoLuong, DonGia)
VALUES 
    (@PhieuXuat1, 1, 2, 22000000),
    (@PhieuXuat1, 2, 5, 350000);

UPDATE PhieuXuat SET TongTien = (
    SELECT SUM(SoLuong * DonGia) FROM ChiTietXuat WHERE MaPhieuXuat = @PhieuXuat1
) WHERE MaPhieuXuat = @PhieuXuat1;

-- Phiếu xuất 2
INSERT INTO PhieuXuat (NgayXuat, LyDo, TongTien, GhiChu)
VALUES ('2024-06-07 11:00:00', N'Xuất cho đại lý', 0, N'Nợ 30 ngày');

DECLARE @PhieuXuat2 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietXuat (MaPhieuXuat, MaHang, SoLuong, DonGia)
VALUES 
    (@PhieuXuat2, 4, 30, 100000),
    (@PhieuXuat2, 6, 20, 165000),
    (@PhieuXuat2, 7, 10, 120000);

UPDATE PhieuXuat SET TongTien = (
    SELECT SUM(SoLuong * DonGia) FROM ChiTietXuat WHERE MaPhieuXuat = @PhieuXuat2
) WHERE MaPhieuXuat = @PhieuXuat2;

-- Phiếu xuất 3
INSERT INTO PhieuXuat (NgayXuat, LyDo, TongTien, GhiChu)
VALUES ('2024-06-12 14:45:00', N'Bán cho khách sỉ', 0, N'Đã chuyển khoản');

DECLARE @PhieuXuat3 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietXuat (MaPhieuXuat, MaHang, SoLuong, DonGia)
VALUES 
    (@PhieuXuat3, 9, 1, 29000000),
    (@PhieuXuat3, 10, 5, 1800000);

UPDATE PhieuXuat SET TongTien = (
    SELECT SUM(SoLuong * DonGia) FROM ChiTietXuat WHERE MaPhieuXuat = @PhieuXuat3
) WHERE MaPhieuXuat = @PhieuXuat3;

-- ============================================================
-- CẬP NHẬT TỒN KHO SAU KHI NHẬP 
-- ============================================================


-- Cập nhật tồn kho từ phiếu nhập
UPDATE h SET h.SoLuongTon = h.SoLuongTon + ct.TongNhap
FROM HangHoa h
INNER JOIN (
    SELECT MaHang, SUM(SoLuong) AS TongNhap
    FROM ChiTietNhap
    GROUP BY MaHang
) ct ON h.MaHang = ct.MaHang;

-- Cập nhật tồn kho từ phiếu xuất
UPDATE h SET h.SoLuongTon = h.SoLuongTon - ct.TongXuat
FROM HangHoa h
INNER JOIN (
    SELECT MaHang, SUM(SoLuong) AS TongXuat
    FROM ChiTietXuat
    GROUP BY MaHang
) ct ON h.MaHang = ct.MaHang;

-- 
-- Thêm phiếu nhập mới năm 2026
INSERT INTO PhieuNhap (MaNCC, NgayNhap, TongTien, GhiChu)
VALUES (1, '2026-06-05 10:00:00', 0, N'Phiếu nhập tháng 6/2026');

DECLARE @pn2026 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietNhap (MaPhieuNhap, MaHang, SoLuong, DonGia)
VALUES 
    (@pn2026, 1, 5, 18000000),
    (@pn2026, 2, 10, 200000),
    (@pn2026, 15, 15, 120000);

UPDATE PhieuNhap SET TongTien = (
    SELECT SUM(SoLuong * DonGia) FROM ChiTietNhap WHERE MaPhieuNhap = @pn2026
) WHERE MaPhieuNhap = @pn2026;

-- Thêm phiếu xuất mới năm 2026
INSERT INTO PhieuXuat (NgayXuat, LyDo, TongTien, GhiChu)
VALUES ('2026-06-10 14:30:00', N'Bán hàng tháng 6/2026', 0, N'');

DECLARE @px2026 INT = SCOPE_IDENTITY();

INSERT INTO ChiTietXuat (MaPhieuXuat, MaHang, SoLuong, DonGia)
VALUES 
    (@px2026, 1, 2, 22000000),
    (@px2026, 4, 10, 100000);

UPDATE PhieuXuat SET TongTien = (
    SELECT SUM(SoLuong * DonGia) FROM ChiTietXuat WHERE MaPhieuXuat = @px2026
) WHERE MaPhieuXuat = @px2026;

-- ============================================================
-- 5. KIỂM TRA DỮ LIỆU
SELECT * FROM NhomQuyen;
SELECT tk.MaTK, tk.TenDangNhap, tk.HoTen, nq.TenNhom, tk.TrangThai
FROM TaiKhoan tk JOIN NhomQuyen nq ON tk.MaNhom = nq.MaNhom;
GO


-- ============================================================
-- THÔNG TIN ĐĂNG NHẬP
-- ============================================================
-- Admin: username = 'admin', password = 'admin123'
-- Nhân viên: username = 'nhanvien1'..'nhanvien5', password = '123'
-- ============================================================

