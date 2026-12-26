using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GraduateEmploymentManagementSystem.Model;

namespace GraduateEmploymentManagementSystem.DAL
{
    /// <summary>
    /// 学院数据访问层（对应 Sys_College 表）
    /// 包含 BLL 所需的所有方法：IsCollegeNameExists、AddCollege、UpdateCollege 等
    /// </summary>
    public class SysCollegeDAL
    {
        /// <summary>
        /// 校验学院名称是否已存在（全局唯一）
        /// </summary>
        public bool IsCollegeNameExists(string collegeName)
        {
            string sql = "SELECT COUNT(1) FROM Sys_College WHERE CollegeName = @CollegeName";
            SqlParameter para = new SqlParameter("@CollegeName", collegeName);
            // 执行查询，返回count>0则存在
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para)) > 0;
        }

        /// <summary>
        /// 校验学院代码是否已存在（全局唯一）
        /// </summary>
        public bool IsCollegeCodeExists(string collegeCode)
        {
            string sql = "SELECT COUNT(1) FROM Sys_College WHERE CollegeCode = @CollegeCode";
            SqlParameter para = new SqlParameter("@CollegeCode", collegeCode);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para)) > 0;
        }

        /// <summary>
        /// 新增学院
        /// </summary>
        public bool AddCollege(SysCollege college)
        {
            string sql = @"INSERT INTO Sys_College (CollegeID, CollegeName, CollegeCode, ContactPhone)
                          VALUES (@CollegeID, @CollegeName, @CollegeCode, @ContactPhone)";

            // 参数化查询（避免SQL注入）
            SqlParameter[] paras = {
                new SqlParameter("@CollegeID", college.CollegeID),
                new SqlParameter("@CollegeName", college.CollegeName),
                new SqlParameter("@CollegeCode", college.CollegeCode),
                // 可为空字段处理：如果ContactPhone为null，传入DBNull.Value
                new SqlParameter("@ContactPhone", string.IsNullOrEmpty(college.ContactPhone) ? DBNull.Value : (object)college.ContactPhone)
            };

            // 执行新增，返回受影响行数>0则成功
            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        /// <summary>
        /// 校验学院名称是否已存在（排除自身，用于修改场景）
        /// </summary>
        public bool IsCollegeNameExistsExcludeSelf(string collegeName, string collegeID)
        {
            string sql = @"SELECT COUNT(1) FROM Sys_College 
                          WHERE CollegeName = @CollegeName AND CollegeID != @CollegeID";
            SqlParameter[] paras = {
                new SqlParameter("@CollegeName", collegeName),
                new SqlParameter("@CollegeID", collegeID)
            };
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, paras)) > 0;
        }

        public bool IsCollegeCodeExistsExcludeSelf(string collegeCode, string collegeID)
        {
            const string sql = "SELECT COUNT(1) FROM Sys_College WHERE CollegeCode = @CollegeCode AND CollegeID <> @CollegeID";
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql,
                new SqlParameter("@CollegeCode", collegeCode), new SqlParameter("@CollegeID", collegeID))) > 0;
        }

        /// <summary>
        /// 修改学院信息
        /// </summary>
        public bool UpdateCollege(SysCollege college)
        {
            string sql = @"UPDATE Sys_College 
                          SET CollegeName = @CollegeName, CollegeCode = @CollegeCode, ContactPhone = @ContactPhone
                          WHERE CollegeID = @CollegeID";

            SqlParameter[] paras = {
                new SqlParameter("@CollegeName", college.CollegeName),
                new SqlParameter("@CollegeCode", college.CollegeCode),
                new SqlParameter("@ContactPhone", string.IsNullOrEmpty(college.ContactPhone) ? DBNull.Value : (object)college.ContactPhone),
                new SqlParameter("@CollegeID", college.CollegeID) // 条件：根据学院ID修改
            };

            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        /// <summary>
        /// 查询所有学院（用于下拉框绑定等）
        /// </summary>
        public List<SysCollege> GetAllColleges()
        {
            string sql = "SELECT * FROM Sys_College ORDER BY CollegeID";
            DataTable dt = DBHelper.ExecuteDataTable(sql);

            // 将DataTable转换为List<SysCollege>（实体类列表）
            List<SysCollege> collegeList = new List<SysCollege>();
            foreach (DataRow row in dt.Rows)
            {
                collegeList.Add(new SysCollege
                {
                    CollegeID = row["CollegeID"].ToString(),
                    CollegeName = row["CollegeName"].ToString(),
                    CollegeCode = row["CollegeCode"].ToString(),
                    ContactPhone = row["ContactPhone"] == DBNull.Value ? "" : row["ContactPhone"].ToString()
                });
            }
            return collegeList;
        }

        /// <summary>
        /// 根据学院ID查询学院信息
        /// </summary>
        public SysCollege GetCollegeByID(string collegeID)
        {
            string sql = "SELECT * FROM Sys_College WHERE CollegeID = @CollegeID";
            SqlParameter para = new SqlParameter("@CollegeID", collegeID);
            DataTable dt = DBHelper.ExecuteDataTable(sql, para);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new SysCollege
                {
                    CollegeID = row["CollegeID"].ToString(),
                    CollegeName = row["CollegeName"].ToString(),
                    CollegeCode = row["CollegeCode"].ToString(),
                    ContactPhone = row["ContactPhone"] == DBNull.Value ? "" : row["ContactPhone"].ToString()
                };
            }
            return null; // 未找到对应学院
        }
        // 新增：DAL层删除学院的基础方法（执行SQL删除）
        public bool Delete(string collegeID)
        {
            try
            {
                // 简单的SQL删除语句（参数化查询，避免错误）
                string sql = "DELETE FROM Sys_College WHERE CollegeID = @CollegeID";
                SqlParameter[] paras = { new SqlParameter("@CollegeID", collegeID) };

                // 调用DBHelper执行删除，返回是否成功（影响行数>0即为成功）
                int rows = DBHelper.ExecuteNonQuery(sql, paras);
                return rows > 0;
            }
            catch
            {
                // 出错直接返回false，不额外处理（极简）
                return false;
            }
        }
    }
}
