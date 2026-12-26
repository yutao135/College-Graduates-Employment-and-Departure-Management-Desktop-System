using System;

namespace GraduateEmploymentManagementSystem.Model
{
    /// <summary>
    /// 专业实体类（对应 Sys_Major 表）
    /// </summary>
    public class SysMajor
    {
        /// <summary>
        /// 专业ID（主键，格式如 CS-01）
        /// </summary>
        public string MajorID { get; set; }

        /// <summary>
        /// 专业名称（如“计算机科学与技术”）
        /// </summary>
        public string MajorName { get; set; }

        /// <summary>
        /// 专业代码（唯一，如“080901”）
        /// </summary>
        public string MajorCode { get; set; }

        /// <summary>
        /// 所属学院ID（外键，关联 Sys_College 表）
        /// </summary>
        public string CollegeID { get; set; }
    }
}
