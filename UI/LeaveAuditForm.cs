using System;
using System.Windows.Forms;
using GraduateEmploymentManagementSystem.BLL;
using GraduateEmploymentManagementSystem.Model;
using GraduateEmploymentManagementSystem.Common;

namespace GraduateEmploymentManagementSystem.UI
{
    public partial class LeaveAuditForm : ThemedForm
    {
        private readonly SysUser _currentUser;
        private readonly SysLeaveProcedureBLL _leaveBLL = new SysLeaveProcedureBLL();
        private string _currentProcedureID = string.Empty;

        public LeaveAuditForm(SysUser currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser ?? throw new Exception("用户信息不能为空！");
            InitTextBoxProperties();
        }

        #region 强制设置文本框属性（保留自动换行）
        private void InitTextBoxProperties()
        {
            txtInfo.Multiline = true;
            txtInfo.WordWrap = true;
            txtInfo.ScrollBars = ScrollBars.Vertical;
            txtInfo.ReadOnly = true;
            txtInfo.Font = new System.Drawing.Font("微软雅黑", 9f);
            txtInfo.Dock = DockStyle.Fill;

            txtRemark.Multiline = true;
            txtRemark.WordWrap = true;
            txtRemark.ScrollBars = ScrollBars.Vertical;
            txtRemark.Font = new System.Drawing.Font("微软雅黑", 9f);
        }
        #endregion

        private void LeaveAuditForm_Load(object sender, EventArgs e)
        {
            try
            {
                InitButtonStyle();
                dgvPending.AutoGenerateColumns = false;
                dgvPending.Columns.Clear();
                InitDgvColumns();
                LoadAuditData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载失败：{ex.Message}", "错误");
            }
        }

        #region 按钮样式初始化
        private void InitButtonStyle()
        {
            SetButtonStyle(btnPass);
            SetButtonStyle(btnReject);
            SetButtonStyle(btnBatchGenerate);
        }

        private void SetButtonStyle(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
            btn.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Bold);
        }
        #endregion

