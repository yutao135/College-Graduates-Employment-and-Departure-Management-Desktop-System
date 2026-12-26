namespace GraduateEmploymentManagementSystem.UI
{
    partial class EmploymentRateStatForm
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
            this.lblGradYear = new System.Windows.Forms.Label();
            this.txtGradYear = new System.Windows.Forms.TextBox();
            this.btnStat = new System.Windows.Forms.Button();
            this.dgvStatResult = new System.Windows.Forms.DataGridView();
            this.lblTotalRate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatResult)).BeginInit();
            this.SuspendLayout();
            // 
            // lblGradYear
            // 
            this.lblGradYear.AutoSize = true;
            this.lblGradYear.Location = new System.Drawing.Point(13, 35);
            this.lblGradYear.Name = "lblGradYear";
            this.lblGradYear.Size = new System.Drawing.Size(103, 25);
            this.lblGradYear.TabIndex = 0;
            this.lblGradYear.Text = "毕业年份 *";
            // 
            // txtGradYear
            // 
            this.txtGradYear.Location = new System.Drawing.Point(16, 35);
            this.txtGradYear.Name = "txtGradYear";
            this.txtGradYear.Size = new System.Drawing.Size(100, 32);
            this.txtGradYear.TabIndex = 1;
            this.txtGradYear.Text = "当前年份";
            // 
            // btnStat
            // 
            this.btnStat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStat.Font = new System.Drawing.Font("等线", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStat.Location = new System.Drawing.Point(16, 109);
            this.btnStat.Name = "btnStat";
            this.btnStat.Size = new System.Drawing.Size(132, 65);
            this.btnStat.TabIndex = 2;
            this.btnStat.Text = "开始统计";
            this.btnStat.UseVisualStyleBackColor = true;
            this.btnStat.Click += new System.EventHandler(this.btnStat_Click);
            // 
            // dgvStatResult
            // 
            this.dgvStatResult.AllowUserToAddRows = false;
            this.dgvStatResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStatResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatResult.Location = new System.Drawing.Point(154, 35);
            this.dgvStatResult.Name = "dgvStatResult";
            this.dgvStatResult.RowHeadersWidth = 62;
            this.dgvStatResult.RowTemplate.Height = 30;
            this.dgvStatResult.Size = new System.Drawing.Size(691, 320);
            this.dgvStatResult.TabIndex = 3;
            // 
            // lblTotalRate
            // 
            this.lblTotalRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalRate.AutoSize = true;
            this.lblTotalRate.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTotalRate.Location = new System.Drawing.Point(151, 369);
            this.lblTotalRate.Name = "lblTotalRate";
            this.lblTotalRate.Size = new System.Drawing.Size(152, 18);
            this.lblTotalRate.TabIndex = 4;
            this.lblTotalRate.Text = "总体就业率：--%";
            // 
            // EmploymentRateStatForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1114, 632);
            this.Controls.Add(this.lblTotalRate);
            this.Controls.Add(this.dgvStatResult);
            this.Controls.Add(this.btnStat);
            this.Controls.Add(this.txtGradYear);
            this.Controls.Add(this.lblGradYear);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(51)))));
            this.Name = "EmploymentRateStatForm";
            this.Text = "就业率统计";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 1114, 632);
            this.Load += new System.EventHandler(this.EmploymentRateStatForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblGradYear;
        private System.Windows.Forms.TextBox txtGradYear;
        private System.Windows.Forms.Button btnStat;
        private System.Windows.Forms.DataGridView dgvStatResult;
        private System.Windows.Forms.Label lblTotalRate;
    }
}