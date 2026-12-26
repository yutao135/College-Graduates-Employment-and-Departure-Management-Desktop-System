using System;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class EmploymentUpdateForm : ThemedForm
    {
        private readonly SysUser _currentUser;
        private readonly SysEmploymentBLL _employmentBLL = new SysEmploymentBLL();
        private SysGraduate _selectedGraduate;
        private SysEmployment _currentEmployment; // 当前就业信息

        public EmploymentUpdateForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        // 窗体加载：初始化下拉框（核心修改：新增考公、清空多余选项）
        private void EmploymentUpdateForm_Load(object sender, EventArgs e)
        {
            // 1. 初始化【工作性质】下拉框（仅保留4个选项，先清空设计器残留）
            cboWorkType.Items.Clear(); // 关键：清空设计器预设的多余选项
            cboWorkType.Items.AddRange(new string[] { "全职", "兼职", "实习", "其他" });
            cboWorkType.SelectedIndex = 0;

            // 2. 初始化【就业形式】下拉框（新增「考公」选项）
            cboEmpType.Items.Clear(); // 关键：清空设计器残留
            cboEmpType.Items.AddRange(new string[] { "全职就业", "考研", "考公", "创业", "待业", "灵活就业" });
            cboEmpType.SelectedIndex = 0;
        }

        // 选择毕业生（核心修改：显示格式追加专业名称）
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
                txtGraduateInfo.Text =
                    $"毕业生：{_selectedGraduate.Name}（{_selectedGraduate.GraduateID}）- {_selectedGraduate.MajorName}";
                ClearEmploymentInput();
                _currentEmployment = null;
            }
        }

        // 加载就业信息（核心修改：适配Model字段）
        private void btnLoadInfo_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedGraduate == null)
                    throw new Exception("请先选择毕业生！");

                // 查询该毕业生的就业信息
                _currentEmployment = _employmentBLL.GetEmploymentByGraduateID(_selectedGraduate.GraduateID, _currentUser);
                if (_currentEmployment == null)
                {
                    MessageBox.Show("该毕业生暂无就业信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 加载到输入框（完全匹配Model字段）
                txtEmpCompany.Text = _currentEmployment.EmpCompany; // 替换原CompanyName
                cboWorkType.SelectedItem = _currentEmployment.WorkType; // 替换原Industry
                txtPosition.Text = _currentEmployment.Position; // 保留（Model有此字段）
                txtSalaryRange.Text = _currentEmployment.SalaryRange; // 替换原Salary（字符串类型）
                dtpEmpTime.Value = _currentEmployment.EmpTime; // 替换原EmployDate
                txtAddress.Text = _currentEmployment.Address; // 补充（Model有此字段）
                cboEmpType.SelectedItem = _currentEmployment.EmpType; // 补充（Model有此字段）
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 更新就业信息（核心修改：适配Model字段）
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentEmployment == null)
                    throw new Exception("请先加载就业信息！");
                if (string.IsNullOrEmpty(txtEmpCompany.Text.Trim()))
                    throw new Exception("就业单位不能为空！");

                string workType = cboWorkType.SelectedItem?.ToString();
                string empType = cboEmpType.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(workType))
                    throw new Exception("请选择工作性质！");
                if (string.IsNullOrWhiteSpace(empType))
                    throw new Exception("请选择就业形式！");

                // 更新实体（仅修改Model中存在的字段）
                _currentEmployment.EmpCompany = txtEmpCompany.Text.Trim(); // 替换原CompanyName
                _currentEmployment.WorkType = workType; // 替换原Industry
                _currentEmployment.Position = txtPosition.Text.Trim(); // 保留
                _currentEmployment.SalaryRange = txtSalaryRange.Text.Trim(); // 替换原Salary（字符串）
                _currentEmployment.EmpTime = dtpEmpTime.Value; // 替换原EmployDate
                _currentEmployment.Address = txtAddress.Text.Trim(); // 补充
                _currentEmployment.EmpType = empType; // 补充

                // 调用BLL更新就业信息
                var success = _employmentBLL.UpdateEmployment(_currentEmployment, _currentUser);
                if (success)
                {
                    MessageBox.Show("就业信息更新成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // 记录操作日志（适配新字段）
                    if (_currentUser != null && !string.IsNullOrWhiteSpace(_currentUser.UserID))
                    {
                        new SysOperationLogBLL().AddLog(
                            _currentUser.UserID, "更新就业信息",
                            $"更新{_selectedGraduate.Name}的就业信息：单位={_currentEmployment.EmpCompany}，就业形式={_currentEmployment.EmpType}",
                            IPHelper.GetLocalIP());
                    }
                    ClearEmploymentInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 清空就业输入框（适配所有控件）
        private void ClearEmploymentInput()
        {
            txtEmpCompany.Clear(); // 替换原txtCompany
            cboWorkType.SelectedIndex = 0; // 替换原cboIndustry
            txtPosition.Clear();
            txtSalaryRange.Clear(); // 替换原txtSalary
            dtpEmpTime.Value = DateTime.Now; // 替换原dtpEmployDate
            txtAddress.Clear(); // 补充
            cboEmpType.SelectedIndex = 0; // 补充
        }

        // 取消/重置按钮：嵌入 Tab 后无法 Close，改为清空就业输入区
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearEmploymentInput();
        }
    }
}
