using System;
using System.Data;
using System.Data.SqlClient;

namespace GraduateEmploymentManagementSystem.DAL
{
    /// <summary>
    /// 数据导出 数据访问层（完全适配Sys_Graduate、Sys_Employment表结构）
    /// </summary>
    public class DataExportDAL
    {
        /// <summary>
        /// 获取毕业生信息（支持毕业年份筛选，包含所有表字段）
        /// </summary>
        public DataTable GetGraduateInfo(string gradYear = "")
        {
            string sql = @"
                SELECT 
                    g.GraduateID AS 学号,
                    g.Name AS 姓名,
                    g.Gender AS 性别,
                    g.Nation AS 民族,
                    g.NativePlace AS 籍贯,
                    LEFT(g.IDCard, 6) + '********' + RIGHT(g.IDCard, 4) AS 身份证号,
                    g.Phone AS 联系电话,
                    m.MajorName AS 专业,
                    g.GradYear AS 毕业年份,
                    g.GradTime AS 毕业时间,
                    g.PoliticalStatus AS 政治面貌
                FROM Sys_Graduate g
                INNER JOIN Sys_Major m ON g.MajorID = m.MajorID
                WHERE 1=1
            ";

            SqlParameter[] paras = Array.Empty<SqlParameter>();
            // 仅当输入有效年份时添加筛选，避免非法输入
            if (!string.IsNullOrWhiteSpace(gradYear) && int.TryParse(gradYear, out int year))
            {
                sql += " AND g.GradYear = @GradYear";
                paras = new[] { new SqlParameter("@GradYear", year) };
            }

            sql += " ORDER BY g.GraduateID ASC";
            return DBHelper.ExecuteDataTable(sql, paras);
        }

        /// <summary>
        /// 获取就业信息（支持毕业年份筛选，完全匹配Sys_Employment字段）
        /// </summary>
        public DataTable GetEmploymentInfo(string gradYear = "")
        {
            string sql = @"
                SELECT 
                    g.GraduateID AS 学号,
                    g.Name AS 姓名,
                    m.MajorName AS 专业,
                    g.GradYear AS 毕业年份,
                    e.EmpCompany AS 单位名称,
                    e.WorkType AS 工作类型,
                    e.Position AS 职位,
                    e.Address AS 工作地点,
                    e.EmpType AS 就业类型,
                    e.SalaryRange AS 薪资范围,
                    e.EmpTime AS 签约时间
                FROM Sys_Employment e
                INNER JOIN Sys_Graduate g ON e.GraduateID = g.GraduateID
                INNER JOIN Sys_Major m ON g.MajorID = m.MajorID
                WHERE 1=1
            ";

            SqlParameter[] paras = Array.Empty<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(gradYear) && int.TryParse(gradYear, out int year))
            {
                sql += " AND g.GradYear = @GradYear";
                paras = new[] { new SqlParameter("@GradYear", year) };
            }

            sql += " ORDER BY g.GraduateID ASC";
            return DBHelper.ExecuteDataTable(sql, paras);
        }
    }
}
