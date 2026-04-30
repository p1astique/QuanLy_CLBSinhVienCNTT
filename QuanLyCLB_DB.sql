CREATE DATABASE QuanLyCLB_DB;
GO

USE QuanLyCLB_DB;
GO

-- 1. Bảng Thành Viên (Thường)
CREATE TABLE ThanhVien (
    MaThanhVien NVARCHAR(50) PRIMARY KEY,
    VaiTro NVARCHAR(100),
    NgayGiaNhap DATETIME,
    TrangThai NVARCHAR(50)
);

-- 2. Bảng Sự Kiện (Đã có sẵn cột TrangThai như hình mới nhất)
CREATE TABLE SuKien (
    MaSuKien NVARCHAR(50) PRIMARY KEY,
    TenSuKien NVARCHAR(255),
    MoTa NVARCHAR(MAX),
    ThoiGian DATETIME,
    DiaDiem NVARCHAR(255),
    TrangThai NVARCHAR(50) 
);

-- 3. Bảng Ban Chủ Nhiệm (Nhân sự cấp cao)
CREATE TABLE ThanhVienBanChuNhiem (
    MaTKBCN NVARCHAR(50) PRIMARY KEY,
    TenThanhVienBCN NVARCHAR(255),
    QuyenHan NVARCHAR(100),
    Chucvu NVARCHAR(100),
    SDT NVARCHAR(20),
    Email NVARCHAR(100),
    NgayGiaNhap DATETIME
);

-- 4. Bảng Nhật Ký Hệ Thống (Đứng độc lập)
CREATE TABLE NhatKyHeThong (
    MaNK NVARCHAR(50) PRIMARY KEY,
    HoatDong NVARCHAR(MAX),
    Thoigiang DATETIME -- (Viết theo đúng chính tả trong hình của ông)
);

-- 5. Bảng Tài Khoản (Quan hệ 1-1 với ThanhVienBanChuNhiem)
CREATE TABLE TaiKhoan (
    MaTK NVARCHAR(50) PRIMARY KEY,
    TenDangNhap NVARCHAR(100),
    MatKhau NVARCHAR(255),
    TrangThai NVARCHAR(50),
    MaTKBCN NVARCHAR(50),
    FOREIGN KEY (MaTKBCN) REFERENCES ThanhVienBanChuNhiem(MaTKBCN),
    PhanQuyen NVARCHAR(50) DEFAULT 'Student'
);

-- 6. Bảng Văn Bản Giao Tiếp (Do BCN lập - Quan hệ 1-N)
CREATE TABLE VanBanGiaoTiep (
    MaVanBan NVARCHAR(50) PRIMARY KEY,
    LoaiVanBan NVARCHAR(100),
    NoiDung NVARCHAR(MAX),
    NguoiNhan NVARCHAR(100),
    NgayGui DATETIME,
    MaTKBCN NVARCHAR(50), -- Người lập văn bản
    FOREIGN KEY (MaTKBCN) REFERENCES ThanhVienBanChuNhiem(MaTKBCN),
    TrangThai NVARCHAR(50) DEFAULT N'Chờ duyệt',
    PhanHoiKhoa NVARCHAR(MAX)
);

-- 7. Bảng Phiếu Thu Chi (Do BCN lập - Quan hệ 1-N)
CREATE TABLE PhieuThuChi (
    MaPhieu NVARCHAR(50) PRIMARY KEY,
    LoaiPhieu NVARCHAR(50),
    SoTien FLOAT,
    LyDo NVARCHAR(MAX),
    NgayTao DATETIME,
    MaTKBCN NVARCHAR(50), -- Người lập phiếu
    FOREIGN KEY (MaTKBCN) REFERENCES ThanhVienBanChuNhiem(MaTKBCN)
);

-- =========================================================================
-- PHẦN 4: TẠO CÁC BẢNG TRUNG GIAN (QUAN HỆ NHIỀU - NHIỀU)
-- =========================================================================

-- 8. Bảng Tham Gia Sự Kiện (Nối giữa ThanhVien và SuKien)
CREATE TABLE ThamGiaSuKien (
    MaSuKien NVARCHAR(50),
    MaThanhVien NVARCHAR(50),
    NgayToChuc DATETIME,
    ChuDe NVARCHAR(255),
    SoLuong INT,
    PRIMARY KEY (MaSuKien, MaThanhVien), -- Khóa chính kép
    FOREIGN KEY (MaSuKien) REFERENCES SuKien(MaSuKien),
    FOREIGN KEY (MaThanhVien) REFERENCES ThanhVien(MaThanhVien)
);

-- 9. Bảng Thành Viên Phụ Trách (Nối giữa ThanhVienBanChuNhiem và SuKien)
CREATE TABLE ThanhVienPhuTrach (
    MaTKBCN NVARCHAR(50),
    MaSuKien NVARCHAR(50),
    NgayThamGia DATETIME,
    Chucvu NVARCHAR(100),
    Vaitro NVARCHAR(100),
    PRIMARY KEY (MaTKBCN, MaSuKien), -- Khóa chính kép
    FOREIGN KEY (MaTKBCN) REFERENCES ThanhVienBanChuNhiem(MaTKBCN),
    FOREIGN KEY (MaSuKien) REFERENCES SuKien(MaSuKien)
);
GO

--10. Bảng đăng ký tham gia CLB
CREATE TABLE ThamGiaCLB (
    MaDon NVARCHAR(50) PRIMARY KEY, -- Mã đơn tự sinh
    MSSV NVARCHAR(50),
    HoTen NVARCHAR(255),
    Email NVARCHAR(255),
    SDT NVARCHAR(20),
    LyDo NVARCHAR(MAX),
    NgayGui DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(50) DEFAULT N'Chờ duyệt'
);

