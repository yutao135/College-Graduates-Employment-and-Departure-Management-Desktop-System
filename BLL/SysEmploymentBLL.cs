using System;
using System.Collections.Generic;
using System.Linq; // 新增：用于LINQ查询（FirstOrDefault/Sum）
using System.Text;
using GraduateEmploymentManagementSystem.DAL;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.UI;
using GraduateEmploymentManagementSystem.Helper; // 引用统一的辅助类命名空间

namespace GraduateEmploymentManagementSystem.BLL
{
    /// <summary>
    /// 就业信息业务逻辑层（就业时间校验、就业信息管理等）
    /// </summary>
    public class SysEmploymentBLL
    {
        private readonly SysEmploymentDAL _employmentDAL = new SysEmploymentDAL();
        private readonly SysGraduateBLL _graduateBLL = new SysGraduateBLL(); // 依赖毕业生BLL校验毕业生合法性

        // 新增就业信息
        public bool AddEmployment(SysEmployment employment, SysUser currentUser)
        {
            if (employment == null) throw new ArgumentNullException(nameof(employment));
            if (string.IsNullOrWhiteSpace(employment.GraduateID)) throw new Exception("毕业生编号不能为空！");
            if (string.IsNullOrWhiteSpace(employment.EmploymentID)) throw new Exception("就业信息编号不能为空！");
            if (string.IsNullOrWhiteSpace(employment.EmpCompany)) throw new Exception("就业单位不能为空！");
            if (string.IsNullOrWhiteSpace(employment.EmpType)) throw new Exception("就业形式不能为空！");
            // 简化：只校验毕业生是否存在
            var graduate = _graduateBLL.GetGraduateByID(employment.GraduateID);
            EnsureCounselorScope(currentUser, graduate.CollegeID);
            if (employment.EmpTime == DateTime.MinValue || employment.EmpTime < graduate.GradTime)
                throw new Exception("就业时间不能早于毕业时间！");
            if (_employmentDAL.IsEmploymentExists(employment.GraduateID))
                throw new Exception("该毕业生已有就业信息，请使用更新功能！");
            return _employmentDAL.AddEmployment(employment);
        }

        /// <summary>
        /// 根据毕业生ID查询就业信息
        /// </summary>
        public SysEmployment GetEmploymentByGraduateID(string graduateID, SysUser currentUser)
        {
            if (string.IsNullOrEmpty(graduateID))
                throw new Exception("毕业生编号不能为空！");

            // 校验毕业生是否存在
            var graduate = _graduateBLL.GetGraduateByID(graduateID);
            EnsureCounselorScope(currentUser, graduate.CollegeID);

            return _employmentDAL.GetEmploymentByGraduateID(graduateID);
        }

        /// <summary>
        /// 更新就业信息（重新校验就业时间）
        /// </summary>
        public bool UpdateEmployment(SysEmployment employment, SysUser currentUser)
        {
            // 1. 基础校验
            if (string.IsNullOrEmpty(employment.GraduateID))
                throw new Exception("毕业生编号不能为空！");
            if (employment.EmpTime == DateTime.MinValue)
                throw new Exception("就业时间不能为空！");

            // 2. 校验毕业生和毕业时间
            var graduate = _graduateBLL.GetGraduateByID(employment.GraduateID);
            EnsureCounselorScope(currentUser, graduate.CollegeID);
            if (employment.EmpTime < graduate.GradTime)
                throw new Exception($"就业时间“{employment.EmpTime:yyyy-MM-dd}”不能早于毕业时间“{graduate.GradTime:yyyy-MM-dd}”！");

            // 3. 校验就业信息是否存在
            if (!_employmentDAL.IsEmploymentExists(employment.GraduateID))
                throw new Exception($"编号为“{employment.GraduateID}”的毕业生暂无就业信息，请先新增！");

            // 4. 调用DAL层修改方法
            return _employmentDAL.UpdateEmployment(employment);
        }

        private void EnsureCounselorScope(SysUser currentUser, string collegeID)
        {
            var account = currentUser == null ? null : new SysUserDAL().GetUserByID(currentUser.UserID);
            if (account == null || account.Role != "辅导员" || account.CollegeID != currentUser.CollegeID || account.CollegeID != collegeID)
                throw new Exception("当前用户无权维护该学院的就业信息！");
        }

        /// <summary>
        /// 按学院统计就业率（核心统计功能）
        /// </summary>
        public Dictionary<string, decimal> GetEmploymentRateByCollege()
        {
            // 调用DAL层统计方法（返回：学院名称→就业率）
            var statData = _employmentDAL.GetEmploymentRateByCollege();
            if (statData == null || statData.Count == 0)
                throw new Exception("暂无就业统计数据！");

            return statData;
        }

