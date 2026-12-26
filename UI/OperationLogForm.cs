using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.BLL;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using GraduateEmploymentManagementSystem.Common;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class OperationLogForm : ThemedForm
    {
        private readonly SysOperationLogBLL _logBLL = new SysOperationLogBLL();
        private readonly SysUser _currentUser;

        #region 分页全局变量
        private DataTable _originalDataTable;  // 原始全量日志数据
        private int _pageIndex = 1;           // 当前页码
        private int _pageSize = 10;           // 每页显示条数
        private int _totalCount = 0;          // 总记录数
        private int _totalPage = 0;           // 总页数
        private Label _emptyLabel;            // 空数据友好提示
        #endregion

        public OperationLogForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            // 初始化核心功能
            InitDgvStyle();        // 表格统一样式（禁止换行+滚动条）
            InitEmptyDataLabel();  // 空数据提示
            InitPagingControls();  // 分页控件初始化
        }

        #region 1. 表格样式初始化
        private void InitDgvStyle()
        {
            dgvLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLog.MultiSelect = false;
            dgvLog.ReadOnly = true;
            dgvLog.AllowUserToAddRows = false;
            dgvLog.RowHeadersVisible = false;
            dgvLog.BackgroundColor = SystemColors.Control;
            dgvLog.ScrollBars = ScrollBars.Both;  // 双向滚动条
            dgvLog.AutoGenerateColumns = false;

            // 强制关闭所有文字换行（表头+内容永远单行）
            DataGridViewCellStyle noWrapStyle = new DataGridViewCellStyle();
            noWrapStyle.WrapMode = DataGridViewTriState.False;
            dgvLog.DefaultCellStyle = noWrapStyle;
            dgvLog.ColumnHeadersDefaultCellStyle = noWrapStyle;
        }
        #endregion

        #region 2. 窗口缩放实时自适应列宽
        private void OperationLogForm_Resize(object sender, EventArgs e)
        {
            // 缩放时不再做全量列宽重算，避免日志页卡顿。
        }
        #endregion

        #region 3. 智能列宽自适应（宽填充/窄滚动）
        private void AutoAdjustDataGridViewWidth()
        {
            AppTheme.ApplyBalancedColumnMode(dgvLog);
        }
        #endregion

        #region 4. 空数据友好提示（替代原有弹窗）
        private void InitEmptyDataLabel()
        {
            _emptyLabel = new Label
            {
                Text = "当前筛选条件下暂无操作日志",
                Font = new Font("微软雅黑", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Visible = false
            };
            dgvLog.Parent.Controls.Add(_emptyLabel);
            _emptyLabel.BringToFront();
            _emptyLabel.SendToBack();
        }

        private void UpdateEmptyDataLabelVisibility(bool hasData)
        {
            _emptyLabel.Visible = !hasData;
            dgvLog.Visible = hasData;
        }
        #endregion

        #region 5. 分页控件初始化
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
                dgvLog.DataSource = null;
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

            // 绑定数据到表格
            dgvLog.DataSource = pagedDt;
            UpdateEmptyDataLabelVisibility(true);
            AutoAdjustDataGridViewWidth();
            UpdatePagingInfo();
            dgvLog.ClearSelection();
        }

        /// <summary>
        /// 更新分页状态（总条数/总页数+按钮禁用）
        /// </summary>
        private void UpdatePagingInfo()
        {
            lblPageInfo.Text = $"共 {_totalCount} 条  共 {_totalPage} 页";
            txtPageIndex.Text = _pageIndex.ToString();

            // 按钮智能禁用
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
            _pageIndex = 1; BindPagedData();
        }
        #endregion

        #region 8. 原有业务逻辑
        private void OperationLogForm_Load(object sender, EventArgs e)
        {
            DateTime currentTime = DateTime.Now;
            dtpStart.Value = currentTime.AddDays(-7);
            dtpEnd.Value = currentTime;

            InitDgvColumns();
            LoadLogList();
        }

        private void InitDgvColumns()
        {
            dgvLog.Columns.Clear();
            dgvLog.AutoGenerateColumns = false;

            dgvLog.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LogID",
                HeaderText = "日志ID",
                DataPropertyName = "LogID",
                Width = 90,
                ReadOnly = true
            });

            dgvLog.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UserName",
                HeaderText = "操作人",
                DataPropertyName = "UserName",
                Width = 120,
                ReadOnly = true
            });

            dgvLog.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OperateTime",
                HeaderText = "操作时间",
                DataPropertyName = "OperateTime",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" },
                Width = 180,
                ReadOnly = true
            });

            dgvLog.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OperateType",
                HeaderText = "操作类型",
                DataPropertyName = "OperateType",
                Width = 130,
                ReadOnly = true
            });

            dgvLog.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OperateContent",
                HeaderText = "操作内容",
                DataPropertyName = "OperateContent",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            });
        }

        /// <summary>
        /// 改造：加载数据并支持分页
        /// </summary>
        private void LoadLogList()
        {
            try
            {
                DateTime start = dtpStart.Value;
                DateTime end = dtpEnd.Value.Date.AddDays(1).AddTicks(-1);
                string operatorName = txtOperator.Text.Trim();

                // 获取原始日志数据
                List<SysOperationLogExt> logList = _logBLL.QueryLog(start, end, operatorName, _currentUser);
                // 转换为DataTable适配分页
                _originalDataTable = ListToDataTable(logList);

                // 重置页码并绑定分页数据
                _pageIndex = 1;
                BindPagedData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载日志失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// List转DataTable（分页适配工具方法）
        /// </summary>
        private DataTable ListToDataTable<T>(List<T> list)
        {
            DataTable dt = new DataTable();
            if (list == null || list.Count == 0) return dt;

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
            LoadLogList();
        }

        /// <summary>
        /// 导出Excel
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_originalDataTable == null || _originalDataTable.Rows.Count == 0)
            {
                MessageBox.Show("暂无日志数据可导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 临时绑定全量数据用于导出
            dgvLog.DataSource = _originalDataTable;
            AutoAdjustDataGridViewWidth();

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Excel文件|*.xlsx",
                Title = "导出操作日志到Excel",
                FileName = $"操作日志_{DateTime.Now:yyyyMMddHHmmss}.xlsx"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportToExcel(dgvLog, saveDialog.FileName);
                    MessageBox.Show("日志导出成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // 导出完成后恢复分页显示
                    BindPagedData();
                }
            }
        }

        private void ExportToExcel(DataGridView dgv, string filePath)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("操作日志");

            IRow headerRow = sheet.CreateRow(0);
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                headerRow.CreateCell(i).SetCellValue(dgv.Columns[i].HeaderText);
            }

            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                if (dgv.Rows[i].IsNewRow) continue;
                IRow dataRow = sheet.CreateRow(i + 1);
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    object cellValue = dgv.Rows[i].Cells[j].Value;
                    dataRow.CreateCell(j).SetCellValue(cellValue?.ToString() ?? "");
                }
            }

            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                sheet.AutoSizeColumn(i);
            }

            using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(stream);
            }
        }
        #endregion
    }
}
