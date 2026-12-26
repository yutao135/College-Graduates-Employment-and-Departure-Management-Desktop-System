using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.UI;
using GraduateEmploymentManagementSystem.Helper;

namespace GraduateEmploymentManagementSystem.DAL
{
    public class SysEmploymentDAL
    {
        public bool AddEmployment(SysEmployment employment)
        {
            string sql = @"INSERT INTO Sys_Employment (EmploymentID, GraduateID, EmpTime, EmpCompany, WorkType, Position, Address, EmpType, SalaryRange)
                          VALUES (@EmploymentID, @GraduateID, @EmpTime, @EmpCompany, @WorkType, @Position, @Address, @EmpType, @SalaryRange)";

            SqlParameter[] paras = {
                new SqlParameter("@EmploymentID", employment.EmploymentID),
                new SqlParameter("@GraduateID", employment.GraduateID),
                new SqlParameter("@EmpTime", employment.EmpTime),
                new SqlParameter("@EmpCompany", string.IsNullOrEmpty(employment.EmpCompany) ? DBNull.Value : (object)employment.EmpCompany),
                new SqlParameter("@WorkType", string.IsNullOrEmpty(employment.WorkType) ? DBNull.Value : (object)employment.WorkType),
                new SqlParameter("@Position", string.IsNullOrEmpty(employment.Position) ? DBNull.Value : (object)employment.Position),
                new SqlParameter("@Address", string.IsNullOrEmpty(employment.Address) ? DBNull.Value : (object)employment.Address),
                new SqlParameter("@EmpType", employment.EmpType),
                new SqlParameter("@SalaryRange", string.IsNullOrEmpty(employment.SalaryRange) ? DBNull.Value : (object)employment.SalaryRange)
            };
            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        public SysEmployment GetEmploymentByGraduateID(string graduateID)
        {
            string sql = "SELECT * FROM Sys_Employment WHERE GraduateID = @GraduateID";
            SqlParameter para = new SqlParameter("@GraduateID", graduateID);
            DataTable dt = DBHelper.ExecuteDataTable(sql, para);
            return dt.Rows.Count > 0 ? DataRowToEmployment(dt.Rows[0]) : null;
        }

        public bool UpdateEmployment(SysEmployment employment)
        {
            string sql = @"UPDATE Sys_Employment 
                          SET EmpTime = @EmpTime, EmpCompany = @EmpCompany, WorkType = @WorkType, 
                              Position = @Position, Address = @Address, EmpType = @EmpType, SalaryRange = @SalaryRange
                          WHERE GraduateID = @GraduateID";

            SqlParameter[] paras = {
                new SqlParameter("@EmpTime", employment.EmpTime),
                new SqlParameter("@EmpCompany", string.IsNullOrEmpty(employment.EmpCompany) ? DBNull.Value : (object)employment.EmpCompany),
                new SqlParameter("@WorkType", string.IsNullOrEmpty(employment.WorkType) ? DBNull.Value : (object)employment.WorkType),
                new SqlParameter("@Position", string.IsNullOrEmpty(employment.Position) ? DBNull.Value : (object)employment.Position),
                new SqlParameter("@Address", string.IsNullOrEmpty(employment.Address) ? DBNull.Value : (object)employment.Address),
                new SqlParameter("@EmpType", employment.EmpType),
                new SqlParameter("@SalaryRange", string.IsNullOrEmpty(employment.SalaryRange) ? DBNull.Value : (object)employment.SalaryRange),
                new SqlParameter("@GraduateID", employment.GraduateID)
            };
            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        public bool IsEmploymentExists(string graduateID)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Employment WHERE GraduateID = @GraduateID";
            SqlParameter para = new SqlParameter("@GraduateID", graduateID);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para)) > 0;
        }

