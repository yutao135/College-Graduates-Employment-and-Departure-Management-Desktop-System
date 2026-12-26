using System;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class EmploymentInputForm : ThemedForm
    {
        private readonly SysUser _currentUser;
        private readonly SysEmploymentBLL _employmentBLL = new SysEmploymentBLL();
        private SysGraduate _selectedGraduate; // 选中的毕业生

        public EmploymentInputForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        // 窗体加载：初始化下拉框（适配Model字段）
        private void EmploymentInputForm_Load(object sender, EventArgs e)
        {
            // 1. 初始化【工作性质】下拉框（对应WorkType字段）
            // 先清空设计器预设的多余选项，再绑定目标选项
            cboWorkType.Items.Clear();
            cboWorkType.Items.AddRange(new string[] { "全职", "兼职", "实习", "其他" });
            cboWorkType.SelectedIndex = 0;

            // 2. 初始化【就业形式】下拉框（对应EmpType字段）
            // 新增「考公」选项，保持原有顺序
            cboEmpType.Items.Clear();
            cboEmpType.Items.AddRange(new string[] { "全职就业", "考研", "考公", "创业", "待业", "灵活就业" });
            cboEmpType.SelectedIndex = 0;

            // 3. 就业时间默认当前时间（对应EmpTime字段）
            dtpEmpTime.Value = DateTime.Now;
        }

        // 选择毕业生：打开查询窗体（逻辑不变，仅保留）
        private void btnSelectGraduate_Click(object sender, EventArgs e)
        {
            using (var queryForm = new GraduateQueryForm(_currentUser))
            {
                if (queryForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                SysGraduate selectedGraduate = queryForm.GetSelectedGraduate();
                if (selectedGraduate == null || string.IsNullOrWhiteSpace(selectedGraduate.GraduateID))
                {
                    MessageBox.Show("未选择有效毕业生。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _selectedGraduate = selectedGraduate;
                txtGraduateInfo.Text = $"毕业生：{_selectedGraduate.Name}（{_selectedGraduate.GraduateID}）- {_selectedGraduate.MajorName}";
            }
        }

        // 保存就业信息（核心修改：EmploymentID改为EMP_+毕业生编号）
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // 核心校验（匹配Model字段）
                if (_selectedGraduate == null)
                    throw new Exception("请先选择毕业生！");
                if (string.IsNullOrEmpty(txtEmpCompany.Text.Trim()))
                    throw new Exception("就业单位不能为空！");
                if (string.IsNullOrEmpty(cboEmpType.Text.Trim()))
                    throw new Exception("就业形式不能为空！");

                string workType = cboWorkType.SelectedItem?.ToString();
                string empType = cboEmpType.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(workType))
                    throw new Exception("请选择工作性质！");
                if (string.IsNullOrWhiteSpace(empType))
                    throw new Exception("请选择就业形式！");

                // 构建就业实体（完全匹配Model层SysEmployment字段）
                var employment = new SysEmployment
                {
                    // 核心修改：EmploymentID = EMP_ + 毕业生编号（和数据库示例格式一致）
                    EmploymentID = $"EMP_{_selectedGraduate.GraduateID}",
                    // 毕业生编号（关联选中的毕业生）
                    GraduateID = _selectedGraduate.GraduateID,
                    // 就业时间（对应EmpTime）
                    EmpTime = dtpEmpTime.Value,
                    // 就业单位（对应EmpCompany，替换原CompanyName）
                    EmpCompany = txtEmpCompany.Text.Trim(),
                    // 工作性质（对应WorkType，替换原Industry）
                    WorkType = workType,
                    // 职务（对应Position，保留）
                    Position = txtPosition.Text.Trim(),
                    // 工作地址（对应Address）
                    Address = txtAddress.Text.Trim(),
                    // 就业形式（对应EmpType）
                    EmpType = empType,
                    // 薪资范围（对应SalaryRange，替换原Salary）
                    SalaryRange = txtSalaryRange.Text.Trim()
                };

                // 调用BLL保存就业信息
                var success = _employmentBLL.AddEmployment(employment, _currentUser);
                if (success)
                {
                    MessageBox.Show("就业信息录入成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // 记录操作日志（适配新字段）
                    if (_currentUser != null && !string.IsNullOrWhiteSpace(_currentUser.UserID))
                    {
                        new SysOperationLogBLL().AddLog(
                            _currentUser.UserID, "录入就业信息",
                            $"为{_selectedGraduate.Name}（{_selectedGraduate.GraduateID}）录入就业信息：单位={employment.EmpCompany}，就业形式={employment.EmpType}",
                            IPHelper.GetLocalIP());
                    }
                    // 清空输入框
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 清空输入（适配所有控件）
        private void ClearInput()
        {
            _selectedGraduate = null;
            txtGraduateInfo.Clear();     // 毕业生信息
            txtEmpCompany.Clear();       // 就业单位
            cboWorkType.SelectedIndex = 0;// 工作性质
            txtPosition.Clear();         // 职务
            txtAddress.Clear();          // 工作地址
            cboEmpType.SelectedIndex = 0;// 就业形式
            txtSalaryRange.Clear();      // 薪资范围
            dtpEmpTime.Value = DateTime.Now;// 就业时间
        }

        // 取消/重置按钮：嵌入 Tab 后无法 Close，改为清空所有输入框
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearInput();
        }
    }
}
