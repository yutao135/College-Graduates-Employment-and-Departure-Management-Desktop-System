using System;
using System.Collections.Generic;
using GraduateEmploymentManagementSystem.DAL;
using GraduateEmploymentManagementSystem.Model;

namespace GraduateEmploymentManagementSystem.BLL
{
    /// <summary>
    /// 学院业务逻辑层（校验学院名称唯一性、查询学院信息等）
    /// </summary>
    public class SysCollegeBLL
    {
        // 实例化对应DAL类
        private readonly SysCollegeDAL _collegeDAL = new SysCollegeDAL();

        /// <summary>
        /// 新增学院（校验名称唯一性）
        /// </summary>
        public bool AddCollege(SysCollege college, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            // 1. 基础参数校验
            if (string.IsNullOrEmpty(college.CollegeName))
                throw new Exception("学院名称不能为空！");
            if (string.IsNullOrEmpty(college.CollegeCode))
                throw new Exception("学院代码不能为空！");

            // 2. 校验学院名称唯一性（同一系统中学院名称不能重复）
            if (_collegeDAL.IsCollegeNameExists(college.CollegeName))
                throw new Exception($"学院名称“{college.CollegeName}”已存在，请修改！");

            // 3. 校验学院代码唯一性
            if (_collegeDAL.IsCollegeCodeExists(college.CollegeCode))
                throw new Exception($"学院代码“{college.CollegeCode}”已存在，请修改！");

            // 4. 调用DAL层新增方法
            return _collegeDAL.AddCollege(college);
        }

        /// <summary>
        /// 查询所有学院（用于下拉框绑定等场景）
        /// </summary>
        public List<SysCollege> GetAllColleges()
        {
            return _collegeDAL.GetAllColleges();
        }

        /// <summary>
        /// 根据学院ID查询学院信息
        /// </summary>
        public SysCollege GetCollegeByID(string collegeID)
        {
            if (string.IsNullOrEmpty(collegeID))
                throw new Exception("学院ID不能为空！");

            var college = _collegeDAL.GetCollegeByID(collegeID);
            if (college == null)
                throw new Exception($"未找到ID为“{collegeID}”的学院！");

            return college;
        }

        /// <summary>
        /// 修改学院信息（需重新校验唯一性）
        /// </summary>
        public bool UpdateCollege(SysCollege college, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            // 1. 基础参数校验
            if (string.IsNullOrEmpty(college.CollegeID))
                throw new Exception("学院ID不能为空！");
            if (string.IsNullOrEmpty(college.CollegeName))
                throw new Exception("学院名称不能为空！");
            if (string.IsNullOrEmpty(college.CollegeCode))
                throw new Exception("学院代码不能为空！");

            // 2. 校验名称唯一性（排除当前学院自身）
            if (_collegeDAL.IsCollegeNameExistsExcludeSelf(college.CollegeName, college.CollegeID))
                throw new Exception($"学院名称“{college.CollegeName}”已被其他学院使用，请修改！");
            if (_collegeDAL.IsCollegeCodeExistsExcludeSelf(college.CollegeCode, college.CollegeID))
                throw new Exception($"学院代码“{college.CollegeCode}”已被其他学院使用，请修改！");

            // 3. 调用DAL层修改方法
            return _collegeDAL.UpdateCollege(college);
        }
        // 新增：删除学院的基础方法（极简，只调用DAL）
        public bool DeleteCollege(string collegeID, SysUser currentUser)
        {
            RequireAdmin(currentUser);
            if (string.IsNullOrWhiteSpace(collegeID)) throw new Exception("学院ID不能为空！");
            return new SysCollegeDAL().Delete(collegeID);
        }

        private void RequireAdmin(SysUser currentUser)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "Admin") throw new Exception("当前用户无权维护学院信息！");
        }
    }
}
