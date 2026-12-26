using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class GraduateQueryForm : ThemedForm
    {
        private readonly SysUser _currentUser;
        private readonly SysGraduateBLL _graduateBLL = new SysGraduateBLL();
        private readonly SysMajorBLL _majorBLL = new SysMajorBLL();
        private SysGraduate _selectedGraduate;

        #region 分页全局变量（与其他窗体命名完全一致）
        private DataTable _originalDataTable;  // 原始全量数据
        private int _pageIndex = 1;           // 当前页码
        private int _pageSize = 10;           // 每页条数
        private int _totalCount = 0;          // 总记录数
        private int _totalPage = 0;           // 总页数
        private Label _emptyLabel;            // 空数据提示
        #endregion

        public GraduateQueryForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            // 初始化核心功能
            InitDgvStyle();        // 表格统一样式
            InitEmptyDataLabel();  // 空数据提示
            InitPagingControls();  // 分页控件初始化
        }

        #region 1. 表格样式初始化（禁止换行+统一风格）
        private void InitDgvStyle()
        {
            dgvGraduate.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGraduate.MultiSelect = false;
            dgvGraduate.ReadOnly = true;
            dgvGraduate.AllowUserToAddRows = false;
            dgvGraduate.RowHeadersVisible = false;
            dgvGraduate.BackgroundColor = SystemColors.Control;
            dgvGraduate.ScrollBars = ScrollBars.Both;
            dgvGraduate.AutoGenerateColumns = false;

            // 强制关闭自动换行（表头/内容永不换行）
            DataGridViewCellStyle noWrapStyle = new DataGridViewCellStyle();
            noWrapStyle.WrapMode = DataGridViewTriState.False;
            dgvGraduate.DefaultCellStyle = noWrapStyle;
            dgvGraduate.ColumnHeadersDefaultCellStyle = noWrapStyle;
        }
        #endregion

        #region 2. 窗口缩放实时自适应列宽
        private void GraduateQueryForm_Resize(object sender, EventArgs e)
        {
            // 缩放时不再执行全量列宽重算，避免大数据页面卡顿。
        }
        #endregion

        #region 3. 智能列宽自适应
        private void AutoAdjustDataGridViewWidth()
        {
            AppTheme.ApplyBalancedColumnMode(dgvGraduate);
        }
        #endregion

        #region 4. 空数据友好提示
        private void InitEmptyDataLabel()
        {
            _emptyLabel = new Label
            {
                Text = "暂无毕业生数据，请调整筛选条件",
                Font = new Font("微软雅黑", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Visible = false
            };
            dgvGraduate.Parent.Controls.Add(_emptyLabel);
            _emptyLabel.BringToFront();
            _emptyLabel.SendToBack();
        }

        private void UpdateEmptyDataLabelVisibility(bool hasData)
        {
            _emptyLabel.Visible = !hasData;
            dgvGraduate.Visible = hasData;
        }
        #endregion

        #region 5. 分页控件初始化（与其他窗体完全一致）
        private void InitPagingControls()
        {
            cboPageSize.Items.AddRange(new object[] { 10, 20, 30, 50 });
            cboPageSize.SelectedIndex = 0;
            _pageSize = 10;

            // 绑定分页按钮事件
            btnFirst.Click += btnFirst_Click;
            btnPrev.Click += btnPrev_Click;
            btnNext.Click += btnNext_Click;
            btnLast.Click += btnLast_Click;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;
        }
        #endregion

        #region 6. 分页核心方法
        /// <summary>
        /// 绑定分页数据
        /// </summary>
        private void BindPagedData()
        {
            if (_originalDataTable == null || _originalDataTable.Rows.Count == 0)
            {
                _totalCount = 0;
                _totalPage = 0;
                _pageIndex = 1;
                dgvGraduate.DataSource = null;
                UpdateEmptyDataLabelVisibility(false);
                UpdatePagingInfo();
                return;
            }

            // 计算分页参数
            _totalCount = _originalDataTable.Rows.Count;
            _totalPage = (int)Math.Ceiling(_totalCount * 1.0 / _pageSize);
            // 页码边界校验
            if (_pageIndex < 1) _pageIndex = 1;
            if (_pageIndex > _totalPage) _pageIndex = _totalPage;

            // 截取当前页数据
            var pageRows = _originalDataTable.AsEnumerable()
                .Skip((_pageIndex - 1) * _pageSize)
                .Take(_pageSize)
                .ToArray();

            DataTable pagedDt = _originalDataTable.Clone();
            foreach (DataRow row in pageRows)
            {
                pagedDt.ImportRow(row);
            }

            // 绑定数据
            dgvGraduate.DataSource = pagedDt;
            UpdateEmptyDataLabelVisibility(true);
            AutoAdjustDataGridViewWidth();
            UpdatePagingInfo();
            dgvGraduate.ClearSelection();
        }

        /// <summary>
        /// 更新分页状态信息
        /// </summary>
        private void UpdatePagingInfo()
        {
            lblPageInfo.Text = $"共 {_totalCount} 条  共 {_totalPage} 页";
            txtPageIndex.Text = _pageIndex.ToString();

            // 按钮禁用逻辑
            btnFirst.Enabled = _pageIndex != 1;
            btnPrev.Enabled = _pageIndex != 1;
            btnNext.Enabled = _pageIndex != _totalPage && _totalPage > 0;
            btnLast.Enabled = _pageIndex != _totalPage && _totalPage > 0;
        }
        #endregion

        #region 7. 分页按钮事件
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

        #region 8. 原有业务逻辑（完全保留，仅改造数据加载）
        private void GraduateQueryForm_Load(object sender, EventArgs e)
        {
            BindMajorComboBox();
            InitDgvColumns();
            LoadGraduateList();
        }

        private void BindMajorComboBox()
        {
            try
            {
                if (_currentUser == null || string.IsNullOrWhiteSpace(_currentUser.CollegeID))
                {
                    BindEmptyMajorComboBox();
                    return;
                }

                var majorList = _majorBLL.GetMajorByCollegeID(_currentUser);
                var allMajors = new System.Collections.Generic.List<SysMajor>(majorList)
                {
                    new SysMajor { MajorID = "", MajorName = "全部" }
                };
                cboMajor.DataSource = allMajors;
                cboMajor.DisplayMember = "MajorName";
                cboMajor.ValueMember = "MajorID";
                cboMajor.SelectedValue = "";
            }
            catch (Exception ex)
            {
                BindEmptyMajorComboBox();
                MessageBox.Show($"绑定专业失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitDgvColumns()
        {
            dgvGraduate.Columns.Clear();
            dgvGraduate.AutoGenerateColumns = false;

            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GraduateID",
                HeaderText = "毕业生编号",
                DataPropertyName = "GraduateID"
            });
            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "姓名",
                DataPropertyName = "Name"
            });
            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Gender",
                HeaderText = "性别",
                DataPropertyName = "Gender"
            });
            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nation",
                HeaderText = "民族",
                DataPropertyName = "Nation"
            });
            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NativePlace",
                HeaderText = "籍贯",
                DataPropertyName = "NativePlace"
            });
            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IDCard",
                HeaderText = "身份证号",
                DataPropertyName = "IDCard"
            });
            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GradTime",
                HeaderText = "毕业时间",
                DataPropertyName = "GradTime",
                DefaultCellStyle = { Format = "yyyy-MM-dd" }
            });
            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PoliticalStatus",
                HeaderText = "政治面貌",
                DataPropertyName = "PoliticalStatus"
            });
            dgvGraduate.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MajorName",
                HeaderText = "专业名称",
                DataPropertyName = "MajorName"
            });
        }

        /// <summary>
        /// 改造：加载数据并支持分页
        /// </summary>
        private void LoadGraduateList()
        {
            try
            {
                if (_currentUser == null || string.IsNullOrWhiteSpace(_currentUser.CollegeID))
                {
                    _originalDataTable = new DataTable();
                    _pageIndex = 1;
                    BindPagedData();
                    return;
                }

                string name = txtName.Text.Trim();
                string majorID = cboMajor.SelectedValue?.ToString();
                if (string.IsNullOrWhiteSpace(majorID))
                {
                    majorID = null;
                }
                int? gradYear = null;

                if (!string.IsNullOrEmpty(txtGradYear.Text.Trim()) && int.TryParse(txtGradYear.Text.Trim(), out int year))
                {
                    gradYear = year;
                }

                // 获取数据并转为DataTable（适配分页）
                var graduateList = _graduateBLL.QueryGraduateByCollege(
                    _currentUser, name, majorID, gradYear);

                // 转换为DataTable
                _originalDataTable = new DataTable();
                _originalDataTable = graduateList != null && graduateList.Count > 0
                    ? ToDataTable(graduateList)
                    : new DataTable();

                // 重置页码并绑定分页数据
                _pageIndex = 1;
                BindPagedData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// List转DataTable（分页适配工具方法）
        /// </summary>
        private DataTable ToDataTable<T>(System.Collections.Generic.List<T> list)
        {
            DataTable dt = new DataTable();
            var properties = typeof(T).GetProperties();
            foreach (var prop in properties)
            {
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }
            foreach (var item in list)
            {
                DataRow row = dt.NewRow();
                foreach (var prop in properties)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }
            return dt;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadGraduateList();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            if (cboMajor.DataSource != null)
            {
                cboMajor.SelectedValue = "";
            }
            else
            {
                cboMajor.SelectedIndex = -1;
            }
            txtGradYear.Clear();
            LoadGraduateList();
        }

        private void BindEmptyMajorComboBox()
        {
            cboMajor.DataSource = null;
            cboMajor.Items.Clear();
            cboMajor.Items.Add("全部");
            cboMajor.SelectedIndex = 0;
        }

        private void dgvGraduate_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvGraduate.Rows[e.RowIndex].Cells["GraduateID"].Value == null)
                return;

            try
            {
                dgvGraduate.Rows[e.RowIndex].Selected = true;
                _selectedGraduate = GetSelectedGraduate();

                if (_selectedGraduate == null || string.IsNullOrEmpty(_selectedGraduate.GraduateID))
                {
                    MessageBox.Show("未选中有效毕业生！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"选定毕业生失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public SysGraduate GetSelectedGraduate()
        {
            if (_selectedGraduate != null) return _selectedGraduate;

            if (dgvGraduate.SelectedRows.Count == 0) return null;

            var row = dgvGraduate.SelectedRows[0];

            DateTime gradTime = DateTime.MinValue;
            if (row.Cells["GradTime"].Value != null)
            {
                DateTime.TryParse(row.Cells["GradTime"].Value.ToString(), out gradTime);
            }

            return new SysGraduate
            {
                GraduateID = row.Cells["GraduateID"].Value?.ToString() ?? "",
                Name = row.Cells["Name"].Value?.ToString() ?? "",
                Gender = row.Cells["Gender"].Value?.ToString() ?? "",
                Nation = row.Cells["Nation"].Value?.ToString() ?? "",
                NativePlace = row.Cells["NativePlace"].Value?.ToString() ?? "",
                IDCard = row.Cells["IDCard"].Value?.ToString() ?? "",
                GradTime = gradTime,
                PoliticalStatus = row.Cells["PoliticalStatus"].Value?.ToString() ?? "",
                MajorName = row.Cells["MajorName"].Value?.ToString() ?? ""
            };
        }
        #endregion
    }
}
