using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using GraduateEmploymentManagementSystem.BLL;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Linq;
using GraduateEmploymentManagementSystem.Common;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class DataExportForm : ThemedForm
    {
        #region 全局变量
        private readonly DataExportBLL _exportBLL = new DataExportBLL();
        private readonly GraduateEmploymentManagementSystem.Model.SysUser _currentUser;
        private Label _emptyLabel;
        private DataTable _originalDataTable;
        private int _pageIndex = 1;
        private int _pageSize = 10;
        private int _totalCount = 0;
        private int _totalPage = 0;
        #endregion

        public DataExportForm(GraduateEmploymentManagementSystem.Model.SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            InitDgvStyle();
            InitEmptyDataLabel();
            InitPagingControls();
        }

        #region 初始化表格样式（新增：禁止自动换行）
        private void InitDgvStyle()
        {
            dgvData.AutoGenerateColumns = true;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.MultiSelect = false;
            dgvData.ReadOnly = true;
            dgvData.AllowUserToAddRows = false;
            dgvData.RowHeadersVisible = false;
            dgvData.BackgroundColor = SystemColors.Control;
            dgvData.ScrollBars = ScrollBars.Both;

            // 强制关闭所有换行
            DataGridViewCellStyle noWrap = new DataGridViewCellStyle();
            noWrap.WrapMode = DataGridViewTriState.False;
            dgvData.DefaultCellStyle = noWrap;
            dgvData.ColumnHeadersDefaultCellStyle = noWrap;
        }
        #endregion

        #region 窗口缩放实时自适应
        private void DataExportForm_Resize(object sender, EventArgs e)
        {
            // 缩放时不再做全量列宽重算，避免大表格预览卡顿。
        }
        #endregion

        #region 初始化分页控件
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
                Text = "暂无数据，请先预览或调整筛选条件",
                Font = new Font("微软雅黑", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Visible = false
            };
            dgvData.Parent.Controls.Add(_emptyLabel);
            _emptyLabel.BringToFront();
            _emptyLabel.SendToBack();
        }

        private void UpdateEmptyDataLabelVisibility(bool hasData)
        {
            _emptyLabel.Visible = !hasData;
            dgvData.Visible = hasData;
        }
        #endregion

        #region 智能列宽自适应
        private void AutoAdjustDataGridViewWidth()
        {
            AppTheme.ApplyBalancedColumnMode(dgvData);
        }
        #endregion

        #region 分页核心方法：绑定分页数据
        private void BindPagedData()
        {
            if (_originalDataTable == null || _originalDataTable.Rows.Count == 0)
            {
                _totalCount = 0;
                _totalPage = 0;
                _pageIndex = 1;
                dgvData.DataSource = null;
                UpdateEmptyDataLabelVisibility(false);
                UpdatePagingInfo();
                return;
            }

            _totalCount = _originalDataTable.Rows.Count;
            _totalPage = (int)Math.Ceiling(_totalCount * 1.0 / _pageSize);
            if (_pageIndex < 1) _pageIndex = 1;
            if (_pageIndex > _totalPage) _pageIndex = _totalPage;

            var pageRows = _originalDataTable.AsEnumerable()
                .Skip((_pageIndex - 1) * _pageSize)
                .Take(_pageSize)
                .ToArray();

            DataTable pagedDt = _originalDataTable.Clone();
            foreach (DataRow row in pageRows)
            {
                pagedDt.ImportRow(row);
            }

            dgvData.DataSource = pagedDt;
            UpdateEmptyDataLabelVisibility(true);
            AutoAdjustDataGridViewWidth();
            UpdatePagingInfo();
            dgvData.ClearSelection();
        }

        private void UpdatePagingInfo()
        {
            lblPageInfo.Text = $"共 {_totalCount} 条  共 {_totalPage} 页";
            txtPageIndex.Text = _pageIndex.ToString();

            btnFirst.Enabled = _pageIndex != 1;
            btnPrev.Enabled = _pageIndex != 1;
            btnNext.Enabled = _pageIndex != _totalPage && _totalPage > 0;
            btnLast.Enabled = _pageIndex != _totalPage && _totalPage > 0;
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

        #region 预览数据
        private void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {
                string year = txtGradYear.Text.Trim();
                DataTable dt = new DataTable();

                if (rdoGraduate.Checked)
                    dt = _exportBLL.GetGraduateData(_currentUser, year);
                else if (rdoEmployment.Checked)
                    dt = _exportBLL.GetEmploymentData(_currentUser, year);

                _originalDataTable = dt ?? new DataTable();
                _pageIndex = 1;
                BindPagedData();

                if (_originalDataTable.Rows.Count == 0)
                    MessageBox.Show("未查询到符合条件的数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"数据加载失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Excel导出
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_originalDataTable == null || _originalDataTable.Rows.Count == 0)
            {
                MessageBox.Show("暂无数据可导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvData.DataSource = _originalDataTable;
            AutoAdjustDataGridViewWidth();

            string fileName = rdoGraduate.Checked ? "毕业生信息" : "就业信息";
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Excel文件|*.xlsx",
                Title = "导出数据到Excel",
                FileName = $"{fileName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportToExcel(dgvData, saveDialog.FileName);
                    MessageBox.Show("数据导出成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    BindPagedData();
                }
            }
        }

        private void ExportToExcel(DataGridView dgv, string filePath)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("数据报表");

            IRow headerRow = sheet.CreateRow(0);
            for (int i = 0; i < dgv.Columns.Count; i++)
                headerRow.CreateCell(i).SetCellValue(dgv.Columns[i].HeaderText);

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
                sheet.AutoSizeColumn(i);

            using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                workbook.Write(stream);
        }
        #endregion
    }
}
