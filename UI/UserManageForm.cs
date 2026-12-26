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
    public partial class UserManageForm : ThemedForm
    {
        private readonly SysUserBLL _userBLL = new SysUserBLL();
        private readonly SysCollegeBLL _collegeBLL = new SysCollegeBLL();
        private readonly SysUser _currentUser;
        private List<SysUser> _userList = new List<SysUser>();

        public UserManageForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            InitDgvStyle();

            cboNewRole.Items.Clear();
            cboNewRole.Items.AddRange(new string[] { "Admin", "辅导员", "就业中心" });
            cboNewRole.SelectedIndex = 0;

            BindCollegeComboBox();

            imageList1.Images.Add("add_role", Properties.Resources.add_role);
            imageList1.Images.Add("edit", Properties.Resources.edit);
            imageList1.Images.Add("ic_delete", Properties.Resources.ic_delete);
            imageList1.Images.Add("search", Properties.Resources.search);

            LoadUserData();
        }

        #region 表格统一样式
        private void InitDgvStyle()
        {
            dgvUser.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUser.MultiSelect = false;
            dgvUser.ReadOnly = true;
            dgvUser.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvUser.AllowUserToAddRows = false;

            dgvUser.RowHeadersVisible = false;
            dgvUser.BackgroundColor = SystemColors.Control;
            dgvUser.ScrollBars = ScrollBars.Both;

            dgvUser.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvUser.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        }
        #endregion

        #region 窗口缩放自适应列宽
        private void UserManageForm_Resize(object sender, EventArgs e)
        {
            // 缩放时不再做全量列宽重算，避免账号管理页卡顿。
        }

        private void AutoAdjustDataGridViewWidth()
        {
            AppTheme.ApplyBalancedColumnMode(dgvUser);
        }
        #endregion

        #region 表格列全部汉化 + 隐藏密码列
        private void ResetGridColumnConfig()
        {
            if (dgvUser.Columns["Password"] != null)
                dgvUser.Columns["Password"].Visible = false;

            if (dgvUser.Columns["UserID"] != null)
                dgvUser.Columns["UserID"].HeaderText = "用户ID";

            if (dgvUser.Columns["UserName"] != null)
                dgvUser.Columns["UserName"].HeaderText = "用户名";

            if (dgvUser.Columns["Role"] != null)
                dgvUser.Columns["Role"].HeaderText = "用户角色";

            if (dgvUser.Columns["CollegeID"] != null)
                dgvUser.Columns["CollegeID"].HeaderText = "所属学院ID";

            if (dgvUser.Columns["CreateTime"] != null)
            {
                dgvUser.Columns["CreateTime"].HeaderText = "创建时间";
                dgvUser.Columns["CreateTime"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            }

            if (dgvUser.Columns["LastLoginTime"] != null)
            {
                dgvUser.Columns["LastLoginTime"].HeaderText = "最后登录时间";
                dgvUser.Columns["LastLoginTime"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            }

            AutoAdjustDataGridViewWidth();
            if (dgvUser.Rows.Count > 0)
            {
                dgvUser.Rows[0].Selected = true;
            }
        }
        #endregion

        private void BindCollegeComboBox()
        {
            try
            {
                List<SysCollege> collegeList = _collegeBLL.GetAllColleges();
                cboCollege.DataSource = collegeList;
                cboCollege.DisplayMember = "CollegeName";
                cboCollege.ValueMember = "CollegeID";
                cboCollege.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载学院列表失败：" + ex.Message);
            }
        }

        private void cboNewRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectRole = cboNewRole.SelectedItem.ToString();
            if (selectRole == "辅导员")
            {
                cboCollege.Enabled = true;
            }
            else
            {
                cboCollege.Enabled = false;
                cboCollege.SelectedIndex = -1;
            }
        }

        private void UserManageForm_Load(object sender, EventArgs e)
        {
        }

        private void LoadUserData()
        {
            try
            {
                _userList = _userBLL.GetAllUsers(_currentUser);
                dgvUser.DataSource = null;
                dgvUser.DataSource = _userList;
                ResetGridColumnConfig();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载用户失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 点击新增 → 弹出密码弹窗
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. 基础参数校验
                string newUserID = txtNewUserID.Text.Trim();
                string newUserName = txtNewUserName.Text.Trim();
                string newRole = cboNewRole.SelectedItem.ToString();

                if (string.IsNullOrEmpty(newUserID)) throw new Exception("用户账号不能为空！");
                if (string.IsNullOrEmpty(newUserName)) throw new Exception("用户名不能为空！");
                if (_userBLL.IsUserIDExists(newUserID)) throw new Exception("用户账号已存在！");
                if (_userBLL.IsUserNameExists(newUserName)) throw new Exception("用户名已存在！");

                // 2. 弹出密码输入弹窗
                using (PasswordInputForm pwdForm = new PasswordInputForm())
                {
                    if (pwdForm.ShowDialog() != DialogResult.OK)
                    {
                        return; // 取消弹窗，终止新增
                    }

                    string finalPwd = pwdForm.InputPassword;
                    if (string.IsNullOrWhiteSpace(finalPwd) || finalPwd.Length < 8)
                        throw new Exception("请设置至少8位的初始密码！");

                    // 4. 学院校验
                    string collegeID = null;
                    if (newRole == "辅导员")
                    {
                        if (cboCollege.SelectedValue == null)
                            throw new Exception("辅导员账号必须选择所属学院！");
                        collegeID = cboCollege.SelectedValue.ToString();
                    }

                    // 5. 新增用户
                    var newUser = new SysUser
                    {
                        UserID = newUserID,
                        UserName = newUserName,
                        Password = finalPwd,
                        Role = newRole,
                        CollegeID = collegeID,
                        CreateTime = DateTime.Now
                    };

                    bool success = _userBLL.AddUser(newUser, _currentUser);
                    if (success)
                    {
                        MessageBox.Show("新增成功。请通过安全渠道将初始密码告知用户。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUserData();
                        ClearNewInput();
                    }
                    else
                    {
                        MessageBox.Show("新增失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"新增失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUser.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选中要编辑的用户！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SysUser selectedUser = dgvUser.SelectedRows[0].DataBoundItem as SysUser;
            if (selectedUser == null)
            {
                MessageBox.Show("选中的用户无效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string editUserName = txtNewUserName.Text.Trim();
                string editRole = cboNewRole.SelectedItem.ToString();

                if (string.IsNullOrEmpty(editUserName)) throw new Exception("用户名不能为空！");
                if (editUserName != selectedUser.UserName && _userBLL.IsUserNameExists(editUserName))
                {
                    throw new Exception("用户名已存在，请更换！");
                }

                string collegeID = null;
                if (editRole == "辅导员")
                {
                    if (cboCollege.SelectedValue == null)
                        throw new Exception("辅导员账号必须选择所属学院！");
                    collegeID = cboCollege.SelectedValue.ToString();
                }

                selectedUser.UserName = editUserName;
                selectedUser.Role = editRole;
                selectedUser.CollegeID = collegeID;

                bool success = _userBLL.UpdateUser(selectedUser, _currentUser);
                if (success)
                {
                    MessageBox.Show("编辑成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUserData();
                    ClearNewInput();
                }
                else
                {
                    MessageBox.Show("编辑失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("编辑失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUser.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选中要停用的用户！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SysUser selectedUser = dgvUser.SelectedRows[0].DataBoundItem as SysUser;
            if (selectedUser == null)
            {
                MessageBox.Show("选中的用户无效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedUser.UserID == "ADM_001")
            {
                MessageBox.Show("系统管理员账号不可停用！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"确定停用用户「{selectedUser.UserName}」吗？其操作日志会保留。", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool success = _userBLL.DeactivateUser(selectedUser.UserID, _currentUser);

                if (success)
                {
                    MessageBox.Show("用户已停用，历史操作日志已保留。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUserData();
                    ClearNewInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"停用失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchUserName = txtUserName.Text.Trim();

            if (string.IsNullOrEmpty(searchUserName))
            {
                dgvUser.DataSource = _userList;
            }
            else
            {
                var searchResult = _userList.FindAll(u => u.UserName.Contains(searchUserName));
                dgvUser.DataSource = null;
                dgvUser.DataSource = searchResult;

                if (searchResult.Count == 0)
                {
                    MessageBox.Show($"未找到包含「{searchUserName}」的用户名！", "查询提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            ResetGridColumnConfig();
        }

        private void dgvUser_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            SysUser selectedUser = dgvUser.Rows[e.RowIndex].DataBoundItem as SysUser;
            if (selectedUser != null)
            {
                txtNewUserID.Text = selectedUser.UserID;
                txtNewUserID.ReadOnly = true;
                txtNewUserName.Text = selectedUser.UserName;
                cboNewRole.SelectedItem = selectedUser.Role;

                if (!string.IsNullOrEmpty(selectedUser.CollegeID))
                {
                    cboCollege.SelectedValue = selectedUser.CollegeID;
                }
                else
                {
                    cboCollege.SelectedIndex = -1;
                }
            }
        }

        // 清空输入框
        private void ClearNewInput()
        {
            txtNewUserID.Text = "";
            txtNewUserID.ReadOnly = false;
            txtNewUserName.Text = "";
            cboNewRole.SelectedIndex = 0;
            cboCollege.SelectedIndex = -1;
        }
    }
}
