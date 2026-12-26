// StatHelper.cs - 统一管理所有统计辅助类，避免重复定义
namespace GraduateEmploymentManagementSystem.Helper
{
    /// <summary>
    /// 就业分布统计辅助类（仅定义一次，全局引用）
    /// </summary>
    public class EmploymentDistStatExt
    {
        public string EmpType { get; set; }    // 就业形式
        public string Region { get; set; }     // 地区
        public int Count { get; set; }         // 人数
        public double Percentage { get; set; } // 占比(%)
    }

    /// <summary>
    /// 专业就业率统计辅助类
    /// </summary>
    public class EmploymentRateStatExt
    {
        public string CollegeName { get; set; }
        public string MajorName { get; set; }
        public int TotalGraduate { get; set; }
        public int EmployedGraduate { get; set; }
        public double EmploymentRate { get; set; }
    }

    /// <summary>
    /// 总就业率统计辅助类
    /// </summary>
    public class TotalEmploymentStat
    {
        public int TotalGraduate { get; set; }
        public int EmployedGraduate { get; set; }
    }
}