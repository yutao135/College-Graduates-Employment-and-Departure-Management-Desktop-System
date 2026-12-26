using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GraduateEmploymentManagementSystem.Model;

namespace GraduateEmploymentManagementSystem.DAL
{
    public class SysUserDAL
    {
        /// <summary>
        /// 用户登录（查询用户名和加密密码是否匹配）
        /// </summary>
        public SysUser GetByUserName(string userName)
        {
            string sql = "SELECT UserID, UserName, Password, Role, CollegeID FROM Sys_User WHERE UserName = @UserName AND IsActive = 1";
            SqlParameter[] paras = { new SqlParameter("@UserName", userName) };

            DataTable dt = DBHelper.ExecuteDataTable(sql, paras);
            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new SysUser
            {
                UserID = row["UserID"].ToString(),
                UserName = row["UserName"].ToString(),
                Password = row["Password"].ToString(),
                Role = row["Role"].ToString(),
                CollegeID = row["CollegeID"] == DBNull.Value ? null : row["CollegeID"].ToString()
            };
        }

        /// <summary>
        /// 根据用户ID查询用户信息
        /// </summary>
        public SysUser GetUserByID(string userID)
        {
            string sql = "SELECT UserID, UserName, Role, CollegeID FROM Sys_User WHERE UserID = @UserID AND IsActive = 1";
            SqlParameter[] paras = new SqlParameter[]
            {
                new SqlParameter("@UserID", userID)
            };

            DataTable dt = DBHelper.ExecuteDataTable(sql, paras);
            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new SysUser
            {
                UserID = row["UserID"].ToString(),
                UserName = row["UserName"].ToString(),
                Role = row["Role"].ToString(),
                CollegeID = row["CollegeID"] == DBNull.Value ? null : row["CollegeID"].ToString()
            };
        }

        /// <summary>
        /// 获取所有用户（账号管理表格显示核心方法）
        /// </summary>
        public List<SysUser> GetAllUsers()
        {
            string sql = "SELECT UserID, UserName, Role, CollegeID, CreateTime, LastLoginTime FROM Sys_User WHERE IsActive = 1 ORDER BY CreateTime DESC";
            DataTable dt = DBHelper.ExecuteDataTable(sql);

            List<SysUser> userList = new List<SysUser>();
            foreach (DataRow row in dt.Rows)
            {
                userList.Add(new SysUser
                {
                    UserID = row["UserID"].ToString(),
                    UserName = row["UserName"].ToString(),
                    Role = row["Role"].ToString(),
                    CollegeID = row["CollegeID"] == DBNull.Value ? null : row["CollegeID"].ToString(),
                    CreateTime = Convert.ToDateTime(row["CreateTime"]),
                    LastLoginTime = row["LastLoginTime"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(row["LastLoginTime"])
                });
            }
            return userList;
        }

        /// <summary>
        /// 新增用户（修复 ?? 运算符错误）
        /// </summary>
        public bool AddUser(SysUser user)
        {
            string sql = @"INSERT INTO Sys_User (UserID, UserName, Password, Role, CollegeID, CreateTime)
                          VALUES (@UserID, @UserName, @Password, @Role, @CollegeID, @CreateTime)";

            SqlParameter[] paras = new SqlParameter[]
            {
                new SqlParameter("@UserID", user.UserID),
                new SqlParameter("@UserName", user.UserName),
                new SqlParameter("@Password", user.Password),
                new SqlParameter("@Role", user.Role),
                // 修复：用三元运算符判断，string转object，避免 ?? 错误
                new SqlParameter("@CollegeID", user.CollegeID == null ? DBNull.Value : (object)user.CollegeID),
                new SqlParameter("@CreateTime", user.CreateTime)
            };

            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        /// <summary>
        /// 更新用户（修复 ?? 运算符错误）
        /// </summary>
        public bool UpdateUser(SysUser user)
        {
            string sql = @"UPDATE Sys_User
                          SET UserName = @UserName, Role = @Role, CollegeID = @CollegeID
                          WHERE UserID = @UserID";

            SqlParameter[] paras = new SqlParameter[]
            {
                new SqlParameter("@UserName", user.UserName),
                new SqlParameter("@Role", user.Role),
                // 修复：用三元运算符判断，string转object，避免 ?? 错误
                new SqlParameter("@CollegeID", user.CollegeID == null ? DBNull.Value : (object)user.CollegeID),
                new SqlParameter("@UserID", user.UserID)
            };

            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        public bool DeactivateUser(string userID)
        {
            string sql = "UPDATE Sys_User SET IsActive = 0 WHERE UserID = @UserID AND UserID <> 'ADM_001'";
            return DBHelper.ExecuteNonQuery(sql, new SqlParameter("@UserID", userID)) > 0;
        }

        public void UpdatePassword(string userID, string passwordHash)
        {
            const string sql = "UPDATE Sys_User SET Password = @Password WHERE UserID = @UserID";
            DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Password", passwordHash), new SqlParameter("@UserID", userID));
        }

        /// <summary>
        /// 更新最后登录时间
        /// </summary>
        public void UpdateLastLoginTime(string userID, DateTime lastLoginTime)
        {
            string sql = "UPDATE Sys_User SET LastLoginTime = @LastLoginTime WHERE UserID = @UserID";
            SqlParameter[] paras = new SqlParameter[]
            {
                new SqlParameter("@LastLoginTime", lastLoginTime),
                new SqlParameter("@UserID", userID)
            };
            DBHelper.ExecuteNonQuery(sql, paras);
        }

        /// <summary>
        /// 校验用户ID是否存在
        /// </summary>
        public bool IsUserIDExists(string userID)
        {
            string sql = "SELECT COUNT(1) FROM Sys_User WHERE UserID = @UserID";
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, new SqlParameter("@UserID", userID))) > 0;
        }

        /// <summary>
        /// 校验用户名是否存在（支持排除自身）
        /// </summary>
        public bool IsUserNameExists(string userName, string excludeUserID = null)
        {
            string sql = "SELECT COUNT(1) FROM Sys_User WHERE UserName = @UserName";
            List<SqlParameter> paras = new List<SqlParameter> { new SqlParameter("@UserName", userName) };

            if (!string.IsNullOrEmpty(excludeUserID))
            {
                sql += " AND UserID != @ExcludeUserID";
                paras.Add(new SqlParameter("@ExcludeUserID", excludeUserID));
            }

            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, paras.ToArray())) > 0;
        }
    }
}
