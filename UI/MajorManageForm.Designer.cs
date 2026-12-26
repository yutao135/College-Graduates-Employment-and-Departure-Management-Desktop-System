namespace GraduateEmploymentManagementSystem.UI
{
    partial class MajorManageForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MajorManageForm));
            this.panelTop = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblCollege = new System.Windows.Forms.Label();
            this.cboCollege = new System.Windows.Forms.ComboBox();
            this.lblMajorID = new System.Windows.Forms.Label();
            this.txtMajorID = new System.Windows.Forms.TextBox();
            this.lblMajorName = new System.Windows.Forms.Label();
            this.txtMajorName = new System.Windows.Forms.TextBox();
            this.lblMajorCode = new System.Windows.Forms.Label();
            this.txtMajorCode = new System.Windows.Forms.TextBox();
            this.panelMiddle = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvMajor = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panelMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMajor)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.tableLayoutPanel1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 35);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(16, 16, 16, 10);
            this.panelTop.Size = new System.Drawing.Size(1324, 100);
            this.panelTop.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.lblCollege, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.cboCollege, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblMajorID, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtMajorID, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblMajorName, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtMajorName, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblMajorCode, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtMajorCode, 3, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(16, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1292, 74);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lblCollege
            // 
            this.lblCollege.AutoSize = true;
            this.lblCollege.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCollege.Font = new System.Drawing.Font("宋体", 10.5F);
            this.lblCollege.Location = new System.Drawing.Point(3, 0);
            this.lblCollege.Name = "lblCollege";
            this.lblCollege.Size = new System.Drawing.Size(317, 30);
            this.lblCollege.TabIndex = 0;
            this.lblCollege.Text = "所属学院 *";
            this.lblCollege.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cboCollege
            // 
            this.cboCollege.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCollege.FormattingEnabled = true;
            this.cboCollege.Location = new System.Drawing.Point(3, 33);
            this.cboCollege.Name = "cboCollege";
            this.cboCollege.Size = new System.Drawing.Size(317, 33);
            this.cboCollege.TabIndex = 1;
            // 
            // lblMajorID
            // 
            this.lblMajorID.AutoSize = true;
            this.lblMajorID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMajorID.Font = new System.Drawing.Font("宋体", 10.5F);
            this.lblMajorID.Location = new System.Drawing.Point(326, 0);
            this.lblMajorID.Name = "lblMajorID";
            this.lblMajorID.Size = new System.Drawing.Size(317, 30);
            this.lblMajorID.TabIndex = 2;
            this.lblMajorID.Text = "专业 ID（如 CS-01）*";
            this.lblMajorID.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtMajorID
            // 
            this.txtMajorID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMajorID.Location = new System.Drawing.Point(326, 33);
            this.txtMajorID.Name = "txtMajorID";
            this.txtMajorID.Size = new System.Drawing.Size(317, 32);
            this.txtMajorID.TabIndex = 3;
            // 
            // lblMajorName
            // 
            this.lblMajorName.AutoSize = true;
            this.lblMajorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMajorName.Font = new System.Drawing.Font("宋体", 10.5F);
            this.lblMajorName.Location = new System.Drawing.Point(649, 0);
            this.lblMajorName.Name = "lblMajorName";
            this.lblMajorName.Size = new System.Drawing.Size(317, 30);
            this.lblMajorName.TabIndex = 4;
            this.lblMajorName.Text = "专业名称 *";
            this.lblMajorName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtMajorName
            // 
            this.txtMajorName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMajorName.Location = new System.Drawing.Point(649, 33);
            this.txtMajorName.Name = "txtMajorName";
            this.txtMajorName.Size = new System.Drawing.Size(317, 32);
            this.txtMajorName.TabIndex = 5;
            // 
            // lblMajorCode
            // 
            this.lblMajorCode.AutoSize = true;
            this.lblMajorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMajorCode.Font = new System.Drawing.Font("宋体", 10.5F);
            this.lblMajorCode.Location = new System.Drawing.Point(972, 0);
            this.lblMajorCode.Name = "lblMajorCode";
            this.lblMajorCode.Size = new System.Drawing.Size(317, 30);
            this.lblMajorCode.TabIndex = 6;
            this.lblMajorCode.Text = "专业代码（如 080901）";
            this.lblMajorCode.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtMajorCode
            // 
            this.txtMajorCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMajorCode.Location = new System.Drawing.Point(972, 33);
            this.txtMajorCode.Name = "txtMajorCode";
            this.txtMajorCode.Size = new System.Drawing.Size(317, 32);
            this.txtMajorCode.TabIndex = 7;
            // 
            // panelMiddle
            // 
            this.panelMiddle.Controls.Add(this.btnAdd);
            this.panelMiddle.Controls.Add(this.btnEdit);
            this.panelMiddle.Controls.Add(this.btnDelete);
            this.panelMiddle.Controls.Add(this.btnClear);
            this.panelMiddle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMiddle.Location = new System.Drawing.Point(0, 135);
            this.panelMiddle.Name = "panelMiddle";
            this.panelMiddle.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.panelMiddle.Size = new System.Drawing.Size(1324, 62);
            this.panelMiddle.TabIndex = 1;
            // 
            // btnAdd
            // 
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd.ImageIndex = 0;
            this.btnAdd.ImageList = this.imageList1;
            this.btnAdd.Location = new System.Drawing.Point(16, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(105, 42);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "新增";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "add.png");
            this.imageList1.Images.SetKeyName(1, "clear.png");
            this.imageList1.Images.SetKeyName(2, "edit.png");
            this.imageList1.Images.SetKeyName(3, "ic_delete.png");
            // 
            // btnEdit
            // 
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEdit.ImageIndex = 2;
            this.btnEdit.ImageList = this.imageList1;
            this.btnEdit.Location = new System.Drawing.Point(127, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(105, 42);
            this.btnEdit.TabIndex = 9;
            this.btnEdit.Text = "编辑";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.ImageIndex = 3;
            this.btnDelete.ImageList = this.imageList1;
            this.btnDelete.Location = new System.Drawing.Point(238, 10);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(105, 42);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "删除";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnClear.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClear.ImageIndex = 1;
            this.btnClear.ImageList = this.imageList1;
            this.btnClear.Location = new System.Drawing.Point(349, 10);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(105, 42);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "清空";
            this.btnClear.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvMajor
            // 
            this.dgvMajor.AllowUserToAddRows = false;
            this.dgvMajor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMajor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMajor.Location = new System.Drawing.Point(0, 197);
            this.dgvMajor.Name = "dgvMajor";
            this.dgvMajor.RowHeadersWidth = 62;
            this.dgvMajor.RowTemplate.Height = 30;
            this.dgvMajor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMajor.Size = new System.Drawing.Size(1324, 553);
            this.dgvMajor.TabIndex = 12;
            this.dgvMajor.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMajor_CellDoubleClick);
            // 
            // MajorManageForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1324, 750);
            this.Controls.Add(this.dgvMajor);
            this.Controls.Add(this.panelMiddle);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(51)))));
            this.Name = "MajorManageForm";
            this.Text = "专业管理";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 1324, 750);
            this.panelTop.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panelMiddle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMajor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panelMiddle;
        private System.Windows.Forms.Label lblCollege;
        private System.Windows.Forms.ComboBox cboCollege;
        private System.Windows.Forms.Label lblMajorID;
        private System.Windows.Forms.TextBox txtMajorID;
        private System.Windows.Forms.Label lblMajorName;
        private System.Windows.Forms.TextBox txtMajorName;
        private System.Windows.Forms.Label lblMajorCode;
        private System.Windows.Forms.TextBox txtMajorCode;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvMajor;
        private System.Windows.Forms.ImageList imageList1;
    }
}
