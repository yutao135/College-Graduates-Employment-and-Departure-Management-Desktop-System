using System;
using System.Collections.Generic;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.DAL;

namespace GraduateEmploymentManagementSystem.BLL
{
    public class SysOperationLogBLL
    {
        private readonly SysOperationLogDAL _logDAL = new SysOperationLogDAL();

        public bool AddLog(string userID, string operateType, string operateContent, string ipAddress)
        {
            SysOperationLog log = new SysOperationLog
            {
                UserID = userID,
                OperateType = operateType,
                OperateContent = operateContent,
                IPAddress = ipAddress,
                OperateTime = DateTime.Now
            };
            return _logDAL.AddLog(log);
        }

        public List<SysOperationLogExt> QueryLog(DateTime start, DateTime end, string userName, SysUser currentUser)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "Admin")
                throw new InvalidOperationException("当前用户无权查看操作日志！");
            return _logDAL.QueryLog(start, end, userName);
        }

    }
}
