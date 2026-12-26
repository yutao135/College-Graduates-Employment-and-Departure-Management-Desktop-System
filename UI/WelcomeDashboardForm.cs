using System;
using System.Drawing;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.Common;
using GraduateEmploymentManagementSystem.Model;

namespace GraduateEmploymentManagementSystem.UI
{
    public class WelcomeDashboardForm : Form
    {
        public WelcomeDashboardForm(SysUser currentUser)
        {
            Text = "欢迎页";
            FormBorderStyle = FormBorderStyle.None;
            BackColor = AppTheme.SurfaceMutedColor;
            BuildLayout(currentUser);
        }

        private void BuildLayout(SysUser currentUser)
        {
            Panel heroPanel = CreateCardPanel();
            heroPanel.Dock = DockStyle.Top;
            heroPanel.Height = 180;

            Label titleLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Microsoft YaHei UI", 22F, FontStyle.Bold),
                ForeColor = AppTheme.TextColor,
                Text = "高校毕业生就业与离校信息管理系统",
                Location = new Point(32, 28)
            };

            Label subtitleLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Regular),
                ForeColor = AppTheme.SecondaryTextColor,
                Text = $"欢迎回来，{currentUser.UserName}（{currentUser.Role}）",
                Location = new Point(36, 76)
            };

            Label tipsLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular),
                ForeColor = AppTheme.SecondaryTextColor,
                Text = "系统已切换为多标签页工作台，点击上方菜单即可在当前窗口中打开业务页面。",
                Location = new Point(36, 112)
            };

            heroPanel.Controls.Add(titleLabel);
            heroPanel.Controls.Add(subtitleLabel);
            heroPanel.Controls.Add(tipsLabel);

            FlowLayoutPanel statsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 18, 0, 0),
                BackColor = AppTheme.SurfaceMutedColor,
                AutoScroll = true,
                WrapContents = true
            };

            statsPanel.Controls.Add(CreateInfoCard("当前时间", DateTime.Now.ToString("yyyy-MM-dd HH:mm"), AppTheme.PrimaryColor));
            statsPanel.Controls.Add(CreateInfoCard("登录角色", currentUser.Role, AppTheme.AccentColor));
            statsPanel.Controls.Add(CreateInfoCard("工作模式", "多标签页工作台", Color.FromArgb(245, 158, 11)));
            statsPanel.Controls.Add(CreateInfoCard("界面状态", "已启用统一主题", Color.FromArgb(99, 102, 241)));

            Controls.Add(statsPanel);
            Controls.Add(heroPanel);
        }

        private Panel CreateInfoCard(string title, string value, Color barColor)
        {
            Panel card = CreateCardPanel();
            card.Width = 250;
            card.Height = 130;
            card.Margin = new Padding(0, 0, 18, 18);

            Panel colorBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = barColor
            };

            Label titleLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                ForeColor = AppTheme.SecondaryTextColor,
                Text = title,
                Location = new Point(18, 24)
            };

            Label valueLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = AppTheme.TextColor,
                Text = value,
                Location = new Point(18, 56)
            };

            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
            card.Controls.Add(colorBar);
            return card;
        }

        private Panel CreateCardPanel()
        {
            return new Panel
            {
                BackColor = AppTheme.SurfaceColor,
                Padding = new Padding(0),
                Margin = new Padding(24),
                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }
}
