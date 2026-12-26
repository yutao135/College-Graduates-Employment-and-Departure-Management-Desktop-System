using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.UI;

namespace GraduateEmploymentManagementSystem.DAL
{
    public class SysOperationLogDAL
    {
        /// <summary>
        /// 新增操作日志（核心方法）
        /// </summary>
        public bool AddLog(SysOperationLog log)
        {
            string sql = @"INSERT INTO Sys_OperationLog 
                          (UserID, OperateTime, OperateType, OperateContent, IPAddress)
                          VALUES 
                          (@UserID, @OperateTime, @OperateType, @OperateContent, @IPAddress)";

            SqlParameter[] paras = {
                new SqlParameter("@UserID", log.UserID),
                new SqlParameter("@OperateTime", log.OperateTime == DateTime.MinValue ? DateTime.Now : log.OperateTime),
                new SqlParameter("@OperateType", log.OperateType),
                new SqlParameter("@OperateContent", log.OperateContent),
                new SqlParameter("@IPAddress", string.IsNullOrEmpty(log.IPAddress) ? DBNull.Value : (object)log.IPAddress)
            };
            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        /// <summary>
        /// 重载新增日志方法
        /// </summary>
        public bool AddLog(string userID, string operateType, string operateContent, string ipAddress = "")
        {
            return AddLog(new SysOperationLog
            {
                UserID = userID,
                OperateTime = DateTime.Now,
                OperateType = operateType,
                OperateContent = operateContent,
                IPAddress = ipAddress
            });
        }

        /// <summary>
        /// 查询日志
        /// </summary>
        public List<SysOperationLogExt> QueryLog(DateTime start, DateTime end, string userName)
        {
            string sql = @"SELECT l.*, u.UserName 
                   FROM Sys_OperationLog l
                   LEFT JOIN Sys_User u ON l.UserID = u.UserID
                   WHERE l.OperateTime BETWEEN @Start AND @End";
            List<SqlParameter> paras = new List<SqlParameter>
            {
                new SqlParameter("@Start", start),
                new SqlParameter("@End", end)
            };

            if (!string.IsNullOrEmpty(userName))
            {
                sql += " AND u.UserName LIKE @UserName";
                paras.Add(new SqlParameter("@UserName", "%" + userName + "%"));
            }
            sql += " ORDER BY l.OperateTime DESC";

            DataTable dt = DBHelper.ExecuteDataTable(sql, paras.ToArray());
            List<SysOperationLogExt> list = new List<SysOperationLogExt>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SysOperationLogExt
                {
                    LogID = Convert.ToInt32(row["LogID"]),
                    UserID = row["UserID"].ToString(),
                    UserName = row["UserName"].ToString(),
                    OperateTime = Convert.ToDateTime(row["OperateTime"]),
                    OperateType = row["OperateType"].ToString(),
                    OperateContent = row["OperateContent"].ToString(),
                    IPAddress = row["IPAddress"].ToString()
                });
            }
            return list;
        }

    }
}
