USE QuanLyCLB_DB;
GO

INSERT INTO SuKien (MaSuKien, TenSuKien, MoTa, ThoiGian, DiaDiem, TrangThai) VALUES
('SK01', N'Hội thảo AI 2026', N'Tìm hiểu về tương lai AI', '2026-04-20 08:00', N'Hội trường A', N'Đã diễn ra'),
('SK02', N'Workshop ASP.NET', N'Hướng dẫn MVC core', '2026-04-25 13:30', N'Phòng Lab 1', N'Sắp diễn ra'),
('SK03', N'Code Faster 2026', N'Thi giải thuật nhanh', '2026-05-01 09:00', N'Online', N'Đang mở đăng ký'),
('SK04', N'Hackathon 24h', N'Thi lập trình liên tục', '2026-05-15 08:00', N'Thư viện', N'Đang mở đăng ký'),
('SK05', N'Seminar Cloud', N'Kiến thức AWS/Azure', '2026-06-10 14:00', N'Phòng B201', N'Chưa mở'),
('SK06', N'Họp CLB tháng 4', N'Họp định kỳ BCN', '2026-04-10 18:00', N'VP Câu lạc bộ', N'Đã diễn ra'),
('SK07', N'Teambuilding hè', N'Dã ngoại Vũng Tàu', '2026-07-10 05:00', N'Vũng Tàu', N'Chưa mở'),
('SK08', N'Lớp Java Core', N'Dạy lập trình cơ bản', '2026-04-30 08:00', N'Phòng Lab 2', N'Sắp diễn ra'),
('SK09', N'Chào đón K20', N'Hướng nghiệp tân SV', '2026-08-20 08:00', N'Hội trường B', N'Chưa mở'),
('SK10', N'Giao lưu Thể thao', N'Đá bóng giao hữu', '2026-05-05 16:00', N'Sân bóng trường', N'Sắp diễn ra');

INSERT INTO ThanhVienBanChuNhiem (MaTKBCN, TenThanhVienBCN, QuyenHan, Chucvu, SDT, Email, NgayGiaNhap) VALUES
('ADMIN_01', N'Quản Trị Viên', N'Full Control', N'Admin hệ thống', '0901234567', 'admin@cntt.com', '2026-01-01'),
('BCN_01', N'Nguyễn Văn Trưởng', N'Quản lý', N'Chủ nhiệm', '0901234568', 'truong@cntt.com', '2026-01-05'),
('BCN_02', N'Trần Thị Phó', N'Điều hành', N'Phó chủ nhiệm', '0901234569', 'pho@cntt.com', '2026-01-05'),
('BCN_03', N'Lê Thư Ký', N'Ghi chép', N'Thư ký', '0901234570', 'thuky@cntt.com', '2026-01-10'),
('BCN_04', N'Hoàng Tài Chính', N'Thu chi', N'Trưởng ban tài chính', '0901234571', 'taichinh@cntt.com', '2026-01-15'),
('BCN_05', N'Phạm Sự Kiện', N'Tổ chức', N'Trưởng ban sự kiện', '0901234572', 'sukien@cntt.com', '2026-01-15'),
('BCN_06', N'Đặng Kỹ Thuật', N'Support', N'Trưởng ban kỹ thuật', '0901234573', 'kythuat@cntt.com', '2026-01-20'),
('BCN_07', N'Võ Truyền Thông', N'Marketing', N'Trưởng ban truyền thông', '0901234574', 'media@cntt.com', '2026-01-20'),
('BCN_08', N'Bùi Nhân Sự', N'Tuyển dụng', N'Trưởng ban nhân sự', '0901234575', 'nhansu@cntt.com', '2026-02-01'),
('BCN_09', N'Ngô Đối Ngoại', N'Liên lạc', N'Trưởng ban đối ngoại', '0901234576', 'doingoai@cntt.com', '2026-02-01');

INSERT INTO TaiKhoan (MaTK, TenDangNhap, MatKhau, TrangThai, MaTKBCN, PhanQuyen) VALUES
('TK01', 'admin', '123', N'Hoạt động', 'ADMIN_01', 'Admin'),
('TK02', 'truongclb', '123', N'Hoạt động', 'BCN_01', 'Manager'),
('TK03', 'phoclb', '123', N'Hoạt động', 'BCN_02', 'Manager'),
('TK04', 'thukyclb', '123', N'Hoạt động', 'BCN_03', 'Manager'),
('TK05', 'ketoan', '123', N'Hoạt động', 'BCN_04', 'Manager'),
('TK06', 'event', '123', N'Hoạt động', 'BCN_05', 'Manager'),
('TK07', 'dev', '123', N'Hoạt động', 'BCN_06', 'Manager'),
('TK08', 'media', '123', N'Hoạt động', 'BCN_07', 'Manager'),
('TK09', 'hr', '123', N'Hoạt động', 'BCN_08', 'Manager'),
('TK10', 'ext', '123', N'Hoạt động', 'BCN_09', 'Manager');

INSERT INTO ThanhVien (MaThanhVien, VaiTro, NgayGiaNhap, TrangThai) VALUES
('SV001', N'Thành viên chính thức', '2026-02-10', N'Đang sinh hoạt'),
('SV002', N'Thành viên tập sự', '2026-03-01', N'Đang sinh hoạt'),
('SV003', N'Cộng tác viên', '2026-03-15', N'Đang sinh hoạt'),
('SV004', N'Thành viên chính thức', '2026-02-10', N'Đang sinh hoạt'),
('SV005', N'Thành viên tập sự', '2026-04-01', N'Đang sinh hoạt'),
('SV006', N'Thành viên chính thức', '2026-01-20', N'Đang sinh hoạt'),
('SV007', N'Cộng tác viên', '2026-04-10', N'Đang sinh hoạt'),
('SV008', N'Thành viên chính thức', '2026-02-15', N'Tạm nghỉ'),
('SV009', N'Thành viên tập sự', '2026-03-20', N'Đang sinh hoạt'),
('SV010', N'Cộng tác viên', '2026-04-05', N'Đang sinh hoạt');

INSERT INTO ThamGiaSuKien (MaSuKien, MaThanhVien, NgayToChuc, ChuDe, SoLuong) VALUES
('SK01', 'SV001', '2026-04-20', N'AI in Future', 1),
('SK01', 'SV002', '2026-04-20', N'AI in Future', 1),
('SK02', 'SV001', '2026-04-25', N'C# MVC', 1),
('SK02', 'SV003', '2026-04-25', N'C# MVC', 1),
('SK03', 'SV004', '2026-05-01', N'Coding', 1),
('SK04', 'SV005', '2026-05-15', N'Hackathon', 1),
('SK06', 'SV006', '2026-04-10', N'Họp tháng', 1),
('SK08', 'SV001', '2026-04-30', N'Java', 1),
('SK10', 'SV007', '2026-05-05', N'Sport', 1),
('SK01', 'SV008', '2026-04-20', N'AI in Future', 1);