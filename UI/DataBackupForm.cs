using System;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;
using GraduateEmploymentManagementSystem.DAL;
using GraduateEmploymentManagementSystem.Model;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class DataBackupForm : ThemedForm
    {
        private readonly SysOperationLogBLL _logBLL = new SysOperationLogBLL();
        private readonly SysUser _currentUser;
        private string _backupPath = string.Empty;

        public DataBackupForm(SysUser currentUser)
        {
            InitializeComponent();
            if (currentUser == null || currentUser.Role != "Admin")
                throw new InvalidOperationException("当前用户无权执行数据库备份！");
            _currentUser = currentUser;
            lblBackupStatus.Text = "未开始备份";
            lblTips.Text = $"当前备份数据库：{DBHelper.DatabaseName}，请选择 SQL Server 服务可写的本机目录。";
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
            ValidateBackupContext();
        }

        private void btnSelectPath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog
            {
                Description = "请选择 SQL Server 服务可访问的本机备份文件夹（如 D:\\Backup）"
            })
            {
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = $"{DBHelper.DatabaseName}_Backup_{DateTime.Now:yyyyMMddHHmmss}.bak";
                    _backupPath = Path.Combine(folderDialog.SelectedPath, fileName);
                    txtBackupPath.Text = _backupPath;
                    lblBackupStatus.Text = "路径已就绪";
                }
            }
        }

        private async void btnBackup_Click(object sender, EventArgs e)
        {
            if (!HasValidBackupContext())
            {
                MessageBox.Show("当前登录用户或数据库连接配置无效，暂时无法执行备份。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(_backupPath))
            {
                MessageBox.Show("请先选择 SQL Server 可访问的备份路径！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnBackup.Enabled = false;
            btnSelectPath.Enabled = false;
            progressBar1.Value = 20;
            lblBackupStatus.Text = "备份中...";

            try
            {
                bool result = await Task.Run(() => BackupDatabase());
                progressBar1.Value = result ? 100 : 0;

                if (!result)
                {
                    lblBackupStatus.Text = "备份失败";
                    MessageBox.Show("备份失败，请检查 SQL Server 服务对该目录的访问权限以及数据库连接配置。", "失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    WriteBackupLog("数据备份", $"备份失败：{_backupPath}");
                    return;
                }

                if (!File.Exists(_backupPath))
                {
                    lblBackupStatus.Text = "备份已执行，但文件未校验通过";
                    MessageBox.Show("备份命令已执行，但未能在目标目录确认到 .bak 文件。请确认该目录是否为 SQL Server 服务端本机路径。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    WriteBackupLog("数据备份", $"备份执行后未找到文件：{_backupPath}");
                    return;
                }

                lblBackupStatus.Text = "备份成功";
                MessageBox.Show($"数据库备份成功。\n文件路径：{_backupPath}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                WriteBackupLog("数据备份", $"备份成功：{_backupPath}");
            }
            catch (Exception ex)
            {
                progressBar1.Value = 0;
                lblBackupStatus.Text = "备份异常";
                MessageBox.Show($"备份异常：{ex.Message}", "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                WriteBackupLog("数据备份", $"备份异常：{ex.Message}");
            }
            finally
            {
                ValidateBackupContext();
            }
        }

        private bool BackupDatabase()
        {
            string backupSql = $"BACKUP DATABASE [{DBHelper.DatabaseName}] TO DISK = @Path WITH INIT, COMPRESSION";

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(backupSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Path", _backupPath);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        private bool HasValidBackupContext()
        {
            return _currentUser != null
                && !string.IsNullOrWhiteSpace(_currentUser.UserID)
                && !string.IsNullOrWhiteSpace(DBHelper.ConnectionString)
                && !string.IsNullOrWhiteSpace(DBHelper.DatabaseName);
        }

        private void ValidateBackupContext()
        {
            bool isValid = HasValidBackupContext();
            btnBackup.Enabled = isValid;
            btnSelectPath.Enabled = isValid;

            if (!isValid)
            {
                lblBackupStatus.Text = "备份环境未就绪";
                lblTips.Text = "缺少当前用户或数据库连接配置，请先检查登录状态和 App.config。";
            }
        }

        private void WriteBackupLog(string operateType, string content)
        {
            if (_currentUser == null || string.IsNullOrWhiteSpace(_currentUser.UserID))
            {
                return;
            }

            _logBLL.AddLog(_currentUser.UserID, operateType, content, IPHelper.GetLocalIP());
        }
    }
}
