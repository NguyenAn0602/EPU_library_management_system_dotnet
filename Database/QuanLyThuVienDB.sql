CREATE DATABASE IF NOT EXISTS QuanLyThuVien CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE QuanLyThuVien;

-- Xóa bảng cũ nếu đã tồn tại (theo đúng thứ tự khóa ngoại: bảng con xóa trước, bảng cha xóa sau)
DROP TABLE IF EXISTS ViPham;
DROP TABLE IF EXISTS ChiTietPhieuMuon;
DROP TABLE IF EXISTS PhieuMuon;
DROP TABLE IF EXISTS DocGia;
DROP TABLE IF EXISTS Sach;
DROP TABLE IF EXISTS TheLoai;
DROP TABLE IF EXISTS NhaXuatBan;
DROP TABLE IF EXISTS NhanVien;
DROP TABLE IF EXISTS TaiKhoan;


-- =========================================================================
-- PHẦN 1: CÁC BẢNG CỦA NHÓM TRƯỞNG (MÀN HÌNH 1, 2, 3)
-- =========================================================================

-- 1. Bảng Tài Khoản (Màn hình 1 - Đăng nhập)
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhau VARCHAR(50) NOT NULL,
    Role VARCHAR(20) NOT NULL,
    MaNV VARCHAR(10)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO TaiKhoan VALUES ('admin', '123456', 'Quản trị viên', 'NV01');

