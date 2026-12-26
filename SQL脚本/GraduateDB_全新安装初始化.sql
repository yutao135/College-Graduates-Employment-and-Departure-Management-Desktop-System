/*
  Graduate Employment Management System - fresh installation script
  For an EMPTY SQL Server instance/database only.
  Creates GraduateManagementDB when it does not exist, then creates the schema and demo data.

  Demo accounts (password for all four accounts: 123456):
    Login name Admin       (UserID ADM_001, administrator)
    Login name 张辅导员     (UserID COU_001, counselor, CS)
    Login name 李辅导员     (UserID COU_002, counselor, JM)
    Login name 王统计       (UserID EMP_001, employment center)

  Passwords are inserted as legacy MD5 so the current application can upgrade them to PBKDF2
  after successful login. Replace the demo credentials after installation.
*/
USE [master];
GO

IF DB_ID(N'GraduateManagementDB') IS NULL
    EXEC(N'CREATE DATABASE [GraduateManagementDB]');
GO

USE [GraduateManagementDB];
GO

IF EXISTS
(
    SELECT 1
    FROM sys.tables
    WHERE name IN
    (
        N'Sys_User', N'Sys_College', N'Sys_Major', N'Sys_Graduate',
        N'Sys_Employment', N'Sys_LeaveProcedure', N'Sys_OperationLog'
    )
)
BEGIN
    ;THROW 51000, N'目标数据库中已存在系统业务表。为避免覆盖数据，初始化已停止。请使用空数据库。', 1;
