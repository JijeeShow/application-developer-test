
IF DB_ID('TestThaiBev') IS NULL
  CREATE DATABASE TestThaiBev;
GO

USE TestThaiBev;
GO

IF OBJECT_ID('dbo.Master_Occupation') IS NULL
CREATE TABLE dbo.Master_Occupation (
  Id        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
  Name_Th   NVARCHAR(200)     NOT NULL CONSTRAINT UQ_Master_Occupation_Name_Th UNIQUE,
  Name_En   VARCHAR(200)      NOT NULL CONSTRAINT UQ_Master_Occupation_Name_En UNIQUE,
  IsActive  BIT               NOT NULL DEFAULT 1,
  CreatedAt DATETIME2         NOT NULL DEFAULT SYSDATETIME(),
  UpdatedAt DATETIME2         NULL
);
GO

IF OBJECT_ID('dbo.Users') IS NULL
CREATE TABLE dbo.Users (
  Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
  FirstName    NVARCHAR(100)     NOT NULL,
  LastName     NVARCHAR(100)     NOT NULL,
  Email        VARCHAR(255)      NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
  Phone        VARCHAR(10)       NOT NULL,
  Profile      NVARCHAR(MAX)     NULL,
  Birthday     DATE              NOT NULL,
  OccupationId INT               NOT NULL
    CONSTRAINT FK_Users_Master_Occupation REFERENCES dbo.Master_Occupation(Id),
  CreatedAt    DATETIME2         NOT NULL DEFAULT SYSDATETIME(),
  UpdatedAt    DATETIME2         NULL
);
GO

-- occupation list (same ids as the original database)
IF NOT EXISTS (SELECT 1 FROM dbo.Master_Occupation)
BEGIN
  SET IDENTITY_INSERT dbo.Master_Occupation ON;
  INSERT INTO dbo.Master_Occupation (Id, Name_Th, Name_En) VALUES
  (1, N'นักเรียน/นักศึกษา', 'Student'),
  (2, N'พนักงานบริษัทเอกชน', 'Private Company Employee'),
  (3, N'ข้าราชการ', 'Government Officer'),
  (4, N'พนักงานรัฐวิสาหกิจ', 'State Enterprise Employee'),
  (5, N'ธุรกิจส่วนตัว', 'Business Owner'),
  (6, N'ค้าขาย', 'Merchant'),
  (7, N'เกษตรกร', 'Farmer'),
  (8, N'รับจ้างทั่วไป', 'General Laborer'),
  (9, N'ฟรีแลนซ์', 'Freelancer'),
  (10, N'แพทย์', 'Doctor'),
  (11, N'พยาบาล', 'Nurse'),
  (12, N'ครู/อาจารย์', 'Teacher'),
  (13, N'วิศวกร', 'Engineer'),
  (14, N'โปรแกรมเมอร์', 'Programmer'),
  (15, N'นักบัญชี', 'Accountant'),
  (16, N'ทนายความ', 'Lawyer'),
  (17, N'ทหาร/ตำรวจ', 'Military/Police'),
  (18, N'แม่บ้าน/พ่อบ้าน', 'Homemaker'),
  (19, N'เกษียณอายุ', 'Retired'),
  (20, N'ว่างงาน', 'Unemployed'),
  (21, N'อื่นๆ', 'Other');
  SET IDENTITY_INSERT dbo.Master_Occupation OFF;
END
GO
