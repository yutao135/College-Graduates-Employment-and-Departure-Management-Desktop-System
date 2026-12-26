# 高校毕业生就业与离校管理系统

一个使用 C# WinForms 开发的高校毕业生信息、就业和离校手续管理桌面应用，面向管理员、辅导员和就业中心人员。界面使用 SunnyUI，业务按 UI、BLL、DAL 分层，数据存储在 SQL Server。

> 本项目用于毕业设计学习与演示。初始化脚本包含演示账号和样例学生数据；请勿将其直接用于生产环境。

## 功能概览

| 角色 | 主要功能 |
| --- | --- |
| 管理员 | 用户账号管理、学院和专业维护、数据库备份、操作日志查看 |
| 辅导员 | 毕业生录入、Excel 批量导入、毕业生查询、就业信息录入与更新、离校手续审核 |
| 就业中心 | 按毕业年度统计就业率、就业分布分析、可视化报表、毕业生和就业数据导出 |

系统还提供登录、按角色显示菜单、首页概览和操作日志记录。Excel 导出使用 NPOI；数据库访问通过 ADO.NET 完成。

## 技术与项目结构

- Visual Studio 2022、C#、Windows Forms、.NET Framework 4.7.2
- SQL Server、ADO.NET、`System.Data.SqlClient`
- SunnyUI 界面控件、NPOI Excel 导出
- 密码登录兼容旧 MD5 哈希；首次成功登录后升级为带随机盐的 PBKDF2 哈希

```text
GraduateEmploymentManagementSystem.sln  Visual Studio 解决方案
UI/                                     登录、主界面和业务窗体
BLL/                                    业务逻辑与角色校验
DAL/                                    SQL Server 数据访问
Model/                                  实体与统计数据模型
Common/                                 密码、主题、IP 等公共功能
Libs/SunnyUI/                           项目引用的 SunnyUI 程序集
SQL脚本/                                全新安装和现有数据库升级脚本
```

## 环境准备

1. Windows 电脑安装 Visual Studio 2022，并在 Visual Studio Installer 中安装 **.NET 桌面开发**工作负载和 **.NET Framework 4.7.2 targeting pack**。
2. 安装并启动 SQL Server（本地实例或可访问的远程实例），同时安装 SQL Server Management Studio（SSMS）以执行数据库脚本。
3. 克隆或下载本仓库，在 Visual Studio 中打开 `GraduateEmploymentManagementSystem.sln`。通过 NuGet 还原 `packages.config` 中的依赖项；SunnyUI 程序集已随项目放在 `Libs/SunnyUI/`。

## 初始化数据库

### 全新安装

1. 在 SSMS 连接到目标 SQL Server 实例。执行初始化脚本的账号需要有创建数据库、表和数据库角色的权限。
2. 打开并执行 [`SQL脚本/GraduateDB_全新安装初始化.sql`](SQL脚本/GraduateDB_全新安装初始化.sql)。脚本会创建 `GraduateManagementDB`、业务表、约束和演示数据。它只适用于**没有本系统业务表的空数据库**；如果检测到相关表已存在，脚本会停止以保护现有数据。
3. 让应用使用的 SQL Server 登录名映射到数据库用户，并加入脚本创建的 `GraduateAppRole`。例如，使用 Windows 身份验证时，在 SSMS 中以有权限的管理员账号执行以下脚本，并将占位符替换成运行程序的 Windows 登录名（格式通常为 `电脑名\Windows用户名` 或 `域名\用户名`）：

   ```sql
   USE [master];
   GO
   -- 如果此 Windows 登录已存在于 SQL Server，可跳过 CREATE LOGIN。
   CREATE LOGIN [电脑名\Windows用户名] FROM WINDOWS;
   GO

   USE [GraduateManagementDB];
   GO
   CREATE USER [电脑名\Windows用户名] FOR LOGIN [电脑名\Windows用户名];
   ALTER ROLE [GraduateAppRole] ADD MEMBER [电脑名\Windows用户名];
   GO
   ```

   `GraduateAppRole` 具有应用所需的 `dbo` 架构数据增删改查权限和数据库备份角色权限。SQL Server 登录名和数据库用户是两层映射；仅创建数据库本身并不会自动授予桌面程序访问权限。

