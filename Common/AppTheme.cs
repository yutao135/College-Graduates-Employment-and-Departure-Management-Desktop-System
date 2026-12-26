using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GraduateEmploymentManagementSystem.Common
{
    /// <summary>
    /// 统一界面主题，尽量以非侵入方式覆盖原生 WinForms 控件外观。
    /// </summary>
    public static class AppTheme
    {
        public static readonly Color PrimaryColor = Color.FromArgb(47, 111, 237);
        public static readonly Color AccentColor = Color.FromArgb(20, 184, 166);
        public static readonly Color SurfaceColor = Color.White;
        public static readonly Color SurfaceMutedColor = Color.FromArgb(244, 247, 252);
        public static readonly Color BorderColor = Color.FromArgb(220, 228, 242);
        public static readonly Color TextColor = Color.FromArgb(33, 37, 51);
        public static readonly Color SecondaryTextColor = Color.FromArgb(101, 116, 139);
        public static readonly Font TitleFont = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
        public static readonly Font HeadingFont = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Regular);

        public static void ApplyToForm(Form form)
        {
            form.Font = BodyFont;
            form.BackColor = SurfaceMutedColor;
            form.ForeColor = TextColor;
            ApplyToControlCollection(form.Controls);
        }

        public static void ApplyToControlCollection(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                ApplyToControl(control);
                if (control.HasChildren)
                {
                    ApplyToControlCollection(control.Controls);
                }
            }
        }

        public static void ApplyToControl(Control control)
        {
            switch (control)
            {
                case Button button:
                    StyleButton(button);
                    break;
                case TextBox textBox:
                    StyleTextBox(textBox);
                    break;
                case ComboBox comboBox:
                    StyleComboBox(comboBox);
                    break;
                case DataGridView dataGridView:
                    StyleDataGridView(dataGridView);
                    break;
                case Label label:
                    StyleLabel(label);
                    break;
                case GroupBox groupBox:
                    groupBox.ForeColor = TextColor;
                    groupBox.BackColor = SurfaceColor;
                    groupBox.Font = HeadingFont;
                    break;
                case MenuStrip menuStrip:
                    StyleMenuStrip(menuStrip);
                    break;
                case StatusStrip statusStrip:
                    StyleStatusStrip(statusStrip);
                    break;
                case Chart chart:
                    StyleChart(chart);
                    break;
                case ListView listView:
                    listView.BackColor = SurfaceColor;
                    listView.ForeColor = TextColor;
                    break;
            }
        }

        private static void StyleButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = PrimaryColor;
            button.ForeColor = Color.White;
            button.Font = HeadingFont;
        }

        private static void StyleTextBox(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = SurfaceColor;
            textBox.ForeColor = TextColor;
            textBox.Font = BodyFont;
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = SurfaceColor;
            comboBox.ForeColor = TextColor;
            comboBox.Font = BodyFont;
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = SurfaceColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = BorderColor;
            dgv.RowTemplate.Height = dgv.RowTemplate.Height < 32 ? 32 : dgv.RowTemplate.Height;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = HeadingFont;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 85, 196);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.BackColor = SurfaceColor;
            dgv.DefaultCellStyle.ForeColor = TextColor;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 236, 255);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextColor;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 85, 196);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.RowsDefaultCellStyle.BackColor = SurfaceColor;
            dgv.RowsDefaultCellStyle.ForeColor = TextColor;
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 85, 196);
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = BodyFont;
            SetDoubleBuffered(dgv);
        }

        private static void StyleLabel(Label label)
        {
            label.ForeColor = TextColor;
            label.BackColor = Color.Transparent;
            if (label.Font.Size >= 20)
            {
                label.Font = TitleFont;
            }
            else if (label.Font.Bold || label.Font.Size >= 10.5F)
            {
                label.Font = HeadingFont;
            }
            else
            {
                label.Font = BodyFont;
            }
        }

        private static void StyleMenuStrip(MenuStrip menuStrip)
        {
            menuStrip.BackColor = SurfaceColor;
            menuStrip.ForeColor = TextColor;
            menuStrip.Font = HeadingFont;
            menuStrip.RenderMode = ToolStripRenderMode.System;
            foreach (ToolStripMenuItem item in menuStrip.Items.OfType<ToolStripMenuItem>())
            {
                item.Font = HeadingFont;
            }
        }

        private static void StyleStatusStrip(StatusStrip statusStrip)
        {
            statusStrip.BackColor = SurfaceColor;
            statusStrip.ForeColor = SecondaryTextColor;
            statusStrip.Font = BodyFont;
        }

        private static void StyleChart(Chart chart)
        {
            chart.BackColor = SurfaceColor;
            chart.Palette = ChartColorPalette.BrightPastel;

            foreach (ChartArea area in chart.ChartAreas)
            {
                area.BackColor = SurfaceColor;
                area.AxisX.LineColor = BorderColor;
                area.AxisY.LineColor = BorderColor;
                area.AxisX.MajorGrid.LineColor = BorderColor;
                area.AxisY.MajorGrid.LineColor = BorderColor;
                area.AxisX.LabelStyle.ForeColor = SecondaryTextColor;
                area.AxisY.LabelStyle.ForeColor = SecondaryTextColor;
            }

            foreach (Legend legend in chart.Legends)
            {
                legend.BackColor = SurfaceColor;
                legend.ForeColor = TextColor;
                legend.Font = BodyFont;
            }

            foreach (Title title in chart.Titles)
            {
                title.Font = HeadingFont;
                title.ForeColor = TextColor;
            }
        }

        public static void ApplyBalancedColumnMode(DataGridView dgv, bool allowFill = true)
        {
            if (dgv == null || dgv.Columns.Count == 0)
            {
                return;
            }

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCellsExceptHeader;
            int totalWidth = dgv.Columns.Cast<DataGridViewColumn>().Sum(col => col.Width);
            dgv.AutoSizeColumnsMode = allowFill && totalWidth <= dgv.ClientSize.Width
                ? DataGridViewAutoSizeColumnsMode.Fill
                : DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        /// <summary>
        /// 轻量修复分页区域层级和高度，避免运行时搬控件带来的布局副作用。
        /// </summary>
        public static void FixPaginationLayout(Form form, DataGridView dgv, params Control[] pagingControls)
        {
            if (form == null || dgv == null || pagingControls == null || pagingControls.Length == 0)
            {
                return;
            }

            Action adjustLayout = () =>
            {
                if (form.IsDisposed || dgv.IsDisposed || pagingControls.Any(ctrl => ctrl == null || ctrl.IsDisposed))
                {
                    return;
                }

                int pagingTop = pagingControls.Min(ctrl => ctrl.Top);
                int desiredBottom = pagingTop - 8;
                if (desiredBottom > dgv.Top && dgv.Bottom > desiredBottom)
                {
                    dgv.Height = desiredBottom - dgv.Top;
                }

                foreach (Control ctrl in pagingControls)
                {
                    ctrl.BringToFront();
                }
            };

            EventHandler onLoad = null;
            EventHandler onResize = null;

            onLoad = (sender, args) =>
            {
                adjustLayout();
            };
            onResize = (sender, args) =>
            {
                if (form.Visible)
                {
                    adjustLayout();
                }
            };

            form.Load += onLoad;
            form.Resize += onResize;
        }

        private static void SetDoubleBuffered(DataGridView dgv)
        {
            PropertyInfo property = typeof(DataGridView).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            property?.SetValue(dgv, true, null);
        }
    }
}
