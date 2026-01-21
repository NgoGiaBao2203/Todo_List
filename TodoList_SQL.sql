CREATE DATABASE TodoListDB;
GO
USE TodoListDB;
GO

-----------------------------------
-- 1. USER
-----------------------------------
CREATE TABLE dbo.[USER] (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(50) NOT NULL,
    [Password] NVARCHAR(50) NOT NULL,
    [Role] INT NOT NULL DEFAULT(2),
    [Name] NVARCHAR(100)
);
GO

-----------------------------------
-- 2. CATEGORY
-----------------------------------
CREATE TABLE dbo.CATEGORY (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    UserID INT NOT NULL
);
GO

-----------------------------------
-- 3. TASK
-----------------------------------
CREATE TABLE dbo.TASK (
    TaskID INT IDENTITY(1,1) PRIMARY KEY,
    TaskName NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(MAX),
    [Status] NVARCHAR(30) DEFAULT N'Chờ xử lý',
    Deadline DATETIME,
    CreatedAt DATETIME DEFAULT(GETDATE()),
    CategoryID INT NOT NULL,
    UserID INT NOT NULL
);
GO

------------------------------------------------
-- FOREIGN KEY + CASCADE CHUẨN
------------------------------------------------

-- CATEGORY phụ thuộc USER
ALTER TABLE CATEGORY 
ADD CONSTRAINT FK_Category_User
FOREIGN KEY (UserID) REFERENCES dbo.[USER](UserID)
ON DELETE CASCADE;
GO

-- TASK phụ thuộc CATEGORY (CASCADE)
ALTER TABLE TASK
ADD CONSTRAINT FK_Task_Category
FOREIGN KEY (CategoryID) REFERENCES dbo.CATEGORY(CategoryID)
ON DELETE CASCADE;
GO

-- TASK phụ thuộc USER (KHÔNG CASCADE để tránh lỗi multiple path(nhiều đường dẫn chồng chéo))
ALTER TABLE TASK
ADD CONSTRAINT FK_Task_User
FOREIGN KEY (UserID) REFERENCES dbo.[USER](UserID)
ON DELETE NO ACTION;
GO


------------------------------------------------
-- RESET DATA (NẾU CHẠY LẠI)
------------------------------------------------
DELETE FROM TASK;
DELETE FROM CATEGORY;
DELETE FROM [USER];

DBCC CHECKIDENT ('TASK', RESEED, 0);
DBCC CHECKIDENT ('CATEGORY', RESEED, 0);
DBCC CHECKIDENT ('[USER]', RESEED, 0);
GO


------------------------------------------------
-- INSERT SAMPLE DATA
------------------------------------------------
INSERT INTO dbo.[USER] (Email, [Password], [Role], [Name])
VALUES  
(N'admin@gmail.com', N'123', 1, N'Admin'),     -- ID 1
(N'gb@gmail.com', N'123', 2, N'gb'), -- ID 2
(N'mt@gmail.com', N'123', 2, N'mt');     -- ID 3
GO

INSERT INTO dbo.CATEGORY (CategoryName, UserID)
VALUES  
(N'Quản lý hệ thống', 1),
(N'Học tập', 1),
(N'Chụp ảnh', 1),
(N'Việc nhà', 2),
(N'Học nhóm', 2);
GO

INSERT INTO dbo.TASK (TaskName, [Description], [Status], Deadline, CategoryID, UserID)
VALUES
(N'Ôn thi C#', N'Nội dung trang 15', N'Chờ xử lý', '2025-12-25', 2, 1),
(N'Dọn phòng', N'Quét nhà', N'Chờ xử lý', '2025-12-19', 4, 2);
GO
//--------------//
