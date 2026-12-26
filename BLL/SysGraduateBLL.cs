using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GraduateEmploymentManagementSystem.DAL;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.UI;

namespace GraduateEmploymentManagementSystem.BLL
{
    /// <summary>
    /// 毕业生业务逻辑层（身份证号校验、编号唯一性校验等）
    /// </summary>
    public class SysGraduateBLL
    {
        private readonly SysGraduateDAL _graduateDAL = new SysGraduateDAL();
        private readonly SysMajorBLL _majorBLL = new SysMajorBLL(); // 依赖专业BLL校验专业合法性
        /// <summary>
        /// 新增毕业生（核心校验：身份证号格式、毕业生编号唯一性等）
        /// </summary>
        public bool AddGraduate(SysGraduate graduate, SysUser currentUser)
        {
            EnsureCounselorScope(currentUser, graduate?.MajorID);
            // 1. 基础必填项校验
            if (string.IsNullOrEmpty(graduate.GraduateID))
                throw new Exception("毕业生编号不能为空！");
            if (string.IsNullOrEmpty(graduate.Name))
                throw new Exception("姓名不能为空！");
            if (string.IsNullOrEmpty(graduate.Gender) || (graduate.Gender != "男" && graduate.Gender != "女"))
                throw new Exception("性别必须选择“男”或“女”！");
            if (string.IsNullOrEmpty(graduate.IDCard))
                throw new Exception("身份证号不能为空！");
            if (string.IsNullOrEmpty(graduate.Phone))
                throw new Exception("手机号不能为空！");
            if (string.IsNullOrEmpty(graduate.MajorID))
                throw new Exception("所属专业不能为空！");
            if (graduate.GradYear <= 0)
                throw new Exception("毕业年份格式错误！");

            // 2. 身份证号格式校验（18位，支持最后一位X）
            string idCardRegex = @"^\d{17}[\dXx]$";
            if (!Regex.IsMatch(graduate.IDCard, idCardRegex))
                throw new Exception("身份证号格式错误！请输入18位有效身份证号（最后一位可含X）！");

            // 3. 手机号格式校验（11位数字）
            string phoneRegex = @"^\d{11}$";
            if (!Regex.IsMatch(graduate.Phone, phoneRegex))
                throw new Exception("手机号格式错误！请输入11位有效手机号！");

            // 4. 校验专业是否存在
            _majorBLL.GetMajorByID(graduate.MajorID);

            // 5. 校验毕业生编号唯一性（全局唯一）
            if (_graduateDAL.IsGraduateIDExists(graduate.GraduateID))
                throw new Exception($"毕业生编号“{graduate.GraduateID}”已存在，请修改！");

            // 6. 校验身份证号唯一性（全局唯一）
            if (_graduateDAL.IsIDCardExists(graduate.IDCard))
                throw new Exception($"身份证号“{graduate.IDCard}”已绑定其他毕业生，请核实！");

            // 7. 校验手机号唯一性
            if (_graduateDAL.IsPhoneExists(graduate.Phone))
                throw new Exception($"手机号“{graduate.Phone}”已绑定其他毕业生，请核实！");

            // 8. 校验毕业时间合理性（不能晚于当前时间）
            if (graduate.GradTime > DateTime.Now)
                throw new Exception("毕业时间不能晚于当前时间！");

            // 9. 调用DAL层新增方法
            return _graduateDAL.AddGraduate(graduate);
        }

        /// <summary>
        /// 多条件查询毕业生（支持按姓名、专业、毕业年份查询）
        /// </summary>
        public List<SysGraduate> QueryGraduate(string name, string majorID, int? gradYear)
        {
            // 若传入专业ID，校验专业是否存在
            if (!string.IsNullOrEmpty(majorID))
                _majorBLL.GetMajorByID(majorID);

            // 调用DAL层查询方法
            return _graduateDAL.QueryGraduate(name?.Trim(), majorID, gradYear);
        }

        /// <summary>
        /// 根据毕业生ID查询详情
        /// </summary>
        public SysGraduate GetGraduateByID(string graduateID)
        {
            if (string.IsNullOrEmpty(graduateID))
                throw new Exception("毕业生编号不能为空！");

            var graduate = _graduateDAL.GetGraduateByID(graduateID);
            if (graduate == null)
                throw new Exception($"未找到编号为“{graduateID}”的毕业生！");

            return graduate;
        }

        /// <summary>
        /// 修改毕业生信息（重新校验唯一性，排除自身）
        /// </summary>
        public bool UpdateGraduate(SysGraduate graduate, SysUser currentUser)
        {
            EnsureCounselorScope(currentUser, graduate?.MajorID);
            if (graduate == null) throw new ArgumentNullException(nameof(graduate));
            if (string.IsNullOrWhiteSpace(graduate.GraduateID)) throw new Exception("毕业生编号不能为空！");
            if (string.IsNullOrWhiteSpace(graduate.Name)) throw new Exception("姓名不能为空！");
            if (graduate.Gender != "男" && graduate.Gender != "女") throw new Exception("性别必须选择“男”或“女”！");
            if (!Regex.IsMatch(graduate.IDCard ?? "", @"^\d{17}[\dXx]$")) throw new Exception("身份证号格式错误！");
            if (!Regex.IsMatch(graduate.Phone ?? "", @"^\d{11}$")) throw new Exception("手机号格式错误！");
            if (string.IsNullOrWhiteSpace(graduate.MajorID)) throw new Exception("所属专业不能为空！");
            if (graduate.GradYear <= 0) throw new Exception("毕业年份格式错误！");
            if (graduate.GradTime == DateTime.MinValue || graduate.GradTime > DateTime.Today) throw new Exception("毕业时间无效！");
            _majorBLL.GetMajorByID(graduate.MajorID);
            if (_graduateDAL.GetGraduateByID(graduate.GraduateID) == null)
                throw new Exception($"未找到编号为“{graduate.GraduateID}”的毕业生！");
            if (_graduateDAL.IsIDCardExistsExcludeSelf(graduate.IDCard, graduate.GraduateID))
                throw new Exception($"身份证号“{graduate.IDCard}”已绑定其他毕业生，请核实！");
            if (_graduateDAL.IsPhoneExistsExcludeSelf(graduate.Phone, graduate.GraduateID))
                throw new Exception($"手机号“{graduate.Phone}”已绑定其他毕业生，请核实！");

            return _graduateDAL.UpdateGraduate(graduate);
        }
        // SysGraduateBLL.cs（简化查询方法，去掉复杂校验）
        public List<SysGraduate> QueryGraduateByCollege(SysUser currentUser, string name, string majorID, int? gradYear)
        {
            EnsureCounselorScope(currentUser, majorID);
            return _graduateDAL.QueryGraduateByCollege(currentUser.CollegeID, name, majorID, gradYear);
        }

        private void EnsureCounselorScope(SysUser currentUser, string majorID)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "辅导员" || account.CollegeID != currentUser.CollegeID || string.IsNullOrWhiteSpace(account.CollegeID))
                throw new Exception("当前用户无权维护毕业生信息！");
            if (!string.IsNullOrWhiteSpace(majorID) && _majorBLL.GetCollegeIDByMajorID(majorID) != account.CollegeID)
                throw new Exception("只能维护本学院的毕业生信息！");
        }

        #region 按毕业年份获取总毕业生人数
        public int GetTotalByGradYear(int gradYear)
        {
            return _graduateDAL.GetTotalByGradYear(gradYear);
        }
        #endregion
    }
}
