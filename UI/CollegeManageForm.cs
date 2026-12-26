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
    public partial class CollegeManageForm : ThemedForm
    {
        private readonly SysCollegeBLL _collegeBLL = new SysCollegeBLL();
        private readonly SysUser _currentUser;
        private List<SysCollege> _collegeList = new List<SysCollege>();

        public CollegeManageForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            // 构造函数直接初始化，窗体打开立刻加载数据
            InitDgvStyle();
            LoadCollegeData();
        }

        #region 表格统一样式（原生选中，无跳行BUG）
        private void InitDgvStyle()
        {
            dgvCollege.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCollege.MultiSelect = false;
            dgvCollege.ReadOnly = true;
            dgvCollege.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvCollege.AllowUserToAddRows = false;

            dgvCollege.RowHeadersVisible = false;
            dgvCollege.BackgroundColor = SystemColors.Control;
            dgvCollege.ScrollBars = ScrollBars.Both;

            DataGridViewCellStyle noWrapStyle = new DataGridViewCellStyle();
            noWrapStyle.WrapMode = DataGridViewTriState.False;
            dgvCollege.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvCollege.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        }
        #endregion

        #region 窗口缩放自适应列宽
        private void CollegeManageForm_Resize(object sender, EventArgs e)
        {
            // 缩放时不再做全量列宽重算，避免学院管理页卡顿。
        }

        private void AutoAdjustDataGridViewWidth()
        {
            AppTheme.ApplyBalancedColumnMode(dgvCollege);
        }
        #endregion

        private void CollegeManageForm_Load(object sender, EventArgs e)
        {
            // 冗余加载防护
            imageList1.Images.Add("add", Properties.Resources.add);
            imageList1.Images.Add("edit", Properties.Resources.edit);
            imageList1.Images.Add("ic_delete", Properties.Resources.ic_delete);
        }

        private void LoadCollegeData()
        {
            try
            {
                _collegeList = _collegeBLL.GetAllColleges();
                dgvCollege.DataSource = null;
                dgvCollege.DataSource = _collegeList;

                // 全部列统一汉化（新增前两列，原有代码保留）
                if (dgvCollege.Columns["CollegeID"] != null)
                    dgvCollege.Columns["CollegeID"].HeaderText = "学院ID";

                if (dgvCollege.Columns["CollegeName"] != null)
                    dgvCollege.Columns["CollegeName"].HeaderText = "学院名称";

                if (dgvCollege.Columns["CollegeCode"] != null)
                    dgvCollege.Columns["CollegeCode"].HeaderText = "学院代码";

                if (dgvCollege.Columns["ContactPhone"] != null)
                    dgvCollege.Columns["ContactPhone"].HeaderText = "联系电话";

                AutoAdjustDataGridViewWidth();

                // 默认选中第一行
                if (dgvCollege.Rows.Count > 0)
                {
                    dgvCollege.Rows[0].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载学院失败：" + ex.Message);
            }
        }
        // ==========================================================================

        // 新增
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string collegeID = txtCollegeID.Text.Trim();
            string collegeName = txtCollegeName.Text.Trim();
            string collegeCode = txtCollegeCode.Text.Trim();

            if (string.IsNullOrEmpty(collegeID) || string.IsNullOrEmpty(collegeName) || string.IsNullOrEmpty(collegeCode))
            {
                MessageBox.Show("学院ID、名称、代码不能为空！");
                return;
            }

            try
            {
                SysCollege college = new SysCollege
                {
                    CollegeID = collegeID,
                    CollegeName = collegeName,
                    CollegeCode = collegeCode,
                    ContactPhone = txtContactPhone?.Text.Trim()
                };

                _collegeBLL.AddCollege(college, _currentUser);
                MessageBox.Show("新增成功！");
                LoadCollegeData();
                txtCollegeID.Clear();
                txtCollegeName.Clear();
                txtCollegeCode.Clear();
                if (txtContactPhone != null) txtContactPhone.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失败：" + ex.Message);
            }
        }

        // 编辑
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCollege.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选中要编辑的学院！");
                return;
            }

            string collegeCode = txtCollegeCode.Text.Trim();
            if (string.IsNullOrEmpty(collegeCode))
            {
                MessageBox.Show("学院代码不能为空！");
                return;
            }

            SysCollege college = dgvCollege.SelectedRows[0].DataBoundItem as SysCollege;
            try
            {
                college.CollegeName = txtCollegeName.Text.Trim();
                college.CollegeCode = collegeCode;
                if (txtContactPhone != null)
                    college.ContactPhone = txtContactPhone.Text.Trim();

                _collegeBLL.UpdateCollege(college, _currentUser);
                MessageBox.Show("编辑成功！");
                LoadCollegeData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("编辑失败：" + ex.Message);
            }
        }

        // 删除
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCollege.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选中要删除的学院！");
                return;
            }

            SysCollege college = dgvCollege.SelectedRows[0].DataBoundItem as SysCollege;
            if (MessageBox.Show("确定删除？", "提示", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                _collegeBLL.DeleteCollege(college.CollegeID, _currentUser);
                MessageBox.Show("删除成功！");
                LoadCollegeData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败：" + ex.Message);
            }
        }

        // 双击填充
        private void dgvCollege_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SysCollege college = dgvCollege.Rows[e.RowIndex].DataBoundItem as SysCollege;
            txtCollegeID.Text = college.CollegeID;
            txtCollegeName.Text = college.CollegeName;
            txtCollegeCode.Text = college.CollegeCode;
            if (txtContactPhone != null)
                txtContactPhone.Text = college.ContactPhone ?? "";
        }
    }
}