### 演示账号

初始化脚本创建以下账号，**所有账号的初始密码均为 `123456`**：

| 登录名 | 角色 |
| --- | --- |
| `Admin` | 管理员 |
| `张辅导员` | 辅导员（计算机科学与技术学院） |
| `李辅导员` | 辅导员（经济管理学院） |
| `王统计` | 就业中心 |

首次成功登录后，旧 MD5 密码会自动转换为 PBKDF2 哈希。演示账号是公开的初始化数据，请在演示环境中及时修改密码，并避免使用真实个人信息填充公开仓库。

### 已有数据库升级

如果数据库已经有本系统表，**不要运行全新安装脚本**。按需执行 [`SQL脚本/GraduateDB_升级脚本_安全与账号.sql`](SQL脚本/GraduateDB_升级脚本_安全与账号.sql)，它会为旧版用户表补充 `IsActive` 字段，并将 `Password` 列扩展到支持新哈希的长度；脚本不会重建数据库或添加演示数据。建议执行前先备份数据库。

## 配置数据库连接

连接字符串位于项目根目录的 `App.config`，名称必须保持为 `GraduateManagementDb`。默认配置使用 Windows 身份验证连接本机默认实例：

```xml
<add name="GraduateManagementDb"
     connectionString="Data Source=.;Initial Catalog=GraduateManagementDB;Integrated Security=True;"
     providerName="System.Data.SqlClient" />
```

按实际环境修改 `Data Source`，例如：

- 本机默认实例：`.` 或 `localhost`
- 本机 Express 命名实例：`Data Source=.\SQLEXPRESS`
- 远程实例：`服务器名\实例名`，或使用服务器地址及端口

`Initial Catalog` 应与数据库名一致。Windows 身份验证使用**启动程序的 Windows 账号**访问数据库，该账号必须按上一节授权；在另一台电脑上运行时，默认会尝试连接那台电脑配置的实例，不会自动连接本仓库作者的数据库。

如需 SQL Server 身份验证，目标实例必须启用 SQL Server 身份验证（混合模式），并将连接字符串改为 SQL 登录配置，例如 `User ID=应用登录名;Password=本机设置的密码;`。同时需要为该 SQL 登录名创建 `GraduateManagementDB` 数据库用户并加入 `GraduateAppRole`。不要把个人 `sa` 密码或其他真实凭据提交到 GitHub。`sa` 是 SQL Server 登录名，不是实例名；桌面应用只需连接到有正确数据库权限的实例和账号。

## 编译与运行

1. 在 Visual Studio 中打开解决方案，等待 NuGet 依赖还原完成。
2. 确认数据库已初始化、应用运行身份已获数据库角色授权，并检查 `App.config` 连接字符串。
3. 选择 `Debug` 或 `Release` 配置并生成解决方案，然后启动项目。
4. 在登录窗体中使用上面的演示账号登录。

编译输出位于 `bin/`，该目录已被 `.gitignore` 排除。切换到新电脑后需要在本机配置 SQL Server 连接和数据库权限。

## 备份提示

应用内的数据库备份由 SQL Server 服务执行。选择的 `.bak` 路径必须是 **SQL Server 服务所在主机**上的路径，并且 SQL Server 服务账号需要有写入权限。若数据库在远程服务器，备份文件会生成在服务器侧，而不一定出现在运行桌面客户端的电脑上。

## Git 仓库

仓库地址：[yutao135/College-Graduates-Employment-and-Departure-Management-Desktop-System](https://github.com/yutao135/College-Graduates-Employment-and-Departure-Management-Desktop-System)
