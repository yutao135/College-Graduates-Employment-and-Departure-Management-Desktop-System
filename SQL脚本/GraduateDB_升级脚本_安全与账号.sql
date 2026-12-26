/*
  Existing database upgrade for secure password storage and account deactivation.
  Run once against GraduateManagementDB before launching the updated application.
  Existing 32-character MD5 hashes remain valid and are upgraded after successful login.
*/
IF COL_LENGTH('dbo.Sys_User', 'IsActive') IS NULL
    ALTER TABLE dbo.Sys_User ADD IsActive BIT NOT NULL CONSTRAINT DF_Sys_User_IsActive DEFAULT (1);

IF EXISTS
(
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Sys_User')
      AND name = 'Password'
      AND max_length < 256
)
    ALTER TABLE dbo.Sys_User ALTER COLUMN Password VARCHAR(256) NOT NULL;
GO
