using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.DAL;

namespace GraduateEmploymentManagementSystem.DAL
{
    public class SysLeaveProcedureDAL
    {
        #region 1. 获取所有【待审核】的申请（表格显示的核心）
        public List<SysLeaveProcedure> GetPendingList()
        {
            // 只查待审核，过滤已通过/已拒绝/未提交
            string sql = "SELECT * FROM Sys_LeaveProcedure WHERE AuditStatus='待审核'";
            DataTable dt = DBHelper.ExecuteDataTable(sql);
            List<SysLeaveProcedure> list = new List<SysLeaveProcedure>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(ConvertToModel(row));
            }
            return list;
        }
        #endregion

        #region 【新增】获取所有状态的离校申请（无过滤）
        public List<SysLeaveProcedure> GetAllList()
        {
            // 查询所有状态：待审核、已通过、已拒绝
            string sql = "SELECT * FROM Sys_LeaveProcedure";
            DataTable dt = DBHelper.ExecuteDataTable(sql);
            List<SysLeaveProcedure> list = new List<SysLeaveProcedure>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(ConvertToModel(row));
            }
            return list;
        }

        public List<SysLeaveProcedureExt> GetAllListByCollege(string collegeID)
        {
            const string sql = @"SELECT lp.ProcedureID, lp.GraduateID, lp.ApplyTime, lp.AuditStatus, lp.AuditorID, lp.AuditTime, lp.Remark,
                                       g.Name AS GraduateName, m.MajorName
                                FROM Sys_LeaveProcedure lp
                                INNER JOIN Sys_Graduate g ON g.GraduateID = lp.GraduateID
                                INNER JOIN Sys_Major m ON m.MajorID = g.MajorID
                                WHERE m.CollegeID = @CollegeID
                                ORDER BY CASE lp.AuditStatus WHEN '已拒绝' THEN 1 WHEN '待审核' THEN 2 WHEN '已通过' THEN 3 ELSE 4 END, lp.ApplyTime DESC";
            DataTable dt = DBHelper.ExecuteDataTable(sql, new SqlParameter("@CollegeID", collegeID));
            var list = new List<SysLeaveProcedureExt>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SysLeaveProcedureExt
                {
                    ProcedureID = row["ProcedureID"].ToString(), GraduateID = row["GraduateID"].ToString(),
                    ApplyTime = Convert.ToDateTime(row["ApplyTime"]), AuditStatus = row["AuditStatus"].ToString(),
                    AuditorID = row["AuditorID"] == DBNull.Value ? "" : row["AuditorID"].ToString(),
                    AuditTime = row["AuditTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["AuditTime"]),
                    Remark = row["Remark"] == DBNull.Value ? "" : row["Remark"].ToString(),
                    GraduateName = row["GraduateName"].ToString(), MajorName = row["MajorName"].ToString()
                });
            return list;
        }
        #endregion

        #region 2. 根据申请ID查询单条记录
        public SysLeaveProcedure GetLeaveByProcedureID(string procedureID)
        {
            string sql = "SELECT * FROM Sys_LeaveProcedure WHERE ProcedureID=@ProcedureID";
            SqlParameter[] paras = { new SqlParameter("@ProcedureID", procedureID) };
            DataTable dt = DBHelper.ExecuteDataTable(sql, paras);

            if (dt.Rows.Count == 0) return null;
            return ConvertToModel(dt.Rows[0]);
        }
        #endregion

        #region 3. 更新审核信息（通过/拒绝）
        public bool UpdateLeave(SysLeaveProcedure model)
        {
            string sql = @"UPDATE Sys_LeaveProcedure 
                           SET AuditStatus=@AuditStatus,AuditorID=@AuditorID,
                               AuditTime=@AuditTime,Remark=@Remark 
                           WHERE ProcedureID=@ProcedureID";

            SqlParameter[] paras = {
                new SqlParameter("@AuditStatus", model.AuditStatus),
                new SqlParameter("@AuditorID", model.AuditorID),
                new SqlParameter("@AuditTime", model.AuditTime ?? (object)DBNull.Value),
                new SqlParameter("@Remark", model.Remark),
                new SqlParameter("@ProcedureID", model.ProcedureID)
            };

            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        public bool UpdatePendingAudit(string procedureID, string status, string auditorID, string collegeID, string remark)
        {
            const string sql = @"UPDATE lp
                                 SET AuditStatus = @AuditStatus, AuditorID = @AuditorID, AuditTime = @AuditTime, Remark = @Remark
                                 FROM Sys_LeaveProcedure lp
                                 INNER JOIN Sys_Graduate g ON g.GraduateID = lp.GraduateID
                                 INNER JOIN Sys_Major m ON m.MajorID = g.MajorID
                                 WHERE lp.ProcedureID = @ProcedureID AND lp.AuditStatus = '待审核' AND m.CollegeID = @CollegeID";
            return DBHelper.ExecuteNonQuery(sql,
                new SqlParameter("@AuditStatus", status), new SqlParameter("@AuditorID", auditorID),
                new SqlParameter("@AuditTime", DateTime.Now), new SqlParameter("@Remark", remark),
                new SqlParameter("@ProcedureID", procedureID), new SqlParameter("@CollegeID", collegeID)) == 1;
        }
        #endregion

        #region 4. 新增离校申请（修复：空值处理，解决外键冲突）
        public bool AddLeave(SysLeaveProcedure model)
        {
            string sql = @"INSERT INTO Sys_LeaveProcedure
                    (ProcedureID,GraduateID,ApplyTime,AuditStatus,AuditorID,AuditTime,Remark)
                   VALUES
                    (@ProcedureID,@GraduateID,@ApplyTime,@AuditStatus,@AuditorID,@AuditTime,@Remark)";

            SqlParameter[] paras = {
                new SqlParameter("@ProcedureID", model.ProcedureID),
                new SqlParameter("@GraduateID", model.GraduateID),
                new SqlParameter("@ApplyTime", model.ApplyTime),
                new SqlParameter("@AuditStatus", model.AuditStatus),
                new SqlParameter("@AuditorID", string.IsNullOrEmpty(model.AuditorID) ? DBNull.Value : (object)model.AuditorID),
                new SqlParameter("@AuditTime", model.AuditTime ?? (object)DBNull.Value),
                new SqlParameter("@Remark", string.IsNullOrEmpty(model.Remark) ? DBNull.Value : (object)model.Remark)
            };

            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }
        #endregion

        #region 5. 判断该毕业生是否已生成申请（避免重复生成）
        public bool ExistsByGraduateID(string graduateID)
        {
            string sql = "SELECT COUNT(1) FROM Sys_LeaveProcedure WHERE GraduateID=@GraduateID";
            SqlParameter para = new SqlParameter("@GraduateID", graduateID);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para)) > 0;
        }
        #endregion

        #region 辅助方法：DataRow转实体（完全匹配你的数据库字段）
        private SysLeaveProcedure ConvertToModel(DataRow row)
        {
            return new SysLeaveProcedure
            {
                ProcedureID = row["ProcedureID"].ToString(),
                GraduateID = row["GraduateID"].ToString(),
                ApplyTime = Convert.ToDateTime(row["ApplyTime"]),
                AuditStatus = row["AuditStatus"].ToString(),
                AuditorID = row["AuditorID"] == DBNull.Value ? "" : row["AuditorID"].ToString(),
                AuditTime = row["AuditTime"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(row["AuditTime"]),
                Remark = row["Remark"] == DBNull.Value ? "" : row["Remark"].ToString()
            };
        }
        #endregion
    }
}
