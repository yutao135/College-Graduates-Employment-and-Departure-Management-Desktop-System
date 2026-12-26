using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;
using GraduateEmploymentManagementSystem.Helper;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class EmploymentDistStatForm : ThemedForm
    {
        private readonly SysEmploymentBLL _employmentBLL = new SysEmploymentBLL();
        private readonly SysGraduateBLL _graduateBLL = new SysGraduateBLL();
        private List<EmploymentDistStatExt> _originalData;
        private int _pageIndex = 1;
        private int _pageSize = 10;
        private int _totalCount = 0;
        private int _totalPage = 0;
        private Label _emptyLabel;

        // 窗体端同步万能清洗方法（和DAL完全统一，双端兜底）
        private string CleanString(string str)
        {
            if (string.IsNullOrEmpty(str)) return "";
            return str.Replace("　", "").Replace(" ", "").Replace("\t", "").Replace("\n", "").Trim();
        }

        // 固定6项就业形式顺序（清洗后统一键名，永久不变）
        private readonly List<string> _allEmpTypes = new List<string>
        {
            "全职就业", "考研", "考公", "创业", "灵活就业", "待业"
        };

        public EmploymentDistStatForm()
        {
            InitializeComponent();
            txtGradYear.Text = DateTime.Now.Year.ToString();
            dgvDistResult.AutoGenerateColumns = false;
            dgvDistResult.ReadOnly = true;

            InitDgvStyle();
            InitPagingControls();
            InitEmptyDataLabel();
            this.Load += EmploymentDistStatForm_Load;
        }

        #region 窗口缩放自适应
        private void EmploymentDistStatForm_Resize(object sender, EventArgs e)
        {
            // 缩放时不再做全量列宽重算，避免统计表格卡顿。
        }
        #endregion

        #region 表格样式初始化
        private void InitDgvStyle()
        {
            dgvDistResult.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDistResult.MultiSelect = false;
            dgvDistResult.AllowUserToAddRows = false;
            dgvDistResult.RowHeadersVisible = false;
            dgvDistResult.BackgroundColor = SystemColors.Control;
            dgvDistResult.ScrollBars = ScrollBars.Both;

            DataGridViewCellStyle noWrap = new DataGridViewCellStyle();
            noWrap.WrapMode = DataGridViewTriState.False;
            dgvDistResult.DefaultCellStyle = noWrap;
            dgvDistResult.ColumnHeadersDefaultCellStyle = noWrap;
        }
        #endregion

        #region 窗体默认加载
        private void EmploymentDistStatForm_Load(object sender, EventArgs e)
        {
            AutoQueryDefaultData();
        }

        private void AutoQueryDefaultData()
        {
            try
            {
                if (!int.TryParse(txtGradYear.Text.Trim(), out int gradYear))
                {
                    return;
                }

                var fullData = GetFullEmploymentStat(gradYear);
                InitEmpTypeColumns();
                _originalData = fullData;
                _pageIndex = 1;
                BindPagedData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"自动加载统计失败：{ex.Message}", "错误");
            }
        }
        #endregion

        #region 分页控件初始化
        private void InitPagingControls()
        {
            cboPageSize.Items.AddRange(new object[] { 10, 20, 30, 50 });
            cboPageSize.SelectedIndex = 0;
            _pageSize = 10;

            btnFirst.Click += btnFirst_Click;
            btnPrev.Click += btnPrev_Click;
            btnNext.Click += btnNext_Click;
            btnLast.Click += btnLast_Click;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;
        }
        #endregion

        #region 空数据提示
        private void InitEmptyDataLabel()
        {
            _emptyLabel = new Label
            {
                Text = "暂无统计数据，请调整查询条件",
                Font = new Font("微软雅黑", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Visible = false
            };
            dgvDistResult.Parent.Controls.Add(_emptyLabel);
            _emptyLabel.BringToFront();
            _emptyLabel.SendToBack();
        }

        private void UpdateEmptyDataLabelVisibility(bool hasData)
        {
            _emptyLabel.Visible = !hasData;
            dgvDistResult.Visible = hasData;
        }
        #endregion

        #region 表格列宽自适应
        private void AutoAdjustDataGridViewWidth()
        {
            AppTheme.ApplyBalancedColumnMode(dgvDistResult);
        }
        #endregion

        #region 分页绑定（低版本.NET兼容，无Math.Clamp）
        private void BindPagedData()
        {
            if (_originalData == null || _originalData.Count == 0)
            {
                _totalCount = 0;
                _totalPage = 0;
                _pageIndex = 1;
                dgvDistResult.DataSource = null;
                UpdateEmptyDataLabelVisibility(false);
                UpdatePagingInfo();
                return;
            }

            _totalCount = _originalData.Count;
            _totalPage = (int)Math.Ceiling(_totalCount * 1.0 / _pageSize);

            // 低版本兼容页码限制
            if (_pageIndex < 1) _pageIndex = 1;
            if (_pageIndex > _totalPage) _pageIndex = _totalPage;

            var pagedData = _originalData.Skip((_pageIndex - 1) * _pageSize).Take(_pageSize).ToList();
            dgvDistResult.DataSource = pagedData;
            UpdateEmptyDataLabelVisibility(true);
            AutoAdjustDataGridViewWidth();
            UpdatePagingInfo();
            dgvDistResult.ClearSelection();
        }

        private void UpdatePagingInfo()
        {
            lblPageInfo.Text = $"共 {_totalCount} 条  共 {_totalPage} 页";
            txtPageIndex.Text = _pageIndex.ToString();

            btnFirst.Enabled = _pageIndex > 1;
            btnPrev.Enabled = _pageIndex > 1;
            btnNext.Enabled = _pageIndex < _totalPage;
            btnLast.Enabled = _pageIndex < _totalPage;
        }
        #endregion

        #region 分页按钮事件
        private void btnFirst_Click(object sender, EventArgs e) { _pageIndex = 1; BindPagedData(); }
        private void btnPrev_Click(object sender, EventArgs e) { _pageIndex--; BindPagedData(); }
        private void btnNext_Click(object sender, EventArgs e) { _pageIndex++; BindPagedData(); }
        private void btnLast_Click(object sender, EventArgs e) { _pageIndex = _totalPage; BindPagedData(); }
        private void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            _pageSize = Convert.ToInt32(cboPageSize.Text);
            _pageIndex = 1;
            BindPagedData();
        }
        #endregion

        #region 统计按钮：按就业形式统计
        private void btnStatEmpType_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtGradYear.Text.Trim(), out int gradYear))
                {
                    MessageBox.Show("请输入有效的数字年份！\n例如：2025", "输入提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGradYear.Focus();
                    return;
                }

                var fullData = GetFullEmploymentStat(gradYear);
                InitEmpTypeColumns();
                _originalData = fullData;
                _pageIndex = 1;
                BindPagedData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"统计失败：{ex.Message}\n\n详细错误：{ex.StackTrace}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region 按地区统计：【显示全部省份+0人展示+占比修复+包含待业】
        private void btnStatRegion_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtGradYear.Text.Trim(), out int gradYear))
                {
                    MessageBox.Show("请输入有效的数字年份！\n例如：2025", "输入提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGradYear.Focus();
                    return;
                }

                // 1. 全国34个省级行政区固定列表（保证全部展示）
                List<string> allProvinces = new List<string>
        {
            "北京市","天津市","上海市","重庆市",
            "河北省","山西省","辽宁省","吉林省","黑龙江省",
            "江苏省","浙江省","安徽省","福建省","江西省","山东省",
            "河南省","湖北省","湖南省","广东省","海南省",
            "四川省","贵州省","云南省","陕西省","甘肃省","青海省",
            "内蒙古自治区","广西壮族自治区","西藏自治区","宁夏回族自治区","新疆维吾尔自治区",
            "香港特别行政区","澳门特别行政区","台湾省"
        };

                // 2. 调用专属新方法（仅本窗体用：包含待业+填地址人员）
                var statData = _employmentBLL.StatEmploymentDistByRegion_IncludeUnemployed(gradYear);
                // 转为字典方便匹配
                var dataDict = statData.ToDictionary(x => x.Region, x => x.Count);

                // 3. 补全所有省份（0人也展示）
                List<EmploymentDistStatExt> fullData = new List<EmploymentDistStatExt>();
                foreach (var province in allProvinces)
                {
                    int count = dataDict.ContainsKey(province) ? dataDict[province] : 0;
                    fullData.Add(new EmploymentDistStatExt
                    {
                        Region = province,
                        Count = count,
                        Percentage = 0
                    });
                }

                // 4. 计算总基数（所有填地址的总人数）
                int totalAddressPeople = fullData.Sum(x => x.Count);

                // 5. 计算占比（严格按你的规则：地区人数/总地址人数）
                foreach (var item in fullData)
                {
                    item.Percentage = totalAddressPeople == 0 ? 0 : Math.Round((double)item.Count / totalAddressPeople * 100, 1);
                }

                // 6. 核心排序：有数据降序，0人排最后
                var sortedData = fullData.OrderByDescending(x => x.Count).ThenBy(x => x.Region).ToList();

                // 7. 绑定表格
                InitRegionColumns();
                _originalData = sortedData;
                _pageIndex = 1;
                BindPagedData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"统计失败：{ex.Message}", "错误");
            }
        }
        #endregion

        #region ===================== 原始核心统计逻辑完全不动 ======================
        private List<EmploymentDistStatExt> GetFullEmploymentStat(int gradYear)
        {
            // 1. 获取数据库原生全量数据，DAL端已经完成全量空格清洗
            var dbEmpList = _employmentBLL.StatEmploymentDistByEmpType(gradYear) ?? new List<EmploymentDistStatExt>();
            // Form端二次兜底清洗，转字典
            var dbEmpDict = dbEmpList.ToDictionary(k => CleanString(k.EmpType), v => v.Count);

            // 2. 获取当年毕业生总人数
            int totalGradAll = _graduateBLL.GetTotalByGradYear(gradYear);

            // 兜底：当年无毕业生（2026届），全部置0
            if (totalGradAll == 0)
            {
                List<EmploymentDistStatExt> emptyAll = new List<EmploymentDistStatExt>();
                foreach (string empType in _allEmpTypes)
                {
                    emptyAll.Add(new EmploymentDistStatExt()
                    {
                        EmpType = empType,
                        Count = 0,
                        Percentage = 0.0
                    });
                }
                return emptyAll;
            }

            // 3. 当年已录入就业信息总人数
            int totalEmpHasRecord = _employmentBLL.GetEmpTotalCountByYear(gradYear);

            // 4. 当年未录入就业信息人数
            int noEmpRecordCount = totalGradAll - totalEmpHasRecord;

            // 5. 读取库内原生待业人数
            int dbWaitEmpCount = dbEmpDict.ContainsKey("待业") ? dbEmpDict["待业"] : 0;

            // 6. 业务公式：最终待业 = 库内待业 + 未录入信息人数
            int finalWaitTotal = dbWaitEmpCount + noEmpRecordCount;

            // 7. 组装最终表格数据
            List<EmploymentDistStatExt> resultList = new List<EmploymentDistStatExt>();
            foreach (string empType in _allEmpTypes)
            {
                int currentCount;
                if (empType == "待业")
                {
                    currentCount = finalWaitTotal;
                }
                else
                {
                    currentCount = dbEmpDict.ContainsKey(empType) ? dbEmpDict[empType] : 0;
                }

                // 占比统一公式
                double percentage = Math.Round((double)currentCount / totalGradAll * 100, 1);
                resultList.Add(new EmploymentDistStatExt()
                {
                    EmpType = empType,
                    Count = currentCount,
                    Percentage = percentage
                });
            }
            return resultList;
        }
        #endregion

        #region 表格列初始化（完全原样保留）
        private void InitEmpTypeColumns()
        {
            dgvDistResult.Columns.Clear();
            dgvDistResult.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EmpType",
                HeaderText = "就业形式",
                DataPropertyName = "EmpType",
                Width = 150
            });
            dgvDistResult.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Count",
                HeaderText = "就业人数",
                DataPropertyName = "Count",
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvDistResult.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Percentage",
                HeaderText = "占比(%)",
                DataPropertyName = "Percentage",
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Format = "F1" }
            });
        }

        private void InitRegionColumns()
        {
            dgvDistResult.Columns.Clear();
            dgvDistResult.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Region",
                HeaderText = "地区",
                DataPropertyName = "Region",
                Width = 150
            });
            dgvDistResult.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Count",
                HeaderText = "就业人数",
                DataPropertyName = "Count",
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvDistResult.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Percentage",
                HeaderText = "占比(%)",
                DataPropertyName = "Percentage",
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Format = "F1" }
            });
        }
        #endregion
    }
}
#endregion
