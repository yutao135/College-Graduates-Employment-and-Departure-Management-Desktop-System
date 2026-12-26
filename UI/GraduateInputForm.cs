using System;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.BLL;
using System.Collections.Generic;
using GraduateEmploymentManagementSystem.Common;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class GraduateInputForm : ThemedForm
    {
        private readonly SysUser _currentUser; // 当前辅导员用户
        private readonly SysMajorBLL _majorBLL = new SysMajorBLL();
        private readonly SysGraduateBLL _graduateBLL = new SysGraduateBLL();
        private readonly SysOperationLogBLL _logBLL = new SysOperationLogBLL();

        // 接收当前用户（辅导员）
        public GraduateInputForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        // 窗体加载：绑定性别+政治面貌+专业下拉框
        private void GraduateInputForm_Load(object sender, EventArgs e)
        {
            // 1. 绑定性别（先清空避免重复）
            cboGender.Items.Clear();
            cboGender.Items.AddRange(new string[] { "男", "女" });
            cboGender.SelectedIndex = -1;

            // 2. 绑定政治面貌（新增）
            cboPoliticalStatus.Items.Clear();
            // 预设常见政治面貌选项，可根据实际业务调整
            cboPoliticalStatus.Items.AddRange(new string[] {
                "群众", "共青团员", "中共党员", "中共预备党员", "无党派人士"
            });
            cboPoliticalStatus.SelectedIndex = -1;

            // 3. 绑定专业（仅当前辅导员所属学院的专业）
            BindMajorComboBox();
        }

        /// <summary>
        /// 绑定辅导员所属学院的专业
        /// </summary>
        private void BindMajorComboBox()
        {
            try
            {
                if (_currentUser == null || string.IsNullOrWhiteSpace(_currentUser.CollegeID))
                {
                    cboMajor.DataSource = null;
                    return;
                }

                List<SysMajor> majorList = _majorBLL.GetMajorByCollegeID(_currentUser);
                cboMajor.DataSource = majorList;
                cboMajor.DisplayMember = "MajorName";
                cboMajor.ValueMember = "MajorID";
                cboMajor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"绑定专业失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 保存毕业生信息（补全新增字段校验和赋值）
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // 核心校验（保留原有+新增字段校验）
                if (string.IsNullOrEmpty(txtGraduateID.Text.Trim()))
                    throw new Exception("毕业生编号不能为空！");
                if (string.IsNullOrEmpty(txtName.Text.Trim()))
                    throw new Exception("姓名不能为空！");
                if (cboGender.SelectedItem == null)
                    throw new Exception("请选择性别！");
                if (string.IsNullOrEmpty(txtNation.Text.Trim())) // 新增
                    throw new Exception("民族不能为空！");
                if (string.IsNullOrEmpty(txtNativePlace.Text.Trim())) // 新增
                    throw new Exception("籍贯不能为空！");
                if (cboPoliticalStatus.SelectedItem == null) // 新增
                    throw new Exception("请选择政治面貌！");
                if (txtIDCard.Text.Trim().Length != 18)
                    throw new Exception("身份证号必须18位！");
                if (txtPhone.Text.Trim().Length != 11)
                    throw new Exception("手机号必须11位！");
                if (cboMajor.SelectedValue == null)
                    throw new Exception("请选择所属专业！");
                if (!int.TryParse(txtGradYear.Text.Trim(), out int gradYear))
                    throw new Exception("毕业年份必须是数字！");

                // 构建实体（补全新增字段赋值）
                SysGraduate graduate = new SysGraduate
                {
                    GraduateID = txtGraduateID.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    Gender = cboGender.SelectedItem.ToString(),
                    Nation = txtNation.Text.Trim(), // 新增：民族
                    NativePlace = txtNativePlace.Text.Trim(), // 新增：籍贯
                    IDCard = txtIDCard.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    MajorID = cboMajor.SelectedValue.ToString(),
                    GradYear = gradYear,
                    GradTime = new DateTime(gradYear, 6, 30), // 默认毕业时间6月30日
                    PoliticalStatus = cboPoliticalStatus.SelectedItem.ToString() // 新增：政治面貌
                };

                // 调用BLL保存（校验毕业生编号唯一性）
                bool result = _graduateBLL.AddGraduate(graduate, _currentUser);
                if (result)
                {
                    MessageBox.Show("毕业生信息录入成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 替换为获取本地IP
                    if (_currentUser != null && !string.IsNullOrWhiteSpace(_currentUser.UserID))
                    {
                        _logBLL.AddLog(_currentUser.UserID, "新增毕业生", $"录入毕业生：{graduate.Name}", IPHelper.GetLocalIP());
                    }
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"录入失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 清空输入框（补全新增控件清空）
        /// </summary>
        private void ClearInput()
        {
            txtGraduateID.Clear();
            txtName.Clear();
            cboGender.SelectedIndex = -1;
            txtNation.Clear(); // 新增
            txtNativePlace.Clear(); // 新增
            cboPoliticalStatus.SelectedIndex = -1; // 新增
            txtIDCard.Clear();
            txtPhone.Clear();
            cboMajor.SelectedIndex = -1;
            txtGradYear.Clear();
        }

        /// <summary>
        /// 取消/重置按钮：嵌入 Tab 后无法 Close，改为清空输入框
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearInput();
        }
    }
}
