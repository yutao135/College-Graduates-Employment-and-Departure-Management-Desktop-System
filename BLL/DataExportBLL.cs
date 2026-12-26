using System.Data;
using GraduateEmploymentManagementSystem.DAL;
using GraduateEmploymentManagementSystem.Model;
using System;

namespace GraduateEmploymentManagementSystem.BLL
{
    /// <summary>
    /// 数据导出 业务逻辑层
    /// </summary>
    public class DataExportBLL
    {
        private readonly DataExportDAL _dal = new DataExportDAL();

        /// <summary>
        /// 获取毕业生数据（业务层转发）
        /// </summary>
        public DataTable GetGraduateData(SysUser currentUser, string gradYear = "")
        {
            EnsureEmploymentCenter(currentUser);
            return _dal.GetGraduateInfo(gradYear);
        }

        /// <summary>
        /// 获取就业数据（业务层转发）
        /// </summary>
        public DataTable GetEmploymentData(SysUser currentUser, string gradYear = "")
        {
            EnsureEmploymentCenter(currentUser);
            return _dal.GetEmploymentInfo(gradYear);
        }

        private static void EnsureEmploymentCenter(SysUser currentUser)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "就业中心")
                throw new Exception("当前用户无权导出数据！");
        }
    }
}
