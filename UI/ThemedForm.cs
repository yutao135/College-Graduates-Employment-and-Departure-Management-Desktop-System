using System;
using GraduateEmploymentManagementSystem.Common;
using Sunny.UI;

namespace GraduateEmploymentManagementSystem.UI
{
    /// <summary>
    /// 统一 SunnyUI 风格的基础窗体，尽量少改各业务窗体代码。
    /// 这些页面通常嵌入 TabPage 中显示（TopLevel=false），
    /// 因此关闭 UIForm 内置标题栏，避免标题区域占用布局空间导致控件错位。
    /// </summary>
    public class ThemedForm : UIForm
    {
        private bool _themeApplied;

        public ThemedForm()
        {
            // 默认保留标题栏。
            // 只有在主界面中作为嵌入页承载时，才由 MainForm.OpenPage 关闭标题栏。
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (_themeApplied)
            {
                return;
            }

            AppTheme.ApplyToForm(this);
            _themeApplied = true;
        }
    }
}