        // 按专业统计就业率
        public List<EmploymentRateStatExt> StatEmploymentRateByMajor(int gradYear)
        {
            return _employmentDAL.StatEmploymentRateByMajor(gradYear);
        }

        // 统计总就业率
        public TotalEmploymentStat StatTotalEmploymentRate(int gradYear)
        {
            return _employmentDAL.StatTotalEmploymentRate(gradYear);
        }

        /// <summary>
        /// 按地区统计（补全所有省份，无数据则人数/占比为0）
        /// </summary>
        public List<EmploymentDistStatExt> StatEmploymentDistByRegion(int gradYear)
        {
            // 1. 从DAL获取数据库中实际的地区数据
            var actualRegionData = _employmentDAL.StatEmploymentDistByRegion(gradYear);

            // 2. 定义【全国所有省级行政区】（可根据你的业务调整，保留主要省份）
            var allProvinces = new List<string>
            {
                "北京市", "天津市", "上海市", "重庆市",
                "河北省", "山西省", "辽宁省", "吉林省", "黑龙江省",
                "江苏省", "浙江省", "安徽省", "福建省", "江西省", "山东省",
                "河南省", "湖北省", "湖南省", "广东省", "海南省",
                "四川省", "贵州省", "云南省", "陕西省", "甘肃省", "青海省",
                "内蒙古自治区", "广西壮族自治区", "西藏自治区", "宁夏回族自治区", "新疆维吾尔自治区",
                "香港特别行政区", "澳门特别行政区", "台湾省"
            };

            // 3. 补全所有省份：存在的用实际数据，不存在的设为0
            var completeRegionData = new List<EmploymentDistStatExt>();
            foreach (var province in allProvinces)
            {
                var existItem = actualRegionData.FirstOrDefault(x => x.Region == province);
                if (existItem != null)
                {
                    completeRegionData.Add(existItem);
                }
                else
                {
                    completeRegionData.Add(new EmploymentDistStatExt
                    {
                        Region = province,
                        Count = 0,
                        Percentage = 0.0
                    });
                }
            }

            // 4. 重新计算占比（占比=该省份人数/总就业人数×100，保留1位小数）
            int totalRegionCount = actualRegionData.Sum(x => x.Count); // 总就业人数（仅实际有数据的）
            foreach (var item in completeRegionData)
            {
                if (totalRegionCount == 0)
                    item.Percentage = 0.0; // 避免除以0
                else
                    item.Percentage = Math.Round((double)item.Count / totalRegionCount * 100, 1);
            }

            return completeRegionData;
        }

        /// <summary>
        /// 按就业形式统计（补全所有形式，无数据则人数/占比为0）
        /// </summary>
        public List<EmploymentDistStatExt> StatEmploymentDistByEmpType(int gradYear)
        {
            // 1. 从DAL获取数据库中实际的就业形式数据
            var actualEmpTypeData = _employmentDAL.StatEmploymentDistByEmpType(gradYear);

            // 2. 定义【系统所有就业形式】（根据你的业务调整）
            var allEmpTypes = new List<string>
            {
                "全职就业", "考研", "考公", "创业", "灵活就业", "待业"
            };

            // 3. 补全所有就业形式：存在的用实际数据，不存在的设为0
            var completeEmpTypeData = new List<EmploymentDistStatExt>();
            foreach (var empType in allEmpTypes)
            {
                var existItem = actualEmpTypeData.FirstOrDefault(x => x.EmpType == empType);
                if (existItem != null)
                {
                    completeEmpTypeData.Add(existItem);
                }
                else
                {
                    completeEmpTypeData.Add(new EmploymentDistStatExt
                    {
                        EmpType = empType,
                        Count = 0,
                        Percentage = 0.0
                    });
                }
            }

            // 4. 重新计算占比（占比=该形式人数/总就业人数×100，保留1位小数）
            int totalEmpTypeCount = actualEmpTypeData.Sum(x => x.Count); // 总就业人数（仅实际有数据的）
            foreach (var item in completeEmpTypeData)
            {
                if (totalEmpTypeCount == 0)
                    item.Percentage = 0.0; // 避免除以0
                else
                    item.Percentage = Math.Round((double)item.Count / totalEmpTypeCount * 100, 1);
            }

            return completeEmpTypeData;
        }

        #region 统计指定年份已录入就业信息的总人数
        public int GetEmpTotalCountByYear(int gradYear)
        {
            return _employmentDAL.GetEmpTotalCountByYear(gradYear);
        }
        #endregion
        // ===================== 【专属】就业分布分析-地区统计（包含待业+填写地址） =====================
        public List<EmploymentDistStatExt> StatEmploymentDistByRegion_IncludeUnemployed(int gradYear)
        {
            return _employmentDAL.StatEmploymentDistByRegion_IncludeUnemployed(gradYear);
        }
    }
}
