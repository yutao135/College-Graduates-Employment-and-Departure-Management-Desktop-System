using System;
using System.Collections.Generic;
using System.Linq;
using GraduateEmploymentManagementSystem.DAL;
using GraduateEmploymentManagementSystem.Model;

namespace GraduateEmploymentManagementSystem.BLL
{
    public class SysLeaveProcedureBLL
    {
        private readonly SysLeaveProcedureDAL _leaveDAL = new SysLeaveProcedureDAL();
        private readonly SysGraduateBLL _graduateBLL = new SysGraduateBLL();

        #region 1. 获取本学院【待审核】列表（原有方法保留）
        public List<LeaveAuditDTO> GetPendingListByCollege(string collegeID)
        {
            var leaveList = _leaveDAL.GetPendingList() ?? new List<SysLeaveProcedure>();
            var result = new List<LeaveAuditDTO>();

            foreach (var leave in leaveList)
            {
                var grad = _graduateBLL.GetGraduateByID(leave.GraduateID);
                if (grad != null && grad.CollegeID == collegeID)
                {
                    result.Add(new LeaveAuditDTO
                    {
                        ProcedureID = leave.ProcedureID,
                        GraduateID = grad.GraduateID,
                        Name = grad.Name,
                        MajorName = grad.MajorName,
                        ApplyTime = leave.ApplyTime,
                        AuditStatus = leave.AuditStatus
                    });
                }
            }
            return result;
        }
        #endregion

        #region 【新增】获取本学院【全部状态】列表 + 自定义排序（兼容C#7.3）
        public List<LeaveAuditDTO> GetAllListByCollege(SysUser currentUser)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "辅导员" || account.CollegeID != currentUser.CollegeID || string.IsNullOrWhiteSpace(account.CollegeID))
                throw new Exception("当前用户无权查看离校申请！");
            var result = new List<LeaveAuditDTO>();
            foreach (var leave in _leaveDAL.GetAllListByCollege(account.CollegeID))
            {
                result.Add(new LeaveAuditDTO
                {
                    ProcedureID = leave.ProcedureID,
                    GraduateID = leave.GraduateID,
                    Name = leave.GraduateName,
                    MajorName = leave.MajorName,
                    ApplyTime = leave.ApplyTime,
                    AuditStatus = leave.AuditStatus
                });
            }

            // C#7.3兼容排序：已拒绝 → 待审核 → 已通过
            result = result.OrderBy(s =>
            {
                if (s.AuditStatus == "已拒绝")
                    return 1;
                else if (s.AuditStatus == "待审核")
                    return 2;
                else if (s.AuditStatus == "已通过")
                    return 3;
                else
                    return 4;
            }).ToList();

            return result;
        }
        #endregion

        #region 2. 审核操作（通过/拒绝，原有完整逻辑保留）
        public bool UpdateAudit(string procedureID, string status, SysUser currentUser, string remark)
        {
            if (status != "已通过" && status != "已拒绝") throw new Exception("无效的审核状态！");
            if (string.IsNullOrWhiteSpace(procedureID) || currentUser == null || currentUser.Role != "辅导员" || string.IsNullOrWhiteSpace(currentUser.CollegeID))
                throw new Exception("审核信息不完整！");
            var auditor = new SysUserDAL().GetUserByID(currentUser.UserID);
            if (auditor == null || auditor.Role != "辅导员" || auditor.CollegeID != currentUser.CollegeID)
                throw new Exception("当前用户无权审核该学院申请！");
            return _leaveDAL.UpdatePendingAudit(procedureID, status, currentUser.UserID, currentUser.CollegeID, remark ?? "");
        }
        #endregion

        #region 3. 批量生成离校申请（原有完整逻辑保留）
        public int BatchGenerateApply(SysUser currentUser, int gradYear)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "辅导员" || account.CollegeID != currentUser.CollegeID || string.IsNullOrWhiteSpace(account.CollegeID))
                throw new Exception("当前用户无权生成离校申请！");
            var gradList = _graduateBLL.QueryGraduateByCollege(account, "", "", gradYear) ?? new List<SysGraduate>();
            int count = 0;

            foreach (var grad in gradList)
            {
                if (!_leaveDAL.ExistsByGraduateID(grad.GraduateID))
                {
                    string procedureID = $"PROC_{grad.GraduateID}";

                    var model = new SysLeaveProcedure
                    {
                        ProcedureID = procedureID,
                        GraduateID = grad.GraduateID,
                        ApplyTime = DateTime.Now,
                        AuditStatus = "待审核",
                        AuditorID = null,
                        AuditTime = null,
                        Remark = "申请离校手续"
                    };

                    if (_leaveDAL.AddLeave(model))
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        #endregion

        #region 【新增】对外提供：根据申请编号查单条完整数据（用于读取Remark备注）
        public SysLeaveProcedure GetLeaveModelById(string procedureId)
        {
            return _leaveDAL.GetLeaveByProcedureID(procedureId);
        }
        #endregion
    }

    /// <summary>
    /// UI列表展示DTO（**彻底回滚，删除所有Remark属性**，从根源解决列名报错）
    /// </summary>
    public class LeaveAuditDTO
    {
        public string ProcedureID { get; set; }
        public string GraduateID { get; set; }
        public string Name { get; set; }
        public string MajorName { get; set; }
        public DateTime ApplyTime { get; set; }
        public string AuditStatus { get; set; }
    }
}
