namespace GraduateEmploymentManagementSystem.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tslUserInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslLoginTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslCurrentTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabWorkspace = new System.Windows.Forms.TabControl();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Location = new System.Drawing.Point(0, 35);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 6, 0, 6);
            this.menuStrip1.Size = new System.Drawing.Size(1280, 36);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslUserInfo,
            this.tslLoginTime,
            this.tslCurrentTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 738);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 16, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1280, 22);
            this.statusStrip1.TabIndex = 1;
            // 
            // tslUserInfo
            // 
            this.tslUserInfo.Name = "tslUserInfo";
            this.tslUserInfo.Size = new System.Drawing.Size(1244, 15);
            this.tslUserInfo.Spring = true;
            this.tslUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tslLoginTime
            // 
            this.tslLoginTime.Margin = new System.Windows.Forms.Padding(0, 3, 18, 2);
            this.tslLoginTime.Name = "tslLoginTime";
            this.tslLoginTime.Size = new System.Drawing.Size(0, 17);
            // 
            // tslCurrentTime
            // 
            this.tslCurrentTime.Name = "tslCurrentTime";
            this.tslCurrentTime.Size = new System.Drawing.Size(0, 15);
            // 
            // tabWorkspace
            // 
            this.tabWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabWorkspace.ItemSize = new System.Drawing.Size(180, 36);
            this.tabWorkspace.Location = new System.Drawing.Point(0, 71);
            this.tabWorkspace.Name = "tabWorkspace";
            this.tabWorkspace.SelectedIndex = 0;
            this.tabWorkspace.Size = new System.Drawing.Size(1280, 667);
            this.tabWorkspace.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabWorkspace.TabIndex = 2;
            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.tabWorkspace);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 1280, 760);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslUserInfo;
        private System.Windows.Forms.ToolStripStatusLabel tslLoginTime;
        private System.Windows.Forms.ToolStripStatusLabel tslCurrentTime;
        private System.Windows.Forms.TabControl tabWorkspace;
        private System.Windows.Forms.Timer timerClock;
    }
}
