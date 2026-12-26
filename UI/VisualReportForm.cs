using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;
using GraduateEmploymentManagementSystem.Helper;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class VisualReportForm : ThemedForm
    {
        private readonly SysEmploymentBLL _employmentBLL = new SysEmploymentBLL();
        // 固定全量6个就业形式（系统永久统一顺序，无数据也完整展示）
        private readonly string[] _allEmpTypes = { "全职就业", "考研", "考公", "创业", "灵活就业", "待业" };

        public VisualReportForm()
        {
            InitializeComponent();
            txtGradYear.Text = DateTime.Now.Year.ToString();
            // 初始化两个Chart的基础配置（仅在构造函数执行）
            InitChartBaseConfig(chartPie);
            InitChartBaseConfig(chartBar);
        }

        /// <summary>
        /// 统一初始化Chart配置 + 新增自适应停靠，解决窗体缩小显示不全
        /// </summary>
        private void InitChartBaseConfig(Chart chart)
        {
            if (chart.ChartAreas.Count == 0)
                chart.ChartAreas.Add(new ChartArea("ChartArea1"));
            chart.MinimumSize = new System.Drawing.Size(400, 300);
            chart.Visible = true;
            chart.Enabled = true;
            // 核心修复：图表自适应窗体拉伸，随窗体大小自动缩放，永远不会显示不全
            chart.Dock = DockStyle.Fill;
        }

        /// <summary>
        /// 生成报表按钮核心逻辑（唯一入口，原版完全不动）
        /// </summary>
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtGradYear.Text.Trim(), out int gradYear))
                {
                    MessageBox.Show("毕业年份必须是数字！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 根据选中的TabPage，生成对应图表
                if (tabControl1.SelectedTab == tabPage1)
                {
                    GenerateEmploymentPieChart(gradYear, chartPie);
                }
                else if (tabControl1.SelectedTab == tabPage2)
                {
                    GenerateEmpTypeBarChart(gradYear, chartBar);
                }

                // 强制刷新UI，确保图表立即显示
                this.Refresh();
                Application.DoEvents();

                MessageBox.Show($"报表生成成功！\n年份：{gradYear}\n类型：{tabControl1.SelectedTab.Text}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"生成失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 生成就业率饼图（绑定到tabPage1的chartPie）
        /// 【原版100%完全不动，无任何修改】
        /// </summary>
        private void GenerateEmploymentPieChart(int gradYear, Chart targetChart)
        {
            targetChart.Series.Clear();
            targetChart.Titles.Clear();

            var totalStat = _employmentBLL.StatTotalEmploymentRate(gradYear);
            int employed = totalStat.EmployedGraduate;
            int unemployed = totalStat.TotalGraduate - employed;

            targetChart.Titles.Add($"{gradYear}届就业率统计");
            var series = new Series("就业率")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LabelFormat = "{0}人 ({1:P1})",
                ChartArea = "ChartArea1"
            };

            // 处理无数据场景
            if (employed == 0 && unemployed == 0)
                series.Points.AddXY("无数据", 1);
            else
            {
                series.Points.AddXY("已就业", employed);
                series.Points.AddXY("未就业", unemployed);
            }

            targetChart.Series.Add(series);
            targetChart.ChartAreas["ChartArea1"].RecalculateAxesScale();
            targetChart.Refresh();
        }

        /// <summary>
        /// 完整修复：就业形式柱状图（无数据空白+窗体自适应+Y轴拥挤+全分类展示）
        /// 原有待业合并业务逻辑丝毫不改，仅修复显示BUG
        /// </summary>
        private void GenerateEmpTypeBarChart(int gradYear, Chart targetChart)
        {
            targetChart.Series.Clear();
            targetChart.Titles.Clear();

            // 1. 获取基础数据：各就业形式原始统计（含库内录入待业人数）
            var empTypeDist = _employmentBLL.StatEmploymentDistByEmpType(gradYear);
            // 2. 获取本届毕业生总人数
            var totalGradStat = _employmentBLL.StatTotalEmploymentRate(gradYear);
            int totalGraduate = totalGradStat.TotalGraduate;
            // 3. 获取本届所有已录入就业信息的总人数
            int allRecordedCount = _employmentBLL.GetEmpTotalCountByYear(gradYear);
            // 4. 计算【完全未录入就业信息】的毕业生人数
            int unRecordedCount = totalGraduate - allRecordedCount;

            // 数据库数据转字典，方便匹配
            var dataDict = empTypeDist.ToDictionary(k => k.EmpType, v => v.Count);

            targetChart.Titles.Add($"{gradYear}届就业形式分布");
            var chartArea = targetChart.ChartAreas["ChartArea1"];
            chartArea.AxisX.Title = "就业形式";
            chartArea.AxisY.Title = "就业人数";
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisX.LabelStyle.Angle = -30; // 优化倾斜角度，避免文字裁切

            // 修复Y轴拥挤：删除硬编码Interval=1，开启系统自动自适应刻度
            chartArea.AxisY.LabelStyle.Format = "N0";
            chartArea.AxisY.Interval = 0;
            chartArea.AxisY.MajorGrid.Interval = 0;
            chartArea.AxisY.IsStartedFromZero = true;
            // 美化网格线，弱化背景
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;

            var series = new Series("就业人数")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                ChartArea = "ChartArea1",
                IsVisibleInLegend = true,
                LabelFormat = "N0"
            };

            // 核心修复：强制遍历固定6个就业形式！无数据也完整展示所有分类
            // 删除原代码 empTypeDist.Take(8) 截断BUG，永远显示全职/考研/考公/创业/灵活就业/待业
            foreach (string empType in _allEmpTypes)
            {
                // 原版待业合并逻辑100%原样保留
                int currentCount = dataDict.ContainsKey(empType) ? dataDict[empType] : 0;
                if (empType == "待业")
                {
                    currentCount += unRecordedCount;
                }
                series.Points.AddXY(empType, currentCount);
            }

            targetChart.Series.Add(series);
            chartArea.RecalculateAxesScale();
            targetChart.Refresh();
        }
    }
}
