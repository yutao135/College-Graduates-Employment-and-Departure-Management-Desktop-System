using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Common;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Collections.Generic;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class GraduateBatchImportForm : ThemedForm
    {
        private readonly SysUser _currentUser;
        private readonly SysGraduateBLL _graduateBLL = new SysGraduateBLL();
        private readonly SysMajorBLL _majorBLL = new SysMajorBLL();
        private DataTable _previewData;
        private Label _emptyLabel;

        public GraduateBatchImportForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            InitDgvStyle();
            InitEmptyDataLabel();
        }

        #region 1. 表格基础样式
        private void InitDgvStyle()
        {
            dgvPreview.ReadOnly = true;
            dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPreview.MultiSelect = false;
            dgvPreview.AllowUserToAddRows = false;
            dgvPreview.RowHeadersVisible = false;
            dgvPreview.BackgroundColor = SystemColors.Control;
            dgvPreview.ScrollBars = ScrollBars.Both;

            DataGridViewCellStyle noWrapStyle = new DataGridViewCellStyle();
            noWrapStyle.WrapMode = DataGridViewTriState.False; // 关闭文字换行
            dgvPreview.DefaultCellStyle = noWrapStyle;
            dgvPreview.ColumnHeadersDefaultCellStyle = noWrapStyle; // 表头单独强制关闭换行
        }
        #endregion

        #region 2. 空数据提示（完全保留）
        private void InitEmptyDataLabel()
        {
            _emptyLabel = new Label
            {
                Text = "请选择Excel文件预览毕业生数据",
                Font = new Font("微软雅黑", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Visible = true
            };
            dgvPreview.Parent.Controls.Add(_emptyLabel);
            _emptyLabel.BringToFront();
            _emptyLabel.SendToBack();
        }

        private void UpdateEmptyDataLabelVisibility(bool hasData)
        {
            _emptyLabel.Visible = !hasData;
            dgvPreview.Visible = hasData;
        }
        #endregion

        #region 3. 【核心修复2】智能列宽自适应
        private void AutoAdjustDataGridViewWidth()
        {
            if (dgvPreview.Columns.Count == 0 || _previewData == null) return;
            AppTheme.ApplyBalancedColumnMode(dgvPreview);
        }
        #endregion

        // 选择Excel文件
        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "Excel文件|*.xlsx",
                Title = "选择批量导入文件",
                Multiselect = false
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = openDialog.FileName;
                _previewData = ReadExcel(openDialog.FileName);
                dgvPreview.DataSource = _previewData;

                UpdateEmptyDataLabelVisibility(_previewData != null && _previewData.Rows.Count > 0);
                if (_previewData != null && _previewData.Rows.Count > 0)
                {
                    AutoAdjustDataGridViewWidth(); // 加载数据首次适配
                }

                lblStatus.Text = $"预览：{_previewData.Rows.Count}条数据";
            }
        }

        /// <summary>
        /// Excel读取方法
        /// </summary>
        private DataTable ReadExcel(string filePath)
        {
            var dt = new DataTable();
            try
            {
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    var workbook = new XSSFWorkbook(stream);
                    var sheet = workbook.GetSheetAt(0);

                    var headerRow = sheet.GetRow(0);
                    for (int i = 0; i < headerRow.LastCellNum; i++)
                    {
                        dt.Columns.Add(headerRow.GetCell(i).StringCellValue);
                    }

                    for (int i = 1; i <= sheet.LastRowNum; i++)
                    {
                        var dataRow = sheet.GetRow(i);
                        if (dataRow == null) continue;

                        var row = dt.NewRow();
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            var cell = dataRow.GetCell(j);
                            row[j] = cell == null ? "" : cell.ToString().Trim();
                        }
                        dt.Rows.Add(row);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        // 批量导入方法
        private async void btnImport_Click(object sender, EventArgs e)
        {
            if (_previewData == null || _previewData.Rows.Count == 0)
            {
                MessageBox.Show("暂无数据可导入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnImport.Enabled = false;
            lblStatus.Text = "正在导入...";

            int success = 0, fail = 0;
            var failMsg = new List<string>();

            try
            {
                await System.Threading.Tasks.Task.Run(() =>
                {
                    for (int i = 0; i < _previewData.Rows.Count; i++)
                    {
                        try
                        {
                            var row = _previewData.Rows[i];
                            int year = 0;
                            var graduateID = row["毕业生编号"].ToString().Trim();
                            var name = row["姓名"].ToString().Trim();
                            var gender = row["性别"].ToString().Trim();
                            var nation = row["民族"].ToString().Trim();
                            var nativePlace = row["籍贯"].ToString().Trim();
                            var politicalStatus = row["政治面貌"].ToString().Trim();
                            var idCard = row["身份证号"].ToString().Trim();
                            var phone = row["手机号"].ToString().Trim();
                            var majorID = row["专业ID"].ToString().Trim();
                            var gradYearStr = row["毕业年份"].ToString().Trim();

                            if (string.IsNullOrEmpty(graduateID)) throw new Exception("编号为空");
                            if (string.IsNullOrEmpty(name)) throw new Exception("姓名为空");
                            if (gender != "男" && gender != "女") throw new Exception("性别错误（仅支持男/女）");
                            if (string.IsNullOrEmpty(nation)) throw new Exception("民族为空");
                            if (string.IsNullOrEmpty(nativePlace)) throw new Exception("籍贯为空");
                            if (string.IsNullOrEmpty(politicalStatus)) throw new Exception("政治面貌为空");
                            if (idCard.Length != 18) throw new Exception("身份证号必须18位");
                            if (phone.Length != 11) throw new Exception("手机号必须11位");
                            if (string.IsNullOrEmpty(majorID)) throw new Exception("专业ID为空");

                            string majorCollegeID = _majorBLL.GetCollegeIDByMajorID(majorID);
                            if (majorCollegeID != _currentUser.CollegeID)
                            {
                                throw new Exception($"专业ID[{majorID}]属于[{majorCollegeID}]学院，你仅能导入[{_currentUser.CollegeID}]学院的毕业生");
                            }

                            if (!int.TryParse(gradYearStr, out year)) throw new Exception("毕业年份必须为数字");

                            var graduate = new SysGraduate
                            {
                                GraduateID = graduateID,
                                Name = name,
                                Gender = gender,
                                Nation = nation,
                                NativePlace = nativePlace,
                                PoliticalStatus = politicalStatus,
                                IDCard = idCard,
                                Phone = phone,
                                MajorID = majorID,
                                GradYear = year,
                                GradTime = new DateTime(year, 6, 30)
                            };

                            if (_graduateBLL.AddGraduate(graduate, _currentUser)) success++;
                        }
                        catch (Exception ex)
                        {
                            fail++;
                            failMsg.Add($"第{i + 2}行：{ex.Message}");
                        }
                    }
                });

                var result = $"导入完成：成功{success}条，失败{fail}条\n";
                if (failMsg.Count > 0)
                    result += "失败原因（前5条）：\n" + string.Join("\n", failMsg.Take(5));
                MessageBox.Show(result, "结果", MessageBoxButtons.OK, MessageBoxIcon.Information);

                new SysOperationLogBLL().AddLog(
                    _currentUser.UserID, "批量导入毕业生",
                    $"导入{_previewData.Rows.Count}条，成功{success}条",
                    IPHelper.GetLocalIP());

                lblStatus.Text = $"导入完成：成功{success}条";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导入异常：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "导入失败";
            }
            finally
            {
                btnImport.Enabled = true;
            }
        }
    }
}
