using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.UI;

namespace GraduateEmploymentManagementSystem.DAL
{
    /// <summary>
    /// 专业数据访问层（对应 Sys_Major 表）
    /// 包含 BLL 所需全部方法：IsMajorNameExistsInCollege、AddMajor、GetMajorByID 等
    /// </summary>
    public class SysMajorDAL
    {
        /// <summary>
        /// 校验同一学院下专业名称是否已存在（核心：学院内唯一）
        /// </summary>
        public bool IsMajorNameExistsInCollege(string majorName, string collegeID)
        {
            string sql = @"SELECT COUNT(1) FROM Sys_Major 
                          WHERE MajorName = @MajorName AND CollegeID = @CollegeID";
            SqlParameter[] paras = {
                new SqlParameter("@MajorName", majorName),
                new SqlParameter("@CollegeID", collegeID)
            };
            // 同一学院下存在相同名称则返回true
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, paras)) > 0;
        }

        /// <summary>
        /// 校验专业代码是否已存在（全局唯一）
        /// </summary>
        public bool IsMajorCodeExists(string majorCode)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Major WHERE MajorCode = @MajorCode";
            SqlParameter para = new SqlParameter("@MajorCode", majorCode);
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, para)) > 0;
        }

        /// <summary>
        /// 【新增】编辑时校验专业代码唯一性（排除自身，全局唯一）
        /// </summary>
        public bool IsMajorCodeExistsExcludeSelf(string majorCode, string excludeMajorID)
        {
            string sql = @"SELECT COUNT(1) FROM Sys_Major 
                          WHERE MajorCode = @MajorCode AND MajorID != @ExcludeMajorID";
            SqlParameter[] paras = {
                new SqlParameter("@MajorCode", majorCode),
                new SqlParameter("@ExcludeMajorID", excludeMajorID)
            };
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, paras)) > 0;
        }

        /// <summary>
        /// 新增专业
        /// </summary>
        public bool AddMajor(SysMajor major)
        {
            string sql = @"INSERT INTO Sys_Major (MajorID, MajorName, MajorCode, CollegeID)
                          VALUES (@MajorID, @MajorName, @MajorCode, @CollegeID)";

            SqlParameter[] paras = {
                new SqlParameter("@MajorID", major.MajorID),
                new SqlParameter("@MajorName", major.MajorName),
                new SqlParameter("@MajorCode", major.MajorCode),
                new SqlParameter("@CollegeID", major.CollegeID)
            };

            // 执行新增，受影响行数>0则成功
            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        /// <summary>
        /// 根据专业ID查询专业信息
        /// </summary>
        public SysMajor GetMajorByID(string majorID)
        {
            string sql = "SELECT * FROM Sys_Major WHERE MajorID = @MajorID";
            SqlParameter para = new SqlParameter("@MajorID", majorID);
            DataTable dt = DBHelper.ExecuteDataTable(sql, para);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new SysMajor
                {
                    MajorID = row["MajorID"].ToString(),
                    MajorName = row["MajorName"].ToString(),
                    MajorCode = row["MajorCode"].ToString(),
                    CollegeID = row["CollegeID"].ToString()
                };
            }
            return null; // 未找到对应专业
        }

        /// <summary>
        /// 根据学院ID查询专业列表（BLL核心调用方法）
        /// </summary>
        public List<SysMajor> GetMajorByCollegeID(string collegeID)
        {
            string sql = "SELECT * FROM Sys_Major WHERE CollegeID = @CollegeID ORDER BY MajorID";
            SqlParameter para = new SqlParameter("@CollegeID", collegeID);
            DataTable dt = DBHelper.ExecuteDataTable(sql, para);

            List<SysMajor> majorList = new List<SysMajor>();
            foreach (DataRow row in dt.Rows)
            {
                majorList.Add(new SysMajor
                {
                    MajorID = row["MajorID"].ToString(),
                    MajorName = row["MajorName"].ToString(),
                    MajorCode = row["MajorCode"].ToString(),
                    CollegeID = row["CollegeID"].ToString()
                });
            }
            return majorList;
        }

        /// <summary>
        /// 查询所有专业（管理员权限使用）
        /// </summary>
        public List<SysMajor> GetAllMajors()
        {
            string sql = "SELECT * FROM Sys_Major ORDER BY CollegeID, MajorID";
            DataTable dt = DBHelper.ExecuteDataTable(sql);

            List<SysMajor> majorList = new List<SysMajor>();
            foreach (DataRow row in dt.Rows)
            {
                majorList.Add(new SysMajor
                {
                    MajorID = row["MajorID"].ToString(),
                    MajorName = row["MajorName"].ToString(),
                    MajorCode = row["MajorCode"].ToString(),
                    CollegeID = row["CollegeID"].ToString()
                });
            }
            return majorList;
        }

        // 获取所有专业（含学院名称和ID）
        public List<SysMajorExt> GetAllMajorsExt()
        {
            string sql = @"SELECT m.*, c.CollegeName 
                   FROM Sys_Major m
                   LEFT JOIN Sys_College c ON m.CollegeID = c.CollegeID";
            DataTable dt = DBHelper.ExecuteDataTable(sql);
            List<SysMajorExt> list = new List<SysMajorExt>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SysMajorExt
                {
                    MajorID = row["MajorID"].ToString(),
                    MajorName = row["MajorName"].ToString(),
                    MajorCode = row["MajorCode"].ToString(),
                    CollegeID = row["CollegeID"].ToString(),
                    CollegeName = row["CollegeName"].ToString()
                });
            }
            return list;
        }

        /// <summary>
        /// 校验专业名称唯一性（同一学院）【0个引用：和IsMajorNameExistsInCollege重复】
        /// </summary>
        public bool IsMajorNameExists(string majorName, string collegeID)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Major WHERE MajorName = @MajorName AND CollegeID = @CollegeID";
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql,
                new SqlParameter("@MajorName", majorName),
                new SqlParameter("@CollegeID", collegeID))) > 0;
        }

        /// <summary>
        /// 校验专业ID唯一性【0个引用：暂未使用，可保留】
        /// </summary>
        public bool IsMajorIDExists(string majorID)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Major WHERE MajorID = @MajorID";
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, new SqlParameter("@MajorID", majorID))) > 0;
        }

        // 编辑专业
        public bool UpdateMajor(SysMajor major)
        {
            string sql = @"UPDATE Sys_Major 
                   SET MajorName = @MajorName, MajorCode = @MajorCode, CollegeID = @CollegeID
                   WHERE MajorID = @MajorID";
            SqlParameter[] paras = {
                new SqlParameter("@MajorName", major.MajorName),
                new SqlParameter("@MajorCode", major.MajorCode),
                new SqlParameter("@CollegeID", major.CollegeID),
                new SqlParameter("@MajorID", major.MajorID)
            };
            return DBHelper.ExecuteNonQuery(sql, paras) > 0;
        }

        // 删除专业
        public bool DeleteMajor(string majorID)
        {
            string sql = "DELETE FROM Sys_Major WHERE MajorID = @MajorID";
            return DBHelper.ExecuteNonQuery(sql, new SqlParameter("@MajorID", majorID)) > 0;
        }

        // 校验是否有关联毕业生
        public bool HasRelatedGraduate(string majorID)
        {
            string sql = "SELECT COUNT(1) FROM Sys_Graduate WHERE MajorID = @MajorID";
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, new SqlParameter("@MajorID", majorID))) > 0;
        }

        /// <summary>
        /// 编辑专业时校验：同一学院下，除当前专业外是否存在同名专业
        /// </summary>
        /// <param name="majorName">专业名称</param>
        /// <param name="currentMajorID">当前编辑的专业ID（排除自身）</param>
        /// <param name="collegeID">所属学院ID</param>
        /// <returns>是否存在重复</returns>
        public bool IsMajorNameExistsExcludeSelf(string majorName, string currentMajorID, string collegeID)
        {
            string sql = @"SELECT COUNT(1) FROM Sys_Major 
                   WHERE MajorName = @MajorName 
                     AND CollegeID = @CollegeID 
                     AND MajorID != @CurrentMajorID"; // 排除当前编辑的专业

            SqlParameter[] paras = {
                new SqlParameter("@MajorName", majorName),
                new SqlParameter("@CollegeID", collegeID),
                new SqlParameter("@CurrentMajorID", currentMajorID)
            };

            // 存在重复返回true，否则返回false
            return Convert.ToInt32(DBHelper.ExecuteScalar(sql, paras)) > 0;
        }
    }
}