CREATE DATABASE QLNV_SINGLETON;
GO 

USE QLNV_SINGLETON;
GO 

CREATE TABLE NhanVien (
	Hoten NVARCHAR(30) NOT NULL,
	Maso NVARCHAR(10) NOT NULL PRIMARY KEY,
	Ngaysinh DATE NOT NULL,
	Gioitinh NVARCHAR(10) NOT NULL,
	Loai NVARCHAR(20) NOT NULL,
	Diachi NVARCHAR(50) NOT NULL,
	Luong FLOAT NOT NULL,
	Bixoa BIT NOT NULL DEFAULT 0 
);
GO

INSERT INTO NhanVien (Hoten, Maso, Ngaysinh, Gioitinh, Loai, Diachi, Luong, Bixoa)
VALUES
(N'Nguyễn Văn An', 'NV001', '1995-03-12', N'Nam', N'Nhân viên', N'TP. Hồ Chí Minh', 12000000, 0),
(N'Trần Thị Bình', 'NV002', '1998-07-21', N'Nữ', N'Kế toán', N'Bình Dương', 11000000, 0),
(N'Lê Hoàng Nam', 'NV003', '1993-11-05', N'Nam', N'Quản lý', N'Đồng Nai', 18000000, 0),
(N'Phạm Thị Lan', 'NV004', '1997-02-18', N'Nữ', N'Nhân viên', N'TP. Hồ Chí Minh', 10000000, 0),
(N'Hoàng Minh Tuấn', 'NV005', '1994-09-30', N'Nam', N'Kỹ thuật', N'Long An', 15000000, 0),
(N'Võ Thị Ngọc', 'NV006', '2000-04-15', N'Nữ', N'Nhân viên', N'Tiền Giang', 9500000, 0),
(N'Đặng Quốc Huy', 'NV007', '1996-12-08', N'Nam', N'Kỹ thuật', N'TP. Hồ Chí Minh', 14000000, 0),
(N'Bùi Thị Mai', 'NV008', '1999-06-25', N'Nữ', N'Kế toán', N'Tây Ninh', 10500000, 0),
(N'Đỗ Văn Thành', 'NV009', '1992-01-17', N'Nam', N'Quản lý', N'Bình Dương', 20000000, 0),
(N'Ngô Thị Hương', 'NV010', '1998-10-11', N'Nữ', N'Nhân viên', N'Đồng Nai', 10000000, 0),
(N'Phan Minh Đức', 'NV011', '1995-05-09', N'Nam', N'Kỹ thuật', N'TP. Hồ Chí Minh', 13500000, 0),
(N'Vũ Thị Thảo', 'NV012', '2001-08-19', N'Nữ', N'Nhân viên', N'Long An', 9000000, 0),
(N'Đinh Quốc Bảo', 'NV013', '1994-04-22', N'Nam', N'Kế toán', N'Bình Dương', 11500000, 0),
(N'Nguyễn Thị Ánh', 'NV014', '1997-12-14', N'Nữ', N'Nhân viên', N'TP. Hồ Chí Minh', 9800000, 0),
(N'Trương Văn Khang', 'NV015', '1991-07-03', N'Nam', N'Quản lý', N'Tiền Giang', 22000000, 0),
(N'Lý Minh Quân', 'NV016', '1996-02-27', N'Nam', N'Kỹ thuật', N'Đồng Nai', 14500000, 0),
(N'Phạm Ngọc Trâm', 'NV017', '2000-11-16', N'Nữ', N'Nhân viên', N'Tây Ninh', 9200000, 0),
(N'Đặng Thị Kim', 'NV018', '1999-03-08', N'Nữ', N'Kế toán', N'TP. Hồ Chí Minh', 10800000, 0),
(N'Bùi Quốc Thịnh', 'NV019', '1993-06-20', N'Nam', N'Kỹ thuật', N'Long An', 15500000, 0),
(N'Võ Minh Hoàng', 'NV020', '1995-09-13', N'Nam', N'Nhân viên', N'Bình Dương', 10500000, 0),
(N'Lâm Văn Hậu', 'NV021', '1994-01-10', N'Nam', N'Nhân viên', N'TP. Hồ Chí Minh', 9700000, 1),
(N'Mai Thị Hạnh', 'NV022', '1996-05-23', N'Nữ', N'Kế toán', N'Đồng Nai', 10200000, 1),
(N'Châu Minh Khôi', 'NV023', '1992-08-30', N'Nam', N'Kỹ thuật', N'Bình Dương', 14800000, 1);
GO
