using System;

namespace GraduateEmploymentManagementSystem.Model
{
    /// <summary>
    /// 离校手续实体类（对应 Sys_LeaveProcedure 表）
    /// </summary>
    public class SysLeaveProcedure
    {
        /// <summary>
        /// 手续ID（主键，格式如 PROC_2024CS001）
        /// </summary>
        public string ProcedureID { get; set; }

        /// <summary>
        /// 毕业生编号（外键，关联 Sys_Graduate 表，唯一）
        /// </summary>
        public string GraduateID { get; set; }

        /// <summary>
        /// 申请时间（默认当前时间）
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 审核状态（未提交/待审核/已通过/已拒绝）
        /// </summary>
        public string AuditStatus { get; set; }

        /// <summary>
        /// 审核人ID（外键，关联 Sys_User 表的 UserID 字段，可为空）
        /// </summary>
        public string AuditorID { get; set; }

        /// <summary>
        /// 审核时间（可为空）
        /// </summary>
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 备注（如“未结清学费，审核拒绝”，可为空）
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 新增：用于界面显示的毕业生姓名（扩展字段，数据库无对应列）
        /// </summary>
        public string GraduateName { get; set; }
    }
}