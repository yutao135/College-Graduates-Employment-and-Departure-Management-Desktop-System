using System;

namespace GraduateEmploymentManagementSystem.Model
{
    public class SysGraduate
    {
        public string GraduateID { get; set; } // 毕业生编号（主键）
        public string Name { get; set; } // 姓名
        public string Gender { get; set; } // 性别
        public string Nation { get; set; } // 民族
        public string NativePlace { get; set; } // 籍贯
        public string IDCard { get; set; } // 身份证号
        public string Phone { get; set; } // 手机号
        public string MajorID { get; set; } // 所属专业ID
        public int GradYear { get; set; } // 毕业年份
        public DateTime GradTime { get; set; } // 毕业时间
        public string PoliticalStatus { get; set; } // 政治面貌
        // 新增：专业名称（用于界面显示，无需存入数据库）
        public string MajorName { get; set; }
        // 【新增】辅助属性：自动通过MajorID获取CollegeID
        public string CollegeID
        {
            get
            {
                // 实例化专业BLL
                BLL.SysMajorBLL majorBLL = new BLL.SysMajorBLL();
                // 根据当前毕业生的MajorID获取专业
                var major = majorBLL.GetMajorByID(this.MajorID);
                // 返回专业对应的CollegeID（如果专业为空则返回空）
                return major != null ? major.CollegeID : string.Empty;
            }
        }
    }
}