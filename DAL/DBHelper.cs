using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace GraduateEmploymentManagementSystem.DAL
{
    /// <summary>
    /// 数据库连接工具类（封装数据库连接、执行SQL方法）
    /// </summary>
    public class DBHelper
    {
        // 固定绑定配置文件中的连接名称
        private const string ConnectionStringName = "GraduateManagementDb";
        // 静态只读连接字符串（全局唯一）
        private static readonly string connStr = GetConnectionString();

        public static string ConnectionString
        {
            get { return connStr; }
        }

        public static string DatabaseName
        {
            get
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connStr);
                return builder.InitialCatalog;
            }
        }

        private static string GetConnectionString()
        {
            // 从App.config读取连接字符串
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringName];
            // 异常处理：配置丢失时抛出明确错误
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException($"未找到名为“{ConnectionStringName}”的数据库连接字符串配置。");
            }

            return settings.ConnectionString;
        }

        /// <summary>
        /// 执行增删改SQL语句（返回受影响行数）
        /// </summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 执行查询SQL语句（返回DataTable结果集）
        /// </summary>
        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        /// <summary>
        /// 执行查询SQL语句（返回单个值，如统计数量）
        /// </summary>
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
