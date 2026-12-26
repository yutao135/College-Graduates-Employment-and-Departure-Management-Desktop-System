using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GraduateEmploymentManagementSystem.Model;

// 移除无用的UI层引用（DAL层禁止引用UI层）
// using GraduateEmploymentManagementSystem.UI;

namespace GraduateEmploymentManagementSystem.DAL
{
    /// <summary>
    /// 毕业生数据访问层（修复字段缺失+GradTime异常+DBNull转换）
    /// </summary>
    public class SysGraduateDAL
    {
        /// <summary>
        /// 根据毕业生编号获取信息（包含所有字段+专业名称）
        /// </summary>
        public SysGraduate GetGraduateByID(string graduateID)
        {
            string sql = @"SELECT g.*, m.MajorName
                   FROM Sys_Graduate g
                   LEFT JOIN Sys_Major m ON g.MajorID = m.MajorID
                   WHERE g.GraduateID = @GraduateID";

            var dt = DBHelper.ExecuteDataTable(sql, new SqlParameter("@GraduateID", graduateID));
            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            // 修复：补充所有缺失字段的赋值，处理DBNull
            return new SysGraduate
            {
                GraduateID = row["GraduateID"].ToString(),
                Name = row["Name"].ToString(),
                Gender = row["Gender"] == DBNull.Value ? "" : row["Gender"].ToString(),
                Nation = row["Nation"] == DBNull.Value ? "" : row["Nation"].ToString(),
                NativePlace = row["NativePlace"] == DBNull.Value ? "" : row["NativePlace"].ToString(),
                IDCard = row["IDCard"].ToString(),
                Phone = row["Phone"].ToString(),
                MajorID = row["MajorID"].ToString(),
                GradYear = Convert.ToInt32(row["GradYear"]),
                GradTime = row["GradTime"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["GradTime"]),
                PoliticalStatus = row["PoliticalStatus"] == DBNull.Value ? "" : row["PoliticalStatus"].ToString(),
                MajorName = row["MajorName"] == DBNull.Value ? "" : row["MajorName"].ToString()
            };
        }

        #region 1. 新增毕业生（保留原有修复）
        public bool AddGraduate(SysGraduate graduate)
        {
            string sql = @"INSERT INTO Sys_Graduate (GraduateID, Name, Gender, Nation, NativePlace, IDCard, Phone, MajorID, GradYear, GradTime, PoliticalStatus)
                          VALUES (@GraduateID, @Name, @Gender, @Nation, @NativePlace, @IDCard, @Phone, @MajorID, @GradYear, @GradTime, @PoliticalStatus)";
            SqlParameter[] paras = {
                new SqlParameter("@GraduateID", graduate.GraduateID),
                new SqlParameter("@Name", graduate.Name),
                new SqlParameter("@Gender", graduate.Gender),
                new SqlParameter("@Nation", string.IsNullOrEmpty(graduate.Nation) ? DBNull.Value : (object)graduate.Nation),
                new SqlParameter("@NativePlace", string.IsNullOrEmpty(graduate.NativePlace) ? DBNull.Value : (object)graduate.NativePlace),
                new SqlParameter("@IDCard", graduate.IDCard),
                new SqlParameter("@Phone", graduate.Phone),
                new SqlParameter("@MajorID", graduate.MajorID),
                new SqlParameter("@GradYear", graduate.GradYear),
                new SqlParameter("@GradTime", graduate.GradTime),
                new SqlParameter("@PoliticalStatus", string.IsNullOrEmpty(graduate.PoliticalStatus) ? DBNull.Value : (object)graduate.PoliticalStatus)
            };
            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }
        #endregion