        public Dictionary<string, decimal> GetEmploymentRateByCollege()
        {
            Dictionary<string, decimal> rateDict = new Dictionary<string, decimal>();
            string sql = @"
                SELECT 
                    c.CollegeName,
                    COUNT(DISTINCT g.GraduateID) AS TotalGraduates,
                    COUNT(DISTINCT e.GraduateID) AS EmployedGraduates
                FROM Sys_College c
                LEFT JOIN Sys_Major m ON c.CollegeID = m.CollegeID
                LEFT JOIN Sys_Graduate g ON m.MajorID = g.MajorID
                LEFT JOIN Sys_Employment e ON g.GraduateID = e.GraduateID AND e.EmpType != '待业'
                GROUP BY c.CollegeName
                HAVING COUNT(DISTINCT g.GraduateID) > 0;
            ";
            DataTable dt = DBHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                string name = row["CollegeName"].ToString();
                int total = Convert.ToInt32(row["TotalGraduates"]);
                int emp = Convert.ToInt32(row["EmployedGraduates"]);
                decimal rate = total == 0 ? 0 : Math.Round((decimal)emp / total * 100, 2);
                rateDict.Add(name, rate);
            }
            return rateDict;
        }

        private SysEmployment DataRowToEmployment(DataRow row)
        {
            return new SysEmployment
            {
                EmploymentID = row["EmploymentID"].ToString(),
                GraduateID = row["GraduateID"].ToString(),
                EmpTime = Convert.ToDateTime(row["EmpTime"]),
                EmpCompany = row["EmpCompany"] == DBNull.Value ? null : row["EmpCompany"].ToString(),
                WorkType = row["WorkType"] == DBNull.Value ? null : row["WorkType"].ToString(),
                Position = row["Position"] == DBNull.Value ? null : row["Position"].ToString(),
                Address = row["Address"] == DBNull.Value ? null : row["Address"].ToString(),
                EmpType = row["EmpType"].ToString(),
                SalaryRange = row["SalaryRange"] == DBNull.Value ? null : row["SalaryRange"].ToString()
            };
        }

        // ====================== 🔥 核心修改：专业统计 排除待业 ======================
        public List<EmploymentRateStatExt> StatEmploymentRateByMajor(int gradYear)
        {
            string sql = @"SELECT 
                       c.CollegeName,
                       m.MajorName,
                       COUNT(DISTINCT g.GraduateID) AS TotalGraduate,
                       -- 只统计：有就业信息 且 不是待业
                       COUNT(DISTINCT CASE WHEN e.EmpType != '待业' THEN e.GraduateID END) AS EmployedGraduate,
                       CASE WHEN COUNT(DISTINCT g.GraduateID) = 0 THEN 0 
                            ELSE CAST(COUNT(DISTINCT CASE WHEN e.EmpType != '待业' THEN e.GraduateID END) AS FLOAT) / COUNT(DISTINCT g.GraduateID) * 100 
                       END AS EmploymentRate
                   FROM Sys_Graduate g
                   LEFT JOIN Sys_Major m ON g.MajorID = m.MajorID
                   LEFT JOIN Sys_College c ON m.CollegeID = c.CollegeID
                   LEFT JOIN Sys_Employment e ON g.GraduateID = e.GraduateID
                   WHERE g.GradYear = @GradYear
                   GROUP BY c.CollegeName, m.MajorName
                   ORDER BY c.CollegeName, m.MajorName";

            var dt = DBHelper.ExecuteDataTable(sql, new SqlParameter("@GradYear", gradYear));
            var list = new List<EmploymentRateStatExt>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new EmploymentRateStatExt
                {
                    CollegeName = row["CollegeName"].ToString(),
                    MajorName = row["MajorName"].ToString(),
                    TotalGraduate = Convert.ToInt32(row["TotalGraduate"]),
                    EmployedGraduate = Convert.ToInt32(row["EmployedGraduate"]),
                    EmploymentRate = Convert.ToDouble(row["EmploymentRate"])
                });
            }
            return list;
        }

        // ====================== 🔥 核心修改：总统计 排除待业 ======================
        public TotalEmploymentStat StatTotalEmploymentRate(int gradYear)
        {
            string sql = @"SELECT 
                       COUNT(DISTINCT g.GraduateID) AS TotalGraduate,
                       -- 只统计：有就业信息 且 不是待业
                       COUNT(DISTINCT CASE WHEN e.EmpType != '待业' THEN e.GraduateID END) AS EmployedGraduate
                   FROM Sys_Graduate g
                   LEFT JOIN Sys_Employment e ON g.GraduateID = e.GraduateID
                   WHERE g.GradYear = @GradYear";

            var dt = DBHelper.ExecuteDataTable(sql, new SqlParameter("@GradYear", gradYear));
            var row = dt.Rows[0];
            return new TotalEmploymentStat
            {
                TotalGraduate = Convert.ToInt32(row["TotalGraduate"]),
                EmployedGraduate = Convert.ToInt32(row["EmployedGraduate"])
            };
        }

        public List<EmploymentDistStatExt> StatEmploymentDistByRegion(int gradYear)
        {
            string sql = @"SELECT 
                       CASE 
                           WHEN CHARINDEX('省', e.Address) > 0 THEN LEFT(e.Address, CHARINDEX('省', e.Address))
                           WHEN CHARINDEX('市', e.Address) > 0 THEN LEFT(e.Address, CHARINDEX('市', e.Address))
                           ELSE '未知地区'
                       END AS Region,
                       COUNT(DISTINCT e.GraduateID) AS Count,
                       0 AS Percentage
                   FROM Sys_Employment e
                   LEFT JOIN Sys_Graduate g ON e.GraduateID = g.GraduateID
                   WHERE g.GradYear = @GradYear
                   GROUP BY 
                       CASE 
                           WHEN CHARINDEX('省', e.Address) > 0 THEN LEFT(e.Address, CHARINDEX('省', e.Address))
                           WHEN CHARINDEX('市', e.Address) > 0 THEN LEFT(e.Address, CHARINDEX('市', e.Address))
                           ELSE '未知地区'
                       END
                   ORDER BY Count DESC";

            var dt = DBHelper.ExecuteDataTable(sql, new SqlParameter("@GradYear", gradYear));
            var list = new List<EmploymentDistStatExt>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new EmploymentDistStatExt()
                {
                    Region = row["Region"].ToString(),
                    Count = Convert.ToInt32(row["Count"]),
                    Percentage = 0
                });
            }
            return list;
        }

        public List<EmploymentDistStatExt> StatEmploymentDistByEmpType(int gradYear)
        {
            string sql = @"
                SELECT 
                    e.EmpType,
                    COUNT(DISTINCT e.GraduateID) AS Count
                FROM Sys_Employment e
                INNER JOIN Sys_Graduate g ON e.GraduateID = g.GraduateID
                WHERE g.GradYear = @GradYear
                GROUP BY e.EmpType
            ";

            var dt = DBHelper.ExecuteDataTable(sql, new SqlParameter("@GradYear", gradYear));
            var list = new List<EmploymentDistStatExt>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new EmploymentDistStatExt()
                {
                    EmpType = row["EmpType"].ToString(),
                    Count = Convert.ToInt32(row["Count"]),
                    Percentage = 0,
                    Region = ""
                });
            }
            return list;
        }

        public int GetEmpTotalCountByYear(int gradYear)
        {
            string sql = @"
                SELECT COUNT(DISTINCT e.GraduateID) 
                FROM Sys_Employment e
                INNER JOIN Sys_Graduate g ON e.GraduateID = g.GraduateID
                WHERE g.GradYear = @GradYear
            ";
            SqlParameter para = new SqlParameter("@GradYear", gradYear);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para));
        }
        // ===================== 【专属】就业分布分析-地区统计（包含待业+填写地址，不影响其他功能） =====================
        public List<EmploymentDistStatExt> StatEmploymentDistByRegion_IncludeUnemployed(int gradYear)
        {
            string sql = @"SELECT 
                   CASE 
                       WHEN CHARINDEX('省', e.Address) > 0 THEN LEFT(e.Address, CHARINDEX('省', e.Address))
                       WHEN CHARINDEX('市', e.Address) > 0 THEN LEFT(e.Address, CHARINDEX('市', e.Address))
                       ELSE '未知地区'
                   END AS Region,
                   COUNT(DISTINCT e.GraduateID) AS Count,
                   0 AS Percentage
               FROM Sys_Employment e
               INNER JOIN Sys_Graduate g ON e.GraduateID = g.GraduateID
               WHERE g.GradYear = @GradYear 
                 AND e.Address IS NOT NULL 
                 AND e.Address != ''
               GROUP BY 
                   CASE 
                       WHEN CHARINDEX('省', e.Address) > 0 THEN LEFT(e.Address, CHARINDEX('省', e.Address))
                       WHEN CHARINDEX('市', e.Address) > 0 THEN LEFT(e.Address, CHARINDEX('市', e.Address))
                       ELSE '未知地区'
                   END
               ORDER BY Count DESC";

            var dt = DBHelper.ExecuteDataTable(sql, new SqlParameter("@GradYear", gradYear));
            var list = new List<EmploymentDistStatExt>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new EmploymentDistStatExt()
                {
                    Region = row["Region"].ToString(),
                    Count = Convert.ToInt32(row["Count"]),
                    Percentage = 0
                });
            }
            return list;
        }
    }
}