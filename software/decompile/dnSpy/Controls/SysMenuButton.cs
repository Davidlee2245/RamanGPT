using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace dnSpy.Controls
{
	// Token: 0x020006C6 RID: 1734
	internal sealed class SysMenuButton : ButtonBase
	{
		// Token: 0x06003473 RID: 13427 RVA: 0x000D2306 File Offset: 0x000D0506
		static SysMenuButton()
		{
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SysMenuButton), new FrameworkPropertyMetadata(typeof(SysMenuButton)));
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x000D2333 File Offset: 0x000D0533
		protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
		{
			Window.GetWindow(this).Close();
			e.Handled = true;
		}
	}
}
