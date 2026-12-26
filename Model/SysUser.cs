using System;

namespace GraduateEmploymentManagementSystem.Model
{
    /// <summary>
    /// 系统用户实体类（对应 Sys_User 表）
    /// </summary>
    public class SysUser
    {
        public string UserID { get; set; } // 用户ID（主键）
        public string UserName { get; set; } // 用户名
        public string Password { get; set; } // 密码（加密）
        public string Role { get; set; } // 角色（Admin/辅导员/就业中心）
        public string CollegeID { get; set; } // 所属学院ID
        public DateTime CreateTime { get; set; } // 创建时间
        public DateTime? LastLoginTime { get; set; } // 最后登录时间（可为空）
    }
}