        #region 2. 校验身份证号是否已存在
        public bool IsIDCardExists(string idCard)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Graduate WHERE IDCard = @IDCard";
            SqlParameter para = new SqlParameter("@IDCard", idCard);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para)) > 0;
        }
        #endregion

        #region 3. 校验手机号是否已存在
        public bool IsPhoneExists(string phone)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Graduate WHERE Phone = @Phone";
            SqlParameter para = new SqlParameter("@Phone", phone);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para)) > 0;
        }

        public bool IsPhoneExistsExcludeSelf(string phone, string graduateID)
        {
            const string sql = "SELECT COUNT(1) FROM Sys_Graduate WHERE Phone = @Phone AND GraduateID <> @GraduateID";
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql,
                new SqlParameter("@Phone", phone), new SqlParameter("@GraduateID", graduateID))) > 0;
        }
        #endregion

        #region 4. 多条件查询毕业生（保留原有逻辑）
        public List<SysGraduate> QueryGraduate(string name, string majorID, int? gradYear)
        {
            List<SysGraduate> graduateList = new List<SysGraduate>();
            string sql = "SELECT * FROM Sys_Graduate WHERE 1=1";
            List<SqlParameter> paras = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(name))
            {
                sql += " AND Name LIKE @Name";
                paras.Add(new SqlParameter("@Name", $"%{name}%"));
            }

            if (!string.IsNullOrEmpty(majorID))
            {
                sql += " AND MajorID = @MajorID";
                paras.Add(new SqlParameter("@MajorID", majorID));
            }

            if (gradYear.HasValue)
            {
                sql += " AND GradYear = @GradYear";
                paras.Add(new SqlParameter("@GradYear", gradYear.Value));
            }

            DataTable dt = DBHelper.ExecuteDataTable(sql, paras.ToArray());
            foreach (DataRow row in dt.Rows)
            {
                graduateList.Add(ConvertToGraduate(row));
            }
            return graduateList;
        }
        #endregion

        #region 6. 校验身份证号是否已存在（排除自身）
        public bool IsIDCardExistsExcludeSelf(string idCard, string graduateID)
        {
            string sql = @"SELECT COUNT(1) FROM Sys_Graduate 
                          WHERE IDCard = @IDCard AND GraduateID != @GraduateID";
            SqlParameter[] paras = {
                new SqlParameter("@IDCard", idCard),
                new SqlParameter("@GraduateID", graduateID)
            };
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, paras)) > 0;
        }
        #endregion

        #region 7. 修改毕业生信息（保留原有修复）
        public bool UpdateGraduate(SysGraduate graduate)
        {
            string sql = @"UPDATE Sys_Graduate 
                          SET Name = @Name, Gender = @Gender, Nation = @Nation, NativePlace = @NativePlace,
                          IDCard = @IDCard, Phone = @Phone, MajorID = @MajorID, GradYear = @GradYear,
                          GradTime = @GradTime, PoliticalStatus = @PoliticalStatus
                          WHERE GraduateID = @GraduateID";
            SqlParameter[] paras = {
                new SqlParameter("@Name", graduate.Name),
                new SqlParameter("@Gender", graduate.Gender),
                new SqlParameter("@Nation", string.IsNullOrEmpty(graduate.Nation) ? DBNull.Value : (object)graduate.Nation),
                new SqlParameter("@NativePlace", string.IsNullOrEmpty(graduate.NativePlace) ? DBNull.Value : (object)graduate.NativePlace),
                new SqlParameter("@IDCard", graduate.IDCard),
                new SqlParameter("@Phone", graduate.Phone),
                new SqlParameter("@MajorID", graduate.MajorID),
                new SqlParameter("@GradYear", graduate.GradYear),
                new SqlParameter("@GradTime", graduate.GradTime),
                new SqlParameter("@PoliticalStatus", string.IsNullOrEmpty(graduate.PoliticalStatus) ? DBNull.Value : (object)graduate.PoliticalStatus),
                new SqlParameter("@GraduateID", graduate.GraduateID)
            };
            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }
        #endregion

        #region 辅助方法：DataRow 转换为 SysGraduate 实体（保留原有修复）
        private SysGraduate ConvertToGraduate(DataRow row)
        {
            return new SysGraduate
            {
                GraduateID = row["GraduateID"].ToString(),
                Name = row["Name"].ToString(),
                Gender = row["Gender"].ToString(),
                Nation = row["Nation"] == DBNull.Value ? "" : row["Nation"].ToString(),
                NativePlace = row["NativePlace"] == DBNull.Value ? "" : row["NativePlace"].ToString(),
                IDCard = row["IDCard"].ToString(),
                Phone = row["Phone"].ToString(),
                MajorID = row["MajorID"].ToString(),
                GradYear = Convert.ToInt32(row["GradYear"]),
                GradTime = Convert.ToDateTime(row["GradTime"]),
                PoliticalStatus = row["PoliticalStatus"] == DBNull.Value ? "" : row["PoliticalStatus"].ToString()
            };
        }
        #endregion

        #region 8. 校验毕业生编号是否已存在
        public bool IsGraduateIDExists(string graduateID)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Graduate WHERE GraduateID = @GraduateID";
            SqlParameter para = new SqlParameter("@GraduateID", graduateID);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para)) > 0;
        }
        #endregion

        #region 关键修复：QueryGraduateByCollege（补充所有缺失字段）
        public List<SysGraduate> QueryGraduateByCollege(string collegeID, string name, string majorID, int? gradYear)
        {
            // 修复1：SQL查询添加所有缺失字段（Nation、NativePlace、IDCard、GradTime、PoliticalStatus）
            string sql = @"SELECT g.GraduateID, g.Name, g.Gender, g.Nation, g.NativePlace, g.IDCard, 
                                 g.Phone, g.GradYear, g.GradTime, g.PoliticalStatus, g.MajorID, m.MajorName
                   FROM Sys_Graduate g
                   LEFT JOIN Sys_Major m ON g.MajorID = m.MajorID
                   WHERE m.CollegeID = @CollegeID"; // 辅导员只能查自己学院

            var paras = new List<SqlParameter>
            {
                new SqlParameter("@CollegeID", collegeID)
            };

            // 筛选条件（保留不变）
            if (!string.IsNullOrEmpty(name))
            {
                sql += " AND g.Name LIKE @Name";
                paras.Add(new SqlParameter("@Name", "%" + name + "%"));
            }
            if (!string.IsNullOrEmpty(majorID))
            {
                sql += " AND g.MajorID = @MajorID";
                paras.Add(new SqlParameter("@MajorID", majorID));
            }
            if (gradYear.HasValue)
            {
                sql += " AND g.GradYear = @GradYear";
                paras.Add(new SqlParameter("@GradYear", gradYear.Value));
            }

            var dt = DBHelper.ExecuteDataTable(sql, paras.ToArray());
            var list = new List<SysGraduate>();
            foreach (DataRow row in dt.Rows)
            {
                // 修复2：补充所有缺失字段的赋值，处理DBNull
                list.Add(new SysGraduate
                {
                    GraduateID = row["GraduateID"].ToString(),
                    Name = row["Name"].ToString(),
                    Gender = row["Gender"] == DBNull.Value ? "" : row["Gender"].ToString(),
                    // 新增：赋值Nation字段
                    Nation = row["Nation"] == DBNull.Value ? "" : row["Nation"].ToString(),
                    // 新增：赋值NativePlace字段
                    NativePlace = row["NativePlace"] == DBNull.Value ? "" : row["NativePlace"].ToString(),
                    // 新增：赋值IDCard字段
                    IDCard = row["IDCard"].ToString(),
                    Phone = row["Phone"].ToString(),
                    GradYear = Convert.ToInt32(row["GradYear"]),
                    // 新增：赋值GradTime字段（处理DBNull）
                    GradTime = row["GradTime"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["GradTime"]),
                    // 新增：赋值PoliticalStatus字段
                    PoliticalStatus = row["PoliticalStatus"] == DBNull.Value ? "" : row["PoliticalStatus"].ToString(),
                    MajorID = row["MajorID"].ToString(),
                    MajorName = row["MajorName"] == DBNull.Value ? "" : row["MajorName"].ToString()
                });
            }
            return list;
        }
        #endregion

        #region 按毕业年份统计总毕业生人数
        public int GetTotalByGradYear(int gradYear)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Graduate WHERE GradYear = @GradYear";
            SqlParameter para = new SqlParameter("@GradYear", gradYear);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para));
        }
        #endregion
    }
}
