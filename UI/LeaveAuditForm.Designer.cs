namespace GraduateEmploymentManagementSystem.UI
{
    partial class LeaveAuditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LeaveAuditForm));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtInfo = new System.Windows.Forms.TextBox();
            this.panelRemark = new System.Windows.Forms.Panel();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.lblRemark = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnBatchGenerate = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnPass = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panelRemark.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Panel2MinSize = 298;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgvPending);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Size = new System.Drawing.Size(1320, 700);
            this.splitContainer1.SplitterDistance = 1014;
            this.splitContainer1.TabIndex = 0;
            // 
            // dgvPending
            // 
            this.dgvPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPending.Location = new System.Drawing.Point(0, 0);
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.RowHeadersWidth = 62;
            this.dgvPending.RowTemplate.Height = 30;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(960, 700);
            this.dgvPending.TabIndex = 0;
            this.dgvPending.SelectionChanged += new System.EventHandler(this.dgvPending_SelectionChanged);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.txtInfo, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelRemark, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panelButtons, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(356, 700);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // txtInfo
            // 
            this.txtInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInfo.Location = new System.Drawing.Point(12, 12);
            this.txtInfo.Margin = new System.Windows.Forms.Padding(12);
            this.txtInfo.Multiline = true;
            this.txtInfo.Name = "txtInfo";
            this.txtInfo.ReadOnly = true;
            this.txtInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInfo.Size = new System.Drawing.Size(332, 298);
            this.txtInfo.TabIndex = 2;
            // 
            // panelRemark
            // 
            this.panelRemark.Controls.Add(this.txtRemark);
            this.panelRemark.Controls.Add(this.lblRemark);
            this.panelRemark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRemark.Location = new System.Drawing.Point(3, 325);
            this.panelRemark.Name = "panelRemark";
            this.panelRemark.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.panelRemark.Size = new System.Drawing.Size(350, 232);
            this.panelRemark.TabIndex = 3;
            // 
            // txtRemark
            // 
            this.txtRemark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemark.Location = new System.Drawing.Point(10, 34);
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(330, 188);
            this.txtRemark.TabIndex = 4;
            // 
            // lblRemark
            // 
            this.lblRemark.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRemark.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRemark.Location = new System.Drawing.Point(10, 8);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(330, 26);
            this.lblRemark.TabIndex = 3;
            this.lblRemark.Text = "审核备注";
            this.lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnBatchGenerate);
            this.panelButtons.Controls.Add(this.btnPass);
            this.panelButtons.Controls.Add(this.btnReject);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelButtons.Location = new System.Drawing.Point(3, 563);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(18, 10, 18, 12);
            this.panelButtons.Size = new System.Drawing.Size(350, 134);
            this.panelButtons.TabIndex = 4;
            // 
            // btnBatchGenerate
            // 
            this.btnBatchGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatchGenerate.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnBatchGenerate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBatchGenerate.ImageIndex = 2;
            this.btnBatchGenerate.ImageList = this.imageList1;
            this.btnBatchGenerate.Location = new System.Drawing.Point(18, 54);
            this.btnBatchGenerate.Name = "btnBatchGenerate";
            this.btnBatchGenerate.Size = new System.Drawing.Size(228, 38);
            this.btnBatchGenerate.TabIndex = 8;
            this.btnBatchGenerate.Text = "批量生成申请";
            this.btnBatchGenerate.UseVisualStyleBackColor = true;
            this.btnBatchGenerate.Click += new System.EventHandler(this.btnBatchGenerate_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "add.png");
            this.imageList1.Images.SetKeyName(1, "cancel.png");
            this.imageList1.Images.SetKeyName(2, "import.png");
            // 
            // btnPass
            // 
            this.btnPass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPass.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPass.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPass.ImageIndex = 0;
            this.btnPass.ImageList = this.imageList1;
            this.btnPass.Location = new System.Drawing.Point(18, 10);
            this.btnPass.Name = "btnPass";
            this.btnPass.Size = new System.Drawing.Size(96, 36);
            this.btnPass.TabIndex = 5;
            this.btnPass.Text = "通过";
            this.btnPass.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPass.UseVisualStyleBackColor = true;
            this.btnPass.Click += new System.EventHandler(this.btnPass_Click);
            // 
            // btnReject
            // 
            this.btnReject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReject.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReject.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReject.ImageIndex = 1;
            this.btnReject.ImageList = this.imageList1;
            this.btnReject.Location = new System.Drawing.Point(132, 10);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(96, 36);
            this.btnReject.TabIndex = 6;
            this.btnReject.Text = "拒绝";
            this.btnReject.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnReject.UseVisualStyleBackColor = true;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // LeaveAuditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1320, 700);
            this.Controls.Add(this.splitContainer1);
            this.Name = "LeaveAuditForm";
            this.Text = "离校手续审核";
            this.Load += new System.EventHandler(this.LeaveAuditForm_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panelRemark.ResumeLayout(false);
            this.panelRemark.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dgvPending;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox txtInfo;
        private System.Windows.Forms.Panel panelRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnBatchGenerate;
        private System.Windows.Forms.Button btnPass;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.ImageList imageList1;
    }
}
