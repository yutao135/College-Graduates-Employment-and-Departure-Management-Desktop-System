using System;
using System.Collections.Generic;
using GraduateEmploymentManagementSystem.Common;
using GraduateEmploymentManagementSystem.DAL;
using GraduateEmploymentManagementSystem.Model;

namespace GraduateEmploymentManagementSystem.BLL
{
    public class SysUserBLL
    {
        private readonly SysUserDAL _userDAL = new SysUserDAL();

        /// <summary>
        /// 用户登录业务（包含参数校验、密码加密、日志记录）
        /// </summary>
        public SysUser Login(string userName, string password)
        {
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
                throw new Exception("用户名或密码不能为空！");

            SysUser user = _userDAL.GetByUserName(userName);

            bool needsUpgrade;
            if (user == null || !PasswordHelper.Verify(password, user.Password, out needsUpgrade))
                throw new Exception("用户名或密码错误！");

            if (needsUpgrade)
                _userDAL.UpdatePassword(user.UserID, PasswordHelper.HashPassword(password));
            user.Password = null;

            _userDAL.UpdateLastLoginTime(user.UserID, DateTime.Now);
            new SysOperationLogBLL().AddLog(user.UserID, "登录", $"用户{userName}登录系统", IPHelper.GetLocalIP());

            return user;
        }

        public SysUser GetUserByID(string userID)
        {
            if (string.IsNullOrEmpty(userID))
                throw new Exception("用户ID不能为空！");

            SysUser user = _userDAL.GetUserByID(userID);
            if (user == null)
                throw new Exception($"未找到ID为“{userID}”的用户！");

            return user;
        }

        public List<SysUser> GetAllUsers(SysUser currentUser)
        {
            RequireAdmin(currentUser);
            return _userDAL.GetAllUsers();
        }

        public bool AddUser(SysUser user, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            ValidateRoleAssignment(user);
            if (string.IsNullOrEmpty(user.UserID))
                throw new Exception("用户ID不能为空！");
            if (string.IsNullOrEmpty(user.UserName))
                throw new Exception("用户名不能为空！");
            if (IsUserIDExists(user.UserID))
                throw new Exception("用户ID已存在！");
            if (IsUserNameExists(user.UserName))
                throw new Exception("用户名已存在！");

            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 8)
                throw new Exception("初始密码至少需要8位！");
            user.Password = PasswordHelper.HashPassword(user.Password);

            return _userDAL.AddUser(user);
        }

        public bool UpdateUser(SysUser user, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            ValidateRoleAssignment(user);
            if (string.IsNullOrEmpty(user.UserID))
                throw new Exception("用户ID不能为空！");
            if (string.IsNullOrEmpty(user.UserName))
                throw new Exception("用户名不能为空！");
            if (IsUserNameExists(user.UserName, user.UserID))
                throw new Exception("用户名已存在！");

            return _userDAL.UpdateUser(user);
        }

        public bool DeactivateUser(string userID, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            if (userID == "ADM_001")
                throw new Exception("系统管理员账号不可停用！");

            return _userDAL.DeactivateUser(userID);
        }

        public bool IsUserIDExists(string userID)
        {
            return _userDAL.IsUserIDExists(userID);
        }

        public bool IsUserNameExists(string userName, string excludeUserID = null)
        {
            return _userDAL.IsUserNameExists(userName, excludeUserID);
        }

        private void RequireAdmin(SysUser currentUser)
        {
            SysUser account = currentUser == null ? null : _userDAL.GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "Admin")
                throw new Exception("当前用户无权管理系统账号！");
        }

        private static void ValidateRoleAssignment(SysUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (user.Role != "Admin" && user.Role != "辅导员" && user.Role != "就业中心")
                throw new Exception("用户角色无效！");
            if (user.Role == "辅导员" && string.IsNullOrWhiteSpace(user.CollegeID))
                throw new Exception("辅导员账号必须绑定学院！");
            if (user.Role != "辅导员") user.CollegeID = null;
        }
    }
}
