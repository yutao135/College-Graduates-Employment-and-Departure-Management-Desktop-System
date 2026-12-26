using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.Common;
using GraduateEmploymentManagementSystem.Model;
using Sunny.UI;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class MainForm : UIForm
    {
        private readonly Dictionary<string, TabPage> _openPages = new Dictionary<string, TabPage>();
        private readonly DateTime _loginTime = DateTime.Now;
        private bool _isLoggingOut;

        private SysUser CurrentUser { get; }

        public MainForm(SysUser currentUser)
        {
            InitializeComponent();
            CurrentUser = currentUser;
            InitMainForm();
        }

        private void InitMainForm()
        {
            Text = "高校毕业生信息与就业管理系统";
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1200, 720);
            MinimizeBox = true;
            tabWorkspace.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabWorkspace.Padding = new Point(20, 6);
            tabWorkspace.DrawItem += tabWorkspace_DrawItem;
            tabWorkspace.MouseDown += tabWorkspace_MouseDown;

            tslUserInfo.Text = $"当前用户：{CurrentUser.UserName}（{CurrentUser.Role}）";
            tslLoginTime.Text = $"登录时间：{_loginTime:yyyy-MM-dd HH:mm:ss}";
            UpdateClock();

            LoadMenuByRole();
            OpenWelcomePage();
            AppTheme.ApplyToForm(this);
            timerClock.Start();
        }

        private void LoadMenuByRole()
        {
            menuStrip1.Items.Clear();

            switch (CurrentUser.Role)
            {
                case "Admin":
                    AddAdminMenus();
                    break;
                case "辅导员":
                    AddCounselorMenus();
                    break;
                case "就业中心":
                    AddEmploymentCenterMenus();
                    break;
                default:
                    MessageBox.Show("未知角色，无法加载菜单。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
            }

            ToolStripMenuItem systemMenu = CreateTopMenu("系统管理");
            AddSubMenu(systemMenu, "系统首页", (s, e) => OpenWelcomePage());
            AddSubMenu(systemMenu, "退出登录", TsmiExitLogin_Click);
            AddSubMenu(systemMenu, "关闭程序", TsmiCloseProgram_Click);
            menuStrip1.Items.Add(systemMenu);
        }

        private void AddAdminMenus()
        {
            ToolStripMenuItem userMenu = CreateTopMenu("用户管理");
            AddSubMenu(userMenu, "账号管理", (s, e) => OpenPage("UserManage", "账号管理", () => new UserManageForm(CurrentUser)));

            ToolStripMenuItem baseDataMenu = CreateTopMenu("基础数据管理");
            AddSubMenu(baseDataMenu, "学院管理", (s, e) => OpenPage("CollegeManage", "学院管理", () => new CollegeManageForm(CurrentUser)));
            AddSubMenu(baseDataMenu, "专业管理", (s, e) => OpenPage("MajorManage", "专业管理", () => new MajorManageForm(CurrentUser)));

            ToolStripMenuItem maintainMenu = CreateTopMenu("系统维护");
            AddSubMenu(maintainMenu, "数据备份", (s, e) => OpenPage("DataBackup", "数据备份", () => new DataBackupForm(CurrentUser)));
            AddSubMenu(maintainMenu, "操作日志", (s, e) => OpenPage("OperationLog", "操作日志", () => new OperationLogForm(CurrentUser)));

            menuStrip1.Items.AddRange(new ToolStripItem[] { userMenu, baseDataMenu, maintainMenu });
        }

        private void AddCounselorMenus()
        {
            ToolStripMenuItem graduateMenu = CreateTopMenu("毕业生信息管理");
            AddSubMenu(graduateMenu, "信息录入", (s, e) => OpenPage("GraduateInput", "毕业生信息录入", () => new GraduateInputForm(CurrentUser)));
            AddSubMenu(graduateMenu, "批量导入", (s, e) => OpenPage("GraduateBatchImport", "毕业生批量导入", () => new GraduateBatchImportForm(CurrentUser)));
            AddSubMenu(graduateMenu, "信息查询", (s, e) => OpenPage("GraduateQuery", "毕业生信息查询", () => new GraduateQueryForm(CurrentUser)));

            ToolStripMenuItem leaveMenu = CreateTopMenu("离校手续管理");
            AddSubMenu(leaveMenu, "申请审核", (s, e) => OpenPage("LeaveAudit", "离校审核", () => new LeaveAuditForm(CurrentUser)));

            ToolStripMenuItem employmentMenu = CreateTopMenu("就业信息管理");
            AddSubMenu(employmentMenu, "信息录入", (s, e) => OpenPage("EmploymentInput", "就业信息录入", () => new EmploymentInputForm(CurrentUser)));
            AddSubMenu(employmentMenu, "信息更新", (s, e) => OpenPage("EmploymentUpdate", "就业信息更新", () => new EmploymentUpdateForm(CurrentUser)));

            menuStrip1.Items.AddRange(new ToolStripItem[] { graduateMenu, leaveMenu, employmentMenu });
        }

        private void AddEmploymentCenterMenus()
        {
            ToolStripMenuItem statMenu = CreateTopMenu("数据统计分析");
            AddSubMenu(statMenu, "就业率统计", (s, e) => OpenPage("EmploymentRate", "就业率统计", () => new EmploymentRateStatForm(CurrentUser)));
            AddSubMenu(statMenu, "就业分布分析", (s, e) => OpenPage("EmploymentDist", "就业分布分析", () => new EmploymentDistStatForm()));

            ToolStripMenuItem reportMenu = CreateTopMenu("报表生成");
            AddSubMenu(reportMenu, "可视化报表", (s, e) => OpenPage("VisualReport", "可视化报表", () => new VisualReportForm()));
            AddSubMenu(reportMenu, "数据导出", (s, e) => OpenPage("DataExport", "数据导出", () => new DataExportForm(CurrentUser)));

            menuStrip1.Items.AddRange(new ToolStripItem[] { statMenu, reportMenu });
        }

        private ToolStripMenuItem CreateTopMenu(string text)
        {
            return new ToolStripMenuItem
            {
                Text = text,
                Font = AppTheme.HeadingFont
            };
        }

        private void AddSubMenu(ToolStripMenuItem parent, string text, EventHandler clickEvent)
        {
            ToolStripMenuItem item = new ToolStripMenuItem
            {
                Text = text,
                Font = AppTheme.BodyFont
            };
            item.Click += clickEvent;
            parent.DropDownItems.Add(item);
        }

        private void OpenWelcomePage()
        {
            OpenPage("Welcome", "系统首页", () => new WelcomeDashboardForm(CurrentUser), false);
        }

        private void OpenPage(string pageKey, string title, Func<Form> formFactory, bool allowClose = true)
        {
            if (_openPages.TryGetValue(pageKey, out TabPage existingPage))
            {
                tabWorkspace.SelectedTab = existingPage;
                return;
            }

            Form form = formFactory();
            if (form is ThemedForm themedForm)
            {
                themedForm.ShowTitle = false;
                themedForm.Padding = new Padding(0);
            }

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            if (!(form is ThemedForm))
            {
                AppTheme.ApplyToForm(form);
            }

            TabPage page = new TabPage(title)
            {
                Name = pageKey,
                BackColor = AppTheme.SurfaceMutedColor,
                Tag = allowClose
            };
            page.Controls.Add(form);
            form.Show();

            tabWorkspace.TabPages.Add(page);
            tabWorkspace.SelectedTab = page;
            _openPages[pageKey] = page;
        }

        private void CloseTab(TabPage page)
        {
            if (page == null || !_openPages.ContainsKey(page.Name))
            {
                return;
            }

            foreach (Control control in page.Controls)
            {
                control.Dispose();
            }

            _openPages.Remove(page.Name);
            tabWorkspace.TabPages.Remove(page);
            page.Dispose();

            if (tabWorkspace.TabPages.Count == 0)
            {
                OpenWelcomePage();
            }
        }

        private void TsmiExitLogin_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出登录吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            _isLoggingOut = true;
            ShowLoginForm();
            Close();
        }

        private void TsmiCloseProgram_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ShowLoginForm()
        {
            LoginForm loginForm = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
            if (loginForm == null || loginForm.IsDisposed)
            {
                loginForm = new LoginForm();
            }

            loginForm.StartPosition = FormStartPosition.CenterScreen;
            loginForm.Show();
            loginForm.BringToFront();
            loginForm.Activate();
        }

        private void UpdateClock()
        {
            tslCurrentTime.Text = $"当前时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}";
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void tabWorkspace_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage page = tabWorkspace.TabPages[e.Index];
            Rectangle tabRect = tabWorkspace.GetTabRect(e.Index);
            bool selected = e.Index == tabWorkspace.SelectedIndex;
            bool allowClose = page.Tag is bool canClose && canClose;

            using (SolidBrush backgroundBrush = new SolidBrush(selected ? AppTheme.SurfaceColor : Color.FromArgb(230, 236, 248)))
            using (SolidBrush textBrush = new SolidBrush(AppTheme.TextColor))
            using (Pen borderPen = new Pen(AppTheme.BorderColor))
            {
                e.Graphics.FillRectangle(backgroundBrush, tabRect);
                e.Graphics.DrawRectangle(borderPen, tabRect);

                Rectangle textRect = new Rectangle(tabRect.X + 12, tabRect.Y + 8, tabRect.Width - (allowClose ? 28 : 16), tabRect.Height - 8);
                TextRenderer.DrawText(e.Graphics, page.Text, AppTheme.BodyFont, textRect, AppTheme.TextColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                if (allowClose)
                {
                    Rectangle closeRect = GetCloseRect(tabRect);
                    TextRenderer.DrawText(e.Graphics, "x", AppTheme.BodyFont, closeRect, AppTheme.SecondaryTextColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        private void tabWorkspace_MouseDown(object sender, MouseEventArgs e)
        {
            for (int index = 0; index < tabWorkspace.TabPages.Count; index++)
            {
                TabPage page = tabWorkspace.TabPages[index];
                bool allowClose = page.Tag is bool canClose && canClose;
                if (!allowClose)
                {
                    continue;
                }

                Rectangle closeRect = GetCloseRect(tabWorkspace.GetTabRect(index));
                if (closeRect.Contains(e.Location))
                {
                    CloseTab(page);
                    return;
                }
            }
        }

        private Rectangle GetCloseRect(Rectangle tabRect)
        {
            return new Rectangle(tabRect.Right - 20, tabRect.Top + 8, 12, 12);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isLoggingOut)
            {
                return;
            }

            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("确定要关闭程序吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerClock.Stop();

            if (_isLoggingOut)
            {
                return;
            }

            LoginForm loginForm = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
            if (loginForm != null && !loginForm.IsDisposed)
            {
                loginForm.Close();
            }
        }
    }
}
