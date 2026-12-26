using System;

namespace GraduateEmploymentManagementSystem.Model
{
    /// <summary>
    /// 就业信息实体类（对应 Sys_Employment 表）
    /// </summary>
    public class SysEmployment
    {
        /// <summary>
        /// 就业信息ID（主键，格式如 EMP_2024CS001）
        /// </summary>
        public string EmploymentID { get; set; }

        /// <summary>
        /// 毕业生编号（外键，关联 Sys_Graduate 表，唯一）
        /// </summary>
        public string GraduateID { get; set; }

        /// <summary>
        /// 就业时间
        /// </summary>
        public DateTime EmpTime { get; set; }

        /// <summary>
        /// 就业单位
        /// </summary>
        public string EmpCompany { get; set; }

        /// <summary>
        /// 工作性质（全职/兼职/实习，可为空）
        /// </summary>
        public string WorkType { get; set; }

        /// <summary>
        /// 职务（如“软件工程师”，可为空）
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// 工作地址（可为空）
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 就业形式（全职/考研/创业/待业）
        /// </summary>
        public string EmpType { get; set; }

        /// <summary>
        /// 薪资范围（如“8k-12k”，可为空）
        /// </summary>
        public string SalaryRange { get; set; }
    }
}