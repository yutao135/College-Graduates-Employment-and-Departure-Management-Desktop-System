using System;

namespace GraduateEmploymentManagementSystem.Model
{
    /// <summary>
    /// 操作日志实体类（对应 Sys_OperationLog 表）
    /// </summary>
    public class SysOperationLog
    {
        /// <summary>
        /// 日志ID（主键，自增）
        /// </summary>
        public int LogID { get; set; }

        /// <summary>
        /// 操作用户ID（外键，关联 Sys_User 表）
        /// </summary>
        public string UserID { get; set; }

        /// <summary>
        /// 操作时间（默认当前时间）
        /// </summary>
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 操作类型（新增/修改/删除/查询/登录等）
        /// </summary>
        public string OperateType { get; set; }

        /// <summary>
        /// 操作内容（如“录入毕业生2024CS001信息”）
        /// </summary>
        public string OperateContent { get; set; }

        /// <summary>
        /// 操作IP地址（可为空）
        /// </summary>
        public string IPAddress { get; set; }
    }
    // 扩展类：添加操作人姓名（关联Sys_User表的UserName）
    // 【关键】移到Model层，让所有层都能访问
    public class SysOperationLogExt : SysOperationLog
    {
        public string UserName { get; set; } // 操作人姓名（扩展字段）
    }
}