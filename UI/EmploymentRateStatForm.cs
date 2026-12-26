using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;
using GraduateEmploymentManagementSystem.Helper;
using GraduateEmploymentManagementSystem.Model;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class EmploymentRateStatForm : ThemedForm
    {
        private readonly SysEmploymentBLL _employmentBLL = new SysEmploymentBLL();
        private readonly SysUser _currentUser;
        private Label _emptyLabel;

        public EmploymentRateStatForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            txtGradYear.Text = DateTime.Now.Year.ToString();
            InitDgvStyle();
            InitEmptyDataLabel();
        }

        #region 窗口缩放实时自适应
        private void EmploymentRateStatForm_Resize(object sender, EventArgs e)
        {
            // 缩放时不再做全量列宽重算，避免统计页卡顿。
        }
        #endregion

        #region 初始化表格样式（禁止文字换行）
        private void InitDgvStyle()
        {
            dgvStatResult.ReadOnly = true;
            dgvStatResult.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStatResult.MultiSelect = false;
            dgvStatResult.AllowUserToAddRows = false;
            dgvStatResult.RowHeadersVisible = false;
            dgvStatResult.BackgroundColor = SystemColors.Control;
            dgvStatResult.ScrollBars = ScrollBars.Both;

            // 强制关闭文字换行
            DataGridViewCellStyle noWrap = new DataGridViewCellStyle();
            noWrap.WrapMode = DataGridViewTriState.False;
            dgvStatResult.DefaultCellStyle = noWrap;
            dgvStatResult.ColumnHeadersDefaultCellStyle = noWrap;
        }
        #endregion

        #region 空数据友好提示
        private void InitEmptyDataLabel()
        {
            _emptyLabel = new Label
            {
                Text = "暂无就业率统计数据，请调整查询条件",
                Font = new Font("微软雅黑", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Visible = false
            };
            dgvStatResult.Parent.Controls.Add(_emptyLabel);
            _emptyLabel.BringToFront();
            _emptyLabel.SendToBack();
        }

        private void UpdateEmptyDataLabelVisibility(bool hasData)
        {
            _emptyLabel.Visible = !hasData;
            dgvStatResult.Visible = hasData;
        }
        #endregion

        #region 智能列宽自适应
        private void AutoAdjustDataGridViewWidth()
        {
            AppTheme.ApplyBalancedColumnMode(dgvStatResult);
        }
        #endregion

        #region 窗体加载自动统计 + 全部列名中文汉化
        private void EmploymentRateStatForm_Load(object sender, EventArgs e)
        {
            dgvStatResult.Columns.Clear();
            dgvStatResult.DataBindingComplete += (s, args) =>
            {
                // ========== 所有列统一汉化 ==========
                if (dgvStatResult.Columns["CollegeName"] != null)
                    dgvStatResult.Columns["CollegeName"].HeaderText = "学院名称";

                if (dgvStatResult.Columns["MajorName"] != null)
                    dgvStatResult.Columns["MajorName"].HeaderText = "专业名称";

                if (dgvStatResult.Columns["TotalGraduate"] != null)
                    dgvStatResult.Columns["TotalGraduate"].HeaderText = "毕业生总人数";

                if (dgvStatResult.Columns["EmployedGraduate"] != null)
                    dgvStatResult.Columns["EmployedGraduate"].HeaderText = "已就业人数";

                // 保留原有就业率1位小数格式 + 汉化列名
                if (dgvStatResult.Columns["EmploymentRate"] != null)
                {
                    dgvStatResult.Columns["EmploymentRate"].HeaderText = "就业率(%)";
                    dgvStatResult.Columns["EmploymentRate"].DefaultCellStyle = new DataGridViewCellStyle { Format = "F1" };
                }

                AutoAdjustDataGridViewWidth();
            };

            AutoStatDefaultData();
        }
        #endregion

        private void AutoStatDefaultData()
        {
            try
            {
                if (!int.TryParse(txtGradYear.Text.Trim(), out int gradYear))
                    throw new Exception("毕业年份必须是数字！");

                var statList = _employmentBLL.StatEmploymentRateByMajor(gradYear) ?? new System.Collections.Generic.List<EmploymentRateStatExt>();
                dgvStatResult.DataSource = statList;

                bool hasData = statList.Count > 0;
                UpdateEmptyDataLabelVisibility(hasData);
                if (hasData)
                {
                    AutoAdjustDataGridViewWidth();
                }

                var totalStat = _employmentBLL.StatTotalEmploymentRate(gradYear);
                if (totalStat == null)
                {
                    lblTotalRate.Text = "总体就业率：暂无统计结果";
                    return;
                }

                var totalRate = totalStat.TotalGraduate == 0 ? 0 : (double)totalStat.EmployedGraduate / totalStat.TotalGraduate * 100;
                lblTotalRate.Text = $"总体就业率：{totalRate:F1}%（就业{totalStat.EmployedGraduate}人/总{totalStat.TotalGraduate}人）";

                if (_currentUser != null && !string.IsNullOrWhiteSpace(_currentUser.UserID))
                {
                    new SysOperationLogBLL().AddLog(
                        _currentUser.UserID, "就业率统计",
                        $"统计{gradYear}届就业率，总体：{totalRate:F1}%",
                        IPHelper.GetLocalIP());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"自动统计失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region 手动统计查询按钮
        private void btnStat_Click(object sender, EventArgs e)
        {
            AutoStatDefaultData();
        }
        #endregion
    }
}
