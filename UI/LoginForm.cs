using System;
using System.Drawing;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;
using GraduateEmploymentManagementSystem.Model;
using Sunny.UI;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class LoginForm : UIForm
    {
        public LoginForm()
        {
            InitializeComponent();
            Load += (s, e) => txtUserName.Focus();
            AppTheme.ApplyToForm(this);
            BackColor = Color.FromArgb(235, 242, 255);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = txtUserName.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(userName))
                    throw new Exception("请输入用户名！");
                if (string.IsNullOrEmpty(password))
                    throw new Exception("请输入密码！");

                SysUserBLL userBLL = new SysUserBLL();
                SysUser currentUser = userBLL.Login(userName, password);
                if (currentUser == null)
                    throw new Exception("用户名或密码错误！");

                MainForm mainForm = new MainForm(currentUser);
                mainForm.Show();
                Hide();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void LoginForm_Activated(object sender, EventArgs e)
        {
            txtUserName.Focus();
        }
    }
}
