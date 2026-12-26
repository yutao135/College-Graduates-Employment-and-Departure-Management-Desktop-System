using System;

namespace GraduateEmploymentManagementSystem.Model
{
    /// <summary>
    /// 学院实体类（对应 Sys_College 表）
    /// </summary>
    public class SysCollege
    {
        /// <summary>
        /// 学院ID（主键，格式如 CS-计算机学院）
        /// </summary>
        public string CollegeID { get; set; }

        /// <summary>
        /// 学院名称（唯一，如“计算机科学与技术学院”）
        /// </summary>
        public string CollegeName { get; set; }

        /// <summary>
        /// 学院代码（唯一，如“CSXY”）
        /// </summary>
        public string CollegeCode { get; set; }

        /// <summary>
        /// 学院联系电话（可为空）
        /// </summary>
        public string ContactPhone { get; set; }
    }
}