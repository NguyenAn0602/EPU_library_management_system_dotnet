CREATE DATABASE IF NOT EXISTS QuanLyThuVien CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE QuanLyThuVien;

-- Xóa bảng cũ nếu đã tồn tại (theo đúng thứ tự khóa ngoại)
DROP TABLE IF EXISTS Sach;
DROP TABLE IF EXISTS TheLoai;
DROP TABLE IF EXISTS NhaXuatBan;
DROP TABLE IF EXISTS TaiKhoan;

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

ALTER USER 'root'@'localhost' IDENTIFIED BY '12345';
FLUSH PRIVILEGES;