END;
GO

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    CREATE TABLE dbo.Sys_College
    (
        CollegeID VARCHAR(10) NOT NULL CONSTRAINT PK_Sys_College PRIMARY KEY,
        CollegeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Sys_College_CollegeName UNIQUE,
        CollegeCode VARCHAR(20) NOT NULL CONSTRAINT UQ_Sys_College_CollegeCode UNIQUE,
        ContactPhone VARCHAR(20) NULL
    );

    CREATE TABLE dbo.Sys_User
    (
        UserID VARCHAR(20) NOT NULL CONSTRAINT PK_Sys_User PRIMARY KEY,
        UserName NVARCHAR(50) NOT NULL CONSTRAINT UQ_Sys_User_UserName UNIQUE,
        Password VARCHAR(256) NOT NULL,
        Role NVARCHAR(20) NOT NULL,
        CollegeID VARCHAR(10) NULL,
        CreateTime DATETIME NOT NULL CONSTRAINT DF_Sys_User_CreateTime DEFAULT GETDATE(),
        LastLoginTime DATETIME NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Sys_User_IsActive DEFAULT 1,
        CONSTRAINT FK_Sys_User_College FOREIGN KEY (CollegeID) REFERENCES dbo.Sys_College(CollegeID),
        CONSTRAINT CK_Sys_User_Role CHECK (Role IN (N'Admin', N'辅导员', N'就业中心')),
        CONSTRAINT CK_Sys_User_CollegeRole CHECK
        (
            (Role = N'辅导员' AND CollegeID IS NOT NULL) OR
            (Role <> N'辅导员' AND CollegeID IS NULL)
        )
    );

    CREATE TABLE dbo.Sys_Major
    (
        MajorID VARCHAR(10) NOT NULL CONSTRAINT PK_Sys_Major PRIMARY KEY,
        MajorName NVARCHAR(100) NOT NULL,
        MajorCode VARCHAR(20) NOT NULL CONSTRAINT UQ_Sys_Major_MajorCode UNIQUE,
        CollegeID VARCHAR(10) NOT NULL,
        CONSTRAINT FK_Sys_Major_College FOREIGN KEY (CollegeID) REFERENCES dbo.Sys_College(CollegeID),
        CONSTRAINT UQ_Sys_Major_College_MajorName UNIQUE (CollegeID, MajorName)
    );

    CREATE TABLE dbo.Sys_Graduate
    (
        GraduateID VARCHAR(20) NOT NULL CONSTRAINT PK_Sys_Graduate PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL,
        Gender NVARCHAR(2) NOT NULL,
        Nation NVARCHAR(20) NULL,
        NativePlace NVARCHAR(100) NULL,
        IDCard VARCHAR(18) NOT NULL CONSTRAINT UQ_Sys_Graduate_IDCard UNIQUE,
        Phone VARCHAR(11) NOT NULL CONSTRAINT UQ_Sys_Graduate_Phone UNIQUE,
        MajorID VARCHAR(10) NOT NULL,
        GradYear INT NOT NULL,
        GradTime DATE NOT NULL,
        PoliticalStatus NVARCHAR(20) NULL,
        CONSTRAINT FK_Sys_Graduate_Major FOREIGN KEY (MajorID) REFERENCES dbo.Sys_Major(MajorID),
        CONSTRAINT CK_Sys_Graduate_Gender CHECK (Gender IN (N'男', N'女')),
        CONSTRAINT CK_Sys_Graduate_GradYear CHECK (GradYear > 0)
    );

    CREATE TABLE dbo.Sys_Employment
    (
        EmploymentID VARCHAR(20) NOT NULL CONSTRAINT PK_Sys_Employment PRIMARY KEY,
        GraduateID VARCHAR(20) NOT NULL CONSTRAINT UQ_Sys_Employment_GraduateID UNIQUE,
        EmpTime DATE NOT NULL,
        EmpCompany NVARCHAR(200) NOT NULL,
        WorkType NVARCHAR(20) NULL,
        Position NVARCHAR(100) NULL,
        Address NVARCHAR(200) NULL,
        EmpType NVARCHAR(20) NOT NULL,
        SalaryRange NVARCHAR(50) NULL,
        CONSTRAINT FK_Sys_Employment_Graduate FOREIGN KEY (GraduateID) REFERENCES dbo.Sys_Graduate(GraduateID),
        CONSTRAINT CK_Sys_Employment_EmpType CHECK (EmpType IN (N'全职就业', N'考研', N'考公', N'创业', N'待业', N'灵活就业'))
    );

    CREATE TABLE dbo.Sys_LeaveProcedure
    (
        ProcedureID VARCHAR(20) NOT NULL CONSTRAINT PK_Sys_LeaveProcedure PRIMARY KEY,
        GraduateID VARCHAR(20) NOT NULL CONSTRAINT UQ_Sys_LeaveProcedure_GraduateID UNIQUE,
        ApplyTime DATETIME NOT NULL CONSTRAINT DF_Sys_LeaveProcedure_ApplyTime DEFAULT GETDATE(),
        AuditStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Sys_LeaveProcedure_AuditStatus DEFAULT N'未提交',
        AuditorID VARCHAR(20) NULL,
        AuditTime DATETIME NULL,
        Remark NVARCHAR(500) NULL,
        CONSTRAINT FK_Sys_LeaveProcedure_Graduate FOREIGN KEY (GraduateID) REFERENCES dbo.Sys_Graduate(GraduateID),
        CONSTRAINT FK_Sys_LeaveProcedure_Auditor FOREIGN KEY (AuditorID) REFERENCES dbo.Sys_User(UserID),
        CONSTRAINT CK_Sys_LeaveProcedure_AuditStatus CHECK (AuditStatus IN (N'未提交', N'待审核', N'已通过', N'已拒绝'))
    );

    CREATE TABLE dbo.Sys_OperationLog
    (
        LogID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Sys_OperationLog PRIMARY KEY,
        UserID VARCHAR(20) NOT NULL,
        OperateTime DATETIME NOT NULL CONSTRAINT DF_Sys_OperationLog_OperateTime DEFAULT GETDATE(),
        OperateType NVARCHAR(20) NOT NULL,
        OperateContent NVARCHAR(500) NOT NULL,
        IPAddress VARCHAR(50) NULL,
        CONSTRAINT FK_Sys_OperationLog_User FOREIGN KEY (UserID) REFERENCES dbo.Sys_User(UserID)
    );

    INSERT dbo.Sys_College (CollegeID, CollegeName, CollegeCode, ContactPhone)
    VALUES ('CS', N'计算机科学与技术学院', 'CSXY', '13800138000'),
           ('JM', N'经济管理学院', 'JMXY', '13900139000');

    INSERT dbo.Sys_User (UserID, UserName, Password, Role, CollegeID, CreateTime)
    VALUES ('ADM_001', N'Admin', 'E10ADC3949BA59ABBE56E057F20F883E', N'Admin', NULL, GETDATE()),
           ('COU_001', N'张辅导员', 'E10ADC3949BA59ABBE56E057F20F883E', N'辅导员', 'CS', GETDATE()),
           ('COU_002', N'李辅导员', 'E10ADC3949BA59ABBE56E057F20F883E', N'辅导员', 'JM', GETDATE()),
           ('EMP_001', N'王统计', 'E10ADC3949BA59ABBE56E057F20F883E', N'就业中心', NULL, GETDATE());

    INSERT dbo.Sys_Major (MajorID, MajorName, MajorCode, CollegeID)
    VALUES ('CS-01', N'计算机科学与技术', '080901', 'CS'),
           ('CS-02', N'软件工程', '080902', 'CS'),
           ('JM-01', N'市场营销', '120202', 'JM'),
           ('JM-02', N'会计学', '120203', 'JM');

    INSERT dbo.Sys_Graduate
        (GraduateID, Name, Gender, Nation, NativePlace, IDCard, Phone, MajorID, GradYear, GradTime, PoliticalStatus)
    VALUES ('2024CS001', N'张三', N'男', N'汉族', N'广东深圳', '440301199901011234', '13500135001', 'CS-01', 2024, '2024-06-30', N'共青团员'),
           ('2024CS002', N'李四', N'女', N'汉族', N'广东广州', '440101199902021234', '13500135002', 'CS-01', 2024, '2024-06-30', N'群众'),
           ('2024CS003', N'王五', N'男', N'壮族', N'广西南宁', '450101199903031234', '13500135003', 'CS-02', 2024, '2024-06-30', N'中共党员'),
           ('2025JM001', N'赵六', N'女', N'汉族', N'湖南长沙', '430101200001011234', '13600136001', 'JM-01', 2025, '2025-06-30', N'共青团员'),
           ('2025JM002', N'孙七', N'男', N'回族', N'宁夏银川', '640101200002021234', '13600136002', 'JM-01', 2025, '2025-06-30', N'群众'),
           ('2025JM003', N'周八', N'女', N'汉族', N'湖北武汉', '420101200003031234', '13600136003', 'JM-02', 2025, '2025-06-30', N'中共党员');

    INSERT dbo.Sys_Employment
        (EmploymentID, GraduateID, EmpTime, EmpCompany, WorkType, Position, Address, EmpType, SalaryRange)
    VALUES ('EMP_2024CS001', '2024CS001', '2024-07-15', N'腾讯科技（深圳）有限公司', N'全职', N'后端开发工程师', N'广东省深圳市南山区', N'全职就业', N'15k-20k'),
           ('EMP_2024CS003', '2024CS003', '2024-09-01', N'华南理工大学', NULL, N'研究生', N'广东省广州市天河区', N'考研', NULL),
           ('EMP_2025JM001', '2025JM001', '2025-07-20', N'阿里巴巴（杭州）有限公司', N'全职', N'市场运营', N'浙江省杭州市余杭区', N'全职就业', N'10k-15k'),
           ('EMP_2025JM003', '2025JM003', '2025-08-01', N'广州市天河区税务局', N'全职', N'税务专员', N'广东省广州市天河区', N'考公', N'8k-12k');

    INSERT dbo.Sys_LeaveProcedure (ProcedureID, GraduateID, ApplyTime, AuditStatus, AuditorID, AuditTime, Remark)
    VALUES ('PROC_2024CS001', '2024CS001', '2024-06-10', N'已通过', 'COU_001', '2024-06-12', N'手续齐全，审核通过'),
           ('PROC_2024CS002', '2024CS002', '2024-06-11', N'待审核', NULL, NULL, N'申请离校手续'),
           ('PROC_2025JM001', '2025JM001', '2025-06-15', N'已拒绝', 'COU_002', '2025-06-16', N'材料待补充，拒绝离校'),
           ('PROC_2025JM002', '2025JM002', '2025-06-18', N'未提交', NULL, NULL, N'未完成申请材料');

    INSERT dbo.Sys_OperationLog (UserID, OperateTime, OperateType, OperateContent, IPAddress)
    VALUES ('ADM_001', '2025-11-14T09:10:00', N'新增', N'创建经济管理学院（JM）', '192.168.1.100'),
           ('COU_001', '2025-11-14T09:40:00', N'审核', N'通过毕业生张三（2024CS001）的离校申请', '192.168.1.101'),
           ('EMP_001', '2025-11-14T10:40:00', N'统计', N'统计2024届就业率', '192.168.1.102'),
           ('COU_002', '2025-11-14T11:00:00', N'录入', N'为毕业生赵六（2025JM001）录入就业信息', '192.168.1.103'),
           ('ADM_001', '2025-11-14T11:30:00', N'修改', N'更新软件工程专业（CS-02）的专业代码', '192.168.1.100');

    CREATE ROLE GraduateAppRole;
    GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO GraduateAppRole;
    ALTER ROLE db_backupoperator ADD MEMBER GraduateAppRole;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
