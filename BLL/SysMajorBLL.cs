using System;
using System.Collections.Generic;
using GraduateEmploymentManagementSystem.DAL;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.UI;

namespace GraduateEmploymentManagementSystem.BLL
{
    /// <summary>
    /// 专业业务逻辑层（根据学院ID查询专业、校验专业唯一性等）
    /// </summary>
    public class SysMajorBLL
    {
        private readonly SysMajorDAL _majorDAL = new SysMajorDAL();
        private readonly SysCollegeBLL _collegeBLL = new SysCollegeBLL(); // 依赖学院BLL校验学院合法性

        /// <summary>
        /// 根据学院ID查询专业列表（核心功能：辅导员仅能看到本院专业）
        /// </summary>
        public List<SysMajor> GetMajorByCollegeID(SysUser currentUser)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "辅导员" || account.CollegeID != currentUser.CollegeID || string.IsNullOrWhiteSpace(account.CollegeID))
                throw new Exception("当前用户无权查看学院专业！");
            string collegeID = account.CollegeID;
            if (string.IsNullOrEmpty(collegeID))
                throw new Exception("学院ID不能为空！");

            // 校验学院是否存在（避免传入无效学院ID）
            _collegeBLL.GetCollegeByID(collegeID);

            // 调用DAL层查询方法
            var majorList = _majorDAL.GetMajorByCollegeID(collegeID);
            if (majorList == null || majorList.Count == 0)
                throw new Exception($"该学院暂无关联专业，请先添加专业！");

            return majorList;
        }

        /// <summary>
        /// 新增专业（校验：同一学院下专业名称不能重复）
        /// </summary>
        public bool AddMajor(SysMajor major, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            // 1. 基础参数校验
            if (string.IsNullOrEmpty(major.MajorName))
                throw new Exception("专业名称不能为空！");
            if (string.IsNullOrEmpty(major.CollegeID))
                throw new Exception("所属学院不能为空！");
            if (string.IsNullOrEmpty(major.MajorCode))
                throw new Exception("专业代码不能为空！");

            // 2. 校验学院是否存在
            _collegeBLL.GetCollegeByID(major.CollegeID);

            // 3. 校验同一学院下专业名称唯一性
            if (_majorDAL.IsMajorNameExistsInCollege(major.MajorName, major.CollegeID))
                throw new Exception($"该学院已存在“{major.MajorName}”专业，请修改！");

            // 4. 校验专业代码唯一性（全局唯一）
            if (_majorDAL.IsMajorCodeExists(major.MajorCode))
                throw new Exception($"专业代码“{major.MajorCode}”已存在，请修改！");

            // 5. 调用DAL层新增方法
            return _majorDAL.AddMajor(major);
        }

        /// <summary>
        /// 根据专业ID查询专业信息
        /// </summary>
        public SysMajor GetMajorByID(string majorID)
        {
            if (string.IsNullOrEmpty(majorID))
                throw new Exception("专业ID不能为空！");

            var major = _majorDAL.GetMajorByID(majorID);
            if (major == null)
                throw new Exception($"未找到ID为“{majorID}”的专业！");

            return major;
        }

        /// <summary>
        /// 查询所有专业（管理员权限使用）
        /// </summary>
        public List<SysMajor> GetAllMajors(SysUser currentUser)
        {
            RequireAdmin(currentUser);
            return _majorDAL.GetAllMajors();
        }

        // 新增方法：获取所有专业（含学院名称和ID）
        public List<SysMajorExt> GetAllMajorsExt(SysUser currentUser)
        {
            RequireAdmin(currentUser);
            return _majorDAL.GetAllMajorsExt();
        }

        // 【核心修改】编辑专业（补充完整校验，和新增逻辑对齐）
        public bool UpdateMajor(SysMajor major, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            // 1. 基础必填项校验（和编辑按钮提示一致）
            if (string.IsNullOrEmpty(major.MajorID))
                throw new Exception("专业ID不能为空！");
            if (string.IsNullOrEmpty(major.MajorName))
                throw new Exception("专业名称不能为空！");
            if (string.IsNullOrEmpty(major.MajorCode))
                throw new Exception("专业代码不能为空！");
            if (string.IsNullOrEmpty(major.CollegeID))
                throw new Exception("所属学院不能为空！");

            // 2. 校验专业是否存在（避免编辑不存在的专业）
            GetMajorByID(major.MajorID);

            // 3. 校验学院是否存在（避免编辑到无效学院）
            _collegeBLL.GetCollegeByID(major.CollegeID);

            // 4. 校验同一学院下专业名称唯一性（排除自身）
            if (_majorDAL.IsMajorNameExistsExcludeSelf(major.MajorName, major.MajorID, major.CollegeID))
                throw new Exception($"该学院下已存在“{major.MajorName}”专业，请修改！");

            // 5. 校验专业代码唯一性（全局唯一，排除自身）
            if (_majorDAL.IsMajorCodeExistsExcludeSelf(major.MajorCode, major.MajorID))
                throw new Exception($"专业代码“{major.MajorCode}”已存在，请修改！");

            // 6. 调用DAL执行更新
            return _majorDAL.UpdateMajor(major);
        }

        // 新增方法：删除专业
        public bool DeleteMajor(string majorID, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            if (HasRelatedGraduate(majorID)) throw new Exception("该专业仍关联毕业生，不能删除！");
            return _majorDAL.DeleteMajor(majorID);
        }

        private void RequireAdmin(SysUser currentUser)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "Admin") throw new Exception("当前用户无权维护专业信息！");
        }

        // 新增方法：校验是否有关联毕业生
        public bool HasRelatedGraduate(string majorID)
        {
            return _majorDAL.HasRelatedGraduate(majorID);
        }

        // ========== 新增：根据专业ID获取所属学院ID（批量导入权限校验用） ==========
        public string GetCollegeIDByMajorID(string majorID)
        {
            // 复用已有方法校验专业ID合法性，避免重复代码
            SysMajor major = GetMajorByID(majorID);
            // 返回该专业对应的学院ID
            return major.CollegeID;
        }
    }
}