-- 2. Bảng Thể Loại (Màn hình 2 - Danh mục)
CREATE TABLE TheLoai (
    MaTheLoai VARCHAR(10) PRIMARY KEY,
    TenTheLoai VARCHAR(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO TheLoai VALUES ('TL01', 'Lập trình .NET'), ('TL02', 'Cơ sở dữ liệu');

-- 3. Bảng Nhà Xuất Bản
CREATE TABLE NhaXuatBan (
    MaNXB VARCHAR(10) PRIMARY KEY,
    TenNXB VARCHAR(100) NOT NULL,
    DiaChi VARCHAR(200),
    SDT VARCHAR(15)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO NhaXuatBan VALUES ('NXB01', 'NXB Giáo Dục', 'Hà Nội', '0241234567');

-- 4. Bảng Sách (Màn hình 3 - Kho sách)
CREATE TABLE Sach (
    MaSach VARCHAR(10) PRIMARY KEY,
    TenSach VARCHAR(150) NOT NULL,
    MaTheLoai VARCHAR(10),
    MaNXB VARCHAR(10),
    NamXuatBan INT,
    SoLuong INT,
    TacGia VARCHAR(100),
    FOREIGN KEY (MaTheLoai) REFERENCES TheLoai(MaTheLoai),
    FOREIGN KEY (MaNXB) REFERENCES NhaXuatBan(MaNXB)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO Sach VALUES 
('S01', 'Lập trình C# WinForms', 'TL01', 'NXB01', 2024, 15, 'Trần Đình Duy'),
('S02', 'Tối ưu hóa CSDL SQL Server', 'TL02', 'NXB01', 2023, 10, 'Nguyễn Văn A');


-- =========================================================================
-- PHẦN 2: MÀN HÌNH 4, 5, 6
-- =========================================================================

-- 5. Bảng Độc Giả (Màn hình 4 - Quản lý Độc giả & Kiểm tra hạn thẻ)
CREATE TABLE DocGia (
    MaDocGia VARCHAR(10) PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    NgaySinh DATE,
    SDT VARCHAR(15),
    Email VARCHAR(100),
    NgayCapThe DATE NOT NULL,
    NgayHetHan DATE NOT NULL,
    TrangThaiThe VARCHAR(30) DEFAULT 'Hoạt động'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO DocGia VALUES
('DG01', 'Nguyễn Hữu Trường', '2006-06-13', '0988111222', 'truong@epu.edu.vn', '2026-01-01', '2027-01-01', 'Hoạt động'),
('DG02', 'Lê Thị Thu Hà', '2006-09-15', '0912345678', 'ha@epu.edu.vn', '2025-01-01', '2026-01-01', 'Hết hạn');

-- 6. Bảng Phiếu Mượn (Màn hình 5 & 6 - Lập phiếu mượn & Quản lý trả sách)
CREATE TABLE PhieuMuon (
    MaPhieu VARCHAR(10) PRIMARY KEY,
    MaDocGia VARCHAR(10) NOT NULL,
    MaNV VARCHAR(10),
    NgayMuon DATETIME DEFAULT CURRENT_TIMESTAMP,
    HanTra DATETIME NOT NULL,
    NgayTraThucTe DATETIME NULL,
    TrangThai VARCHAR(30) DEFAULT 'Đang mượn',
    FOREIGN KEY (MaDocGia) REFERENCES DocGia(MaDocGia)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO PhieuMuon (MaPhieu, MaDocGia, MaNV, NgayMuon, HanTra, NgayTraThucTe, TrangThai) VALUES
('PM01', 'DG01', 'NV01', '2026-11-20 08:30:00', '2026-12-04 08:30:00', NULL, 'Đang mượn'),
('PM02', 'DG01', 'NV01', '2026-11-01 09:00:00', '2026-11-15 09:00:00', NULL, 'Đang mượn');

-- 7. Bảng Chi Tiết Phiếu Mượn
CREATE TABLE ChiTietPhieuMuon (
    MaPhieu VARCHAR(10) NOT NULL,
    MaSach VARCHAR(10) NOT NULL,
    SoLuongMuon INT NOT NULL DEFAULT 1 CHECK (SoLuongMuon > 0),
    TinhTrangKhiTra VARCHAR(100) NULL,
    PRIMARY KEY (MaPhieu, MaSach),
    FOREIGN KEY (MaPhieu) REFERENCES PhieuMuon(MaPhieu) ON DELETE CASCADE,
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO ChiTietPhieuMuon VALUES
('PM01', 'S01', 2, NULL),
('PM02', 'S02', 1, NULL);


-- =========================================================================
-- PHẦN 3: MÀN HÌNH 7, 8, 9 (NHÂN SỰ, VI PHẠM & BÁO CÁO THỐNG KÊ)
-- =========================================================================

-- 8. Bảng Nhân Viên (Màn hình 7 - Quản lý Nhân viên & Phân quyền)
CREATE TABLE NhanVien (
    MaNV INT AUTO_INCREMENT PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh VARCHAR(10) DEFAULT 'Nam',
    SoDienThoai VARCHAR(15),
    Email VARCHAR(100),
    DiaChi VARCHAR(200),
    TrangThai TINYINT(1) NOT NULL DEFAULT 1,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(100) NOT NULL,
    VaiTro VARCHAR(20) NOT NULL DEFAULT 'ThuThu'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, TrangThai, TenDangNhap, MatKhau, VaiTro) VALUES
('Trần Đình Duy', '2006-05-10', 'Nam', '0901234567', 'duy@epu.edu.vn', 'Hà Nội', 1, 'admin', '123456', 'QuanLy'),
('Nguyễn Văn An', '2006-08-20', 'Nam', '0987654321', 'an@epu.edu.vn', 'Hà Nội', 1, 'thuthu01', '123456', 'ThuThu');

-- Đồng bộ tài khoản thủ thư sang bảng TaiKhoan của Màn hình 1
INSERT IGNORE INTO TaiKhoan (TenDangNhap, MatKhau, Role, MaNV) VALUES
('thuthu01', '123456', 'Thủ thư', 'NV02');

-- Trigger tự động đồng bộ khi Thêm/Sửa/Xóa nhân viên ở Màn 7 sang bảng TaiKhoan của Màn 1
DROP TRIGGER IF EXISTS trg_NhanVien_AfterInsert;
DROP TRIGGER IF EXISTS trg_NhanVien_AfterUpdate;
DROP TRIGGER IF EXISTS trg_NhanVien_AfterDelete;

DELIMITER $$

CREATE TRIGGER trg_NhanVien_AfterInsert
AFTER INSERT ON NhanVien
FOR EACH ROW
BEGIN
    IF NEW.TrangThai = 1 THEN
        INSERT INTO TaiKhoan (TenDangNhap, MatKhau, Role, MaNV)
        VALUES (
            NEW.TenDangNhap,
            NEW.MatKhau,
            IF(NEW.VaiTro = 'QuanLy', 'Quản trị viên', 'Thủ thư'),
            CONCAT('NV', LPAD(NEW.MaNV, 2, '0'))
        )
        ON DUPLICATE KEY UPDATE
            MatKhau = NEW.MatKhau,
            Role = IF(NEW.VaiTro = 'QuanLy', 'Quản trị viên', 'Thủ thư');
    END IF;
END$$

CREATE TRIGGER trg_NhanVien_AfterUpdate
AFTER UPDATE ON NhanVien
FOR EACH ROW
BEGIN
    DELETE FROM TaiKhoan WHERE TenDangNhap = OLD.TenDangNhap;
    IF NEW.TrangThai = 1 THEN
        INSERT INTO TaiKhoan (TenDangNhap, MatKhau, Role, MaNV)
        VALUES (
            NEW.TenDangNhap,
            NEW.MatKhau,
            IF(NEW.VaiTro = 'QuanLy', 'Quản trị viên', 'Thủ thư'),
            CONCAT('NV', LPAD(NEW.MaNV, 2, '0'))
        );
    END IF;
END$$

CREATE TRIGGER trg_NhanVien_AfterDelete
AFTER DELETE ON NhanVien
FOR EACH ROW
BEGIN
    DELETE FROM TaiKhoan WHERE TenDangNhap = OLD.TenDangNhap;
END$$

DELIMITER ;

-- 9. Bảng Vi Phạm (Màn hình 8 - Xử lý Vi phạm & Thu phạt)
CREATE TABLE ViPham (
    MaViPham VARCHAR(10) PRIMARY KEY,
    MaPhieu VARCHAR(10) NOT NULL,
    MaSach VARCHAR(10) NOT NULL,
    MaNV INT NOT NULL,
    LoaiViPham VARCHAR(50) NOT NULL,
    MoTa VARCHAR(255),
    SoNgayQuaHan INT NOT NULL DEFAULT 0,
    TienPhat DECIMAL(12, 2) NOT NULL DEFAULT 0,
    NgayLap DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TrangThaiThanhToan VARCHAR(30) NOT NULL DEFAULT 'Chưa thanh toán',
    NgayThanhToan DATETIME NULL,
    FOREIGN KEY (MaPhieu) REFERENCES PhieuMuon(MaPhieu),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO ViPham (MaViPham, MaPhieu, MaSach, MaNV, LoaiViPham, MoTa, SoNgayQuaHan, TienPhat, NgayLap, TrangThaiThanhToan, NgayThanhToan) VALUES
('VP01', 'PM02', 'S02', 2, 'Quá hạn', 'Trả sách trễ hạn 17 ngày', 17, 85000, '2026-12-02 10:00:00', 'Chưa thanh toán', NULL),
('VP02', 'PM01', 'S01', 1, 'Hư hỏng', 'Quăn mép bìa sách', 0, 20000, '2026-11-25 14:30:00', 'Đã thanh toán', '2026-11-25 14:35:00');