-- Tạo cơ sở dữ liệu
CREATE DATABASE QLNHANVIEN;
GO
USE QLNHANVIEN;
GO

-- Bảng Phòng ban
CREATE TABLE tbl_Department (
    DepID INT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
)
-- Bảng Nhân viên
CREATE TABLE tbl_Employee (
    Id INT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Gender NVARCHAR(10),
    City NVARCHAR(50),
    Image NVARCHAR(255),
    DepID INT,
    FOREIGN KEY (DepID) REFERENCES tbl_Department(DepID)
)

-- Nhập dữ liệu mẫu cho tbl_Department
INSERT INTO tbl_Department VALUES
(1,N'Kế toán'),
(2,N'Nhân sự'),
(3,N'Kỹ thuật'),
(4,N'Kinh doanh'),
(5,N'Marketing')

-- Nhập dữ liệu mẫu cho tbl_Employee
INSERT INTO tbl_Employee VALUES
(1,N'Nguyễn Văn An', N'Nam', N'Hà Nội', N'an.jpg', 1),
(2,N'Trần Thị Bình', N'Nữ', N'Đà Nẵng', N'binh.png', 2),
(3,N'Lê Văn Cường', N'Nam', N'Hải Phòng', N'cuong.jpg', 3),
(7,N'Phạm Thị Dung', N'Nữ', N'Hồ Chí Minh', N'dung.jpg', 4),
(8,N'Hoàng Minh Đức', N'Nam', N'Cần Thơ', N'duc.png', 5);

SELECT * FROM tbl_Employee