        #region 表格列初始化（完全原有布局）
        private void InitDgvColumns()
        {
            dgvPending.Columns.Clear();

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.Name = "ProcedureID";
            col1.HeaderText = "申请编号";
            col1.DataPropertyName = "ProcedureID";
            col1.FillWeight = 15;
            dgvPending.Columns.Add(col1);

            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.Name = "GraduateID";
            col2.HeaderText = "学号";
            col2.DataPropertyName = "GraduateID";
            col2.FillWeight = 12;
            dgvPending.Columns.Add(col2);

            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.Name = "Name";
            col3.HeaderText = "姓名";
            col3.DataPropertyName = "Name";
            col3.FillWeight = 10;
            dgvPending.Columns.Add(col3);

            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
            col4.Name = "MajorName";
            col4.HeaderText = "专业";
            col4.DataPropertyName = "MajorName";
            col4.FillWeight = 20;
            dgvPending.Columns.Add(col4);

            DataGridViewTextBoxColumn col5 = new DataGridViewTextBoxColumn();
            col5.Name = "ApplyTime";
            col5.HeaderText = "申请时间";
            col5.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            col5.DataPropertyName = "ApplyTime";
            col5.FillWeight = 23;
            dgvPending.Columns.Add(col5);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.Name = "AuditStatus";
            col6.HeaderText = "状态";
            col6.DataPropertyName = "AuditStatus";
            col6.FillWeight = 20;
            dgvPending.Columns.Add(col6);

            dgvPending.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPending.MultiSelect = false;
            dgvPending.ReadOnly = true;
            dgvPending.AllowUserToAddRows = false;
            dgvPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPending.Dock = DockStyle.Fill;
            dgvPending.DefaultCellStyle.Font = new System.Drawing.Font("微软雅黑", 9f);
            dgvPending.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Bold);
        }
        #endregion

        #region 加载全部数据（排序、全状态展示，无报错）
        private void LoadAuditData()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_currentUser.CollegeID))
                {
                    MessageBox.Show("用户信息异常：未找到所属学院！", "提示");
                    return;
                }

                var dataList = _leaveBLL.GetAllListByCollege(_currentUser);
                dgvPending.DataSource = dataList;

                if (dataList == null || dataList.Count == 0)
                {
                    MessageBox.Show("当前暂无离校申请数据！", "提示");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"数据加载失败：{ex.Message}", "错误");
            }
        }
        #endregion

        #region 选中行详情展示【安全读取Remark备注，零报错方案】
        private void dgvPending_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
            {
                ClearForm();
                return;
            }

            var row = dgvPending.SelectedRows[0];
            _currentProcedureID = row.Cells["ProcedureID"]?.Value?.ToString() ?? "";
            string studentId = row.Cells["GraduateID"]?.Value?.ToString() ?? "";
            string name = row.Cells["Name"]?.Value?.ToString() ?? "";
            string major = row.Cells["MajorName"]?.Value?.ToString() ?? "";
            string applyTime = row.Cells["ApplyTime"]?.Value != null
                ? Convert.ToDateTime(row.Cells["ApplyTime"].Value).ToString("yyyy-MM-dd HH:mm")
                : "";
            string status = row.Cells["AuditStatus"]?.Value?.ToString() ?? "";

            // ========== 安全读取备注：单独查单条完整数据，完全绕开列表绑定报错 ==========
            string remark = "无审核备注";
            // 根据申请编号，调用原生全字段查询方法，获取数据库Remark
            var leaveModel = _leaveBLL.GetLeaveModelById(_currentProcedureID);
            if (leaveModel != null && !string.IsNullOrEmpty(leaveModel.Remark))
            {
                remark = leaveModel.Remark;
            }

            txtInfo.Text =
                $"【离校申请详情】\r\n" +
                $"▸ 申请编号：\r\n{_currentProcedureID}\r\n" +
                $"▸ 学号：\r\n{studentId}\r\n" +
                $"▸ 姓名：\r\n{name}\r\n" +
                $"▸ 专业：\r\n{major}\r\n" +
                $"▸ 申请时间：\r\n{applyTime}\r\n" +
                $"▸ 审核状态：\r\n{status}\r\n" +
                $"▸ 审核备注：\r\n{remark}";
        }
        #endregion

        #region 审核按钮
        private void btnPass_Click(object sender, EventArgs e) => AuditOperation("已通过");
        private void btnReject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRemark.Text))
            {
                MessageBox.Show("请填写拒绝原因！", "提示");
                txtRemark.Focus();
                return;
            }
            AuditOperation("已拒绝");
        }
        #endregion

        #region 审核更新操作（原有完整逻辑不变）
        private void AuditOperation(string status)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_currentProcedureID))
                {
                    MessageBox.Show("请选择需要审核的申请！", "提示");
                    return;
                }

                bool result = _leaveBLL.UpdateAudit(
                    _currentProcedureID,
                    status,
                    _currentUser,
                    txtRemark.Text.Trim()
                );

                if (result)
                {
                    int nameIndex = txtInfo.Text.IndexOf("▸ 姓名：");
                    string studentName = "未知学生";
                    if (nameIndex != -1)
                    {
                        int nextIndex = txtInfo.Text.IndexOf("▸ ", nameIndex + 1);
                        if (nextIndex != -1)
                        {
                            studentName = txtInfo.Text.Substring(nameIndex + "▸ 姓名：".Length, nextIndex - (nameIndex + "▸ 姓名：".Length)).Trim();
                        }
                        else
                        {
                            studentName = txtInfo.Text.Substring(nameIndex + "▸ 姓名：".Length).Trim();
                        }
                    }

                    new SysOperationLogBLL().AddLog(
                        _currentUser.UserID,
                        "离校审核",
                        $"审核{status}：{studentName}",
                        IPHelper.GetLocalIP()
                    );

                    MessageBox.Show($"审核{status}成功！", "成功");
                    LoadAuditData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"审核失败：{ex.Message}", "错误");
            }
        }
        #endregion

        #region 批量生成申请（原有完整逻辑不变）
        private void btnBatchGenerate_Click(object sender, EventArgs e)
        {
            using (Form inputForm = new Form())
            {
                inputForm.Text = "批量生成离校申请";
                inputForm.Size = new System.Drawing.Size(320, 150);
                inputForm.StartPosition = FormStartPosition.CenterParent;
                inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                inputForm.MaximizeBox = false;
                inputForm.MinimizeBox = false;

                Label lblTip = new Label { Text = "请输入毕业年份（如：2025）：", Location = new System.Drawing.Point(15, 15), Width = 280 };
                TextBox txtYear = new TextBox { Location = new System.Drawing.Point(15, 45), Width = 280, Text = DateTime.Now.Year.ToString() };
                Button btnOK = new Button { Text = "确定", Location = new System.Drawing.Point(80, 80), Width = 80 };
                Button btnCancel = new Button { Text = "取消", Location = new System.Drawing.Point(170, 80), Width = 80 };

                btnOK.Click += (s, ev) => inputForm.DialogResult = DialogResult.OK;
                btnCancel.Click += (s, ev) => inputForm.DialogResult = DialogResult.Cancel;

                inputForm.Controls.AddRange(new Control[] { lblTip, txtYear, btnOK, btnCancel });
                inputForm.AcceptButton = btnOK;
                inputForm.CancelButton = btnCancel;

                if (inputForm.ShowDialog() != DialogResult.OK) return;

                if (!int.TryParse(txtYear.Text.Trim(), out int gradYear))
                {
                    MessageBox.Show("请输入有效的数字年份！", "提示");
                    return;
                }

                int count = _leaveBLL.BatchGenerateApply(_currentUser, gradYear);
                if (count == 0)
                {
                    MessageBox.Show($"未找到{gradYear}年的毕业生，生成0条！", "提示");
                }
                else
                {
                    MessageBox.Show($"批量生成成功！共生成{count}条待审核申请", "成功");
                }
                LoadAuditData();
            }
        }
        #endregion

        #region 清空表单
        private void ClearForm()
        {
            txtInfo.Clear();
            txtRemark.Clear();
            _currentProcedureID = string.Empty;
            dgvPending.ClearSelection();
        }
        #endregion
    }
}
