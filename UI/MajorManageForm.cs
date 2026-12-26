using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class MajorManageForm : ThemedForm
    {
        private readonly SysMajorBLL _majorBLL = new SysMajorBLL();
        private readonly SysCollegeBLL _collegeBLL = new SysCollegeBLL();
        private readonly SysOperationLogBLL _logBLL = new SysOperationLogBLL();
        private readonly SysUser _currentUser;

        public MajorManageForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            // 终极修复：构造函数直接执行所有初始化（窗体一开就加载，绝不依赖Load事件）
            InitDgvStyle();       // 表格样式
            InitDgvColumns();     // 初始化列
            BindCollegeComboBox();// 绑定学院
            LoadMajorList();      // 加载数据（自动加载！）

            // 加载图标
            imageList1.Images.Add("add", Properties.Resources.add);
            imageList1.Images.Add("edit", Properties.Resources.edit);
            imageList1.Images.Add("ic_delete", Properties.Resources.ic_delete);
            imageList1.Images.Add("ic_delete", Properties.Resources.clear);
        }

        #region 纯原生表格样式（无任何冲突，单击永不跳行）
        private void InitDgvStyle()
        {
            // 标准原生配置，这是唯一正确的选中方式
            dgvMajor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMajor.MultiSelect = false;
            dgvMajor.ReadOnly = true;
            dgvMajor.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvMajor.AllowUserToAddRows = false;

            // 统一UI
            dgvMajor.RowHeadersVisible = false;
            dgvMajor.BackgroundColor = SystemColors.Control;
            dgvMajor.ScrollBars = ScrollBars.Both;

            // 禁止文字换行
            DataGridViewCellStyle noWrapStyle = new DataGridViewCellStyle();
            noWrapStyle.WrapMode = DataGridViewTriState.False;
            dgvMajor.DefaultCellStyle = noWrapStyle;
            dgvMajor.ColumnHeadersDefaultCellStyle = noWrapStyle;
        }
        #endregion

        #region 窗口缩放自适应列宽
        private void MajorManageForm_Resize(object sender, EventArgs e)
        {
            // 缩放时不再做全量列宽重算，避免专业管理页卡顿。
        }

        private void AutoAdjustDataGridViewWidth()
        {
            AppTheme.ApplyBalancedColumnMode(dgvMajor);
        }
        #endregion

        // 清空Load事件，避免重复加载/冲突
        private void MajorManageForm_Load(object sender, EventArgs e)
        {
            // 无代码，所有逻辑已在构造函数执行
        }

        private void BindCollegeComboBox()
        {
            try
            {
                var collegeList = _collegeBLL.GetAllColleges();
                if (collegeList == null || collegeList.Count == 0)
                {
                    cboCollege.DataSource = null;
                    return;
                }
                cboCollege.DataSource = collegeList;
                cboCollege.DisplayMember = "CollegeName";
                cboCollege.ValueMember = "CollegeID";
                cboCollege.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"绑定学院失败：{ex.Message}");
            }
        }

        private void InitDgvColumns()
        {
            dgvMajor.AutoGenerateColumns = false;
            dgvMajor.Columns.Clear();

            dgvMajor.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MajorID",
                HeaderText = "专业ID",
                DataPropertyName = "MajorID"
            });
            dgvMajor.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MajorName",
                HeaderText = "专业名称",
                DataPropertyName = "MajorName"
            });
            dgvMajor.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MajorCode",
                HeaderText = "专业代码",
                DataPropertyName = "MajorCode"
            });
            dgvMajor.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CollegeName",
                HeaderText = "所属学院",
                DataPropertyName = "CollegeName"
            });

            dgvMajor.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CollegeID",
                DataPropertyName = "CollegeID",
                Visible = false
            });
        }

        // 加载数据（仅默认选中第一行，不干涉后续单击）
        private void LoadMajorList()
        {
            try
            {
                List<SysMajorExt> majorList = _majorBLL.GetAllMajorsExt(_currentUser);
                if (majorList == null) majorList = new List<SysMajorExt>();

                dgvMajor.DataSource = null;
                dgvMajor.DataSource = majorList;

                AutoAdjustDataGridViewWidth();

                // 仅加载时默认选中第一行，无任何其他干扰代码
                if (dgvMajor.Rows.Count > 0)
                {
                    dgvMajor.Rows[0].Selected = true;
                }

                if (majorList.Count == 0)
                {
                    MessageBox.Show("暂无专业数据，请新增！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载专业失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 新增专业
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string majorID = txtMajorID.Text.Trim();
                string majorName = txtMajorName.Text.Trim();
                string majorCode = txtMajorCode.Text.Trim();

                if (string.IsNullOrEmpty(majorID))
                    throw new Exception("专业ID不能为空！");
                if (string.IsNullOrEmpty(majorName))
                    throw new Exception("专业名称不能为空！");
                if (cboCollege.SelectedValue == null || string.IsNullOrEmpty(cboCollege.SelectedValue.ToString()))
                    throw new Exception("请选择所属学院！");

                SysMajor major = new SysMajor
                {
                    MajorID = majorID,
                    MajorName = majorName,
                    MajorCode = string.IsNullOrEmpty(majorCode) ? "" : majorCode,
                    CollegeID = cboCollege.SelectedValue.ToString()
                };

                bool result = _majorBLL.AddMajor(major, _currentUser);
                if (result)
                {
                    MessageBox.Show("专业新增成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _logBLL.AddLog(_currentUser.UserID, "新增专业", $"新增专业：{major.MajorName}", IPHelper.GetLocalIP());
                    LoadMajorList();
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"新增失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 编辑专业
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMajor.SelectedRows.Count == 0)
                    throw new Exception("请选择要编辑的专业！");

                string majorID = txtMajorID.Text.Trim();
                string majorName = txtMajorName.Text.Trim();
                if (string.IsNullOrEmpty(majorID))
                    throw new Exception("专业ID不能为空！");
                if (string.IsNullOrEmpty(majorName))
                    throw new Exception("专业名称不能为空！");
                if (cboCollege.SelectedValue == null || string.IsNullOrEmpty(cboCollege.SelectedValue.ToString()))
                    throw new Exception("请选择所属学院！");

                SysMajor major = new SysMajor
                {
                    MajorID = majorID,
                    MajorName = majorName,
                    MajorCode = txtMajorCode.Text.Trim() ?? "",
                    CollegeID = cboCollege.SelectedValue.ToString()
                };

                bool result = _majorBLL.UpdateMajor(major, _currentUser);
                if (result)
                {
                    MessageBox.Show("专业编辑成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _logBLL.AddLog(_currentUser.UserID, "编辑专业", $"编辑专业：{major.MajorName}", IPHelper.GetLocalIP());
                    LoadMajorList();
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"编辑失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 删除专业
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMajor.SelectedRows.Count == 0)
                    throw new Exception("请选择要删除的专业！");

                var majorIDCell = dgvMajor.SelectedRows[0].Cells["MajorID"];
                var majorNameCell = dgvMajor.SelectedRows[0].Cells["MajorName"];
                if (majorIDCell.Value == null || majorNameCell.Value == null)
                    throw new Exception("选中的专业数据异常，无法删除！");

                string majorID = majorIDCell.Value.ToString();
                string majorName = majorNameCell.Value.ToString();

                if (MessageBox.Show($"确定删除专业“{majorName}”吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;

                if (_majorBLL.HasRelatedGraduate(majorID))
                    throw new Exception("该专业已关联毕业生，无法删除！");

                bool result = _majorBLL.DeleteMajor(majorID, _currentUser);
                if (result)
                {
                    MessageBox.Show("专业删除成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _logBLL.AddLog(_currentUser.UserID, "删除专业", $"删除专业：{majorName}", IPHelper.GetLocalIP());
                    LoadMajorList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 双击填充（保留原有功能）
        private void dgvMajor_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            SysMajorExt selectedMajor = dgvMajor.Rows[e.RowIndex].DataBoundItem as SysMajorExt;
            if (selectedMajor == null) return;

            txtMajorID.Text = selectedMajor.MajorID ?? "";
            txtMajorName.Text = selectedMajor.MajorName ?? "";
            txtMajorCode.Text = selectedMajor.MajorCode ?? "";

            if (!string.IsNullOrEmpty(selectedMajor.CollegeID))
            {
                cboCollege.SelectedValue = selectedMajor.CollegeID;
            }
            else
            {
                cboCollege.SelectedIndex = -1;
            }
        }

        // 清空输入框
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }

        private void ClearInput()
        {
            txtMajorID.Clear();
            txtMajorName.Clear();
            txtMajorCode.Clear();
            cboCollege.SelectedIndex = -1;
        }
    }

    public class SysMajorExt : SysMajor
    {
        public string CollegeName { get; set; }
    }
}
