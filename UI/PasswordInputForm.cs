using System.Drawing;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.Common;
using Sunny.UI;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class PasswordInputForm : UIForm
    {
        public string InputPassword { get; private set; }

        public PasswordInputForm()
        {
            InitializeComponent();
            Text = "设置用户密码";
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            AppTheme.ApplyToForm(this);
            BackColor = Color.FromArgb(244, 247, 252);
        }

        private void btnOK_Click(object sender, System.EventArgs e)
        {
            string pwd = txtPassword.Text.Trim();
            string confirmPwd = txtConfirmPwd.Text.Trim();

            if (pwd != confirmPwd)
            {
                MessageBox.Show("两次输入的密码不一致！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            InputPassword = pwd;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
