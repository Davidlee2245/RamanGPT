using System;
using System.Windows;

namespace dnSpy.Tabs
{
	// Token: 0x020001DF RID: 479
	internal static class TabUtils
	{
		// Token: 0x0600108E RID: 4238 RVA: 0x000499C4 File Offset: 0x00047BC4
		public static void SetStyle(this FrameworkElement elem, object obj)
		{
			Style style = obj as Style;
			if (style != null)
			{
				elem.Style = style;
				return;
			}
			if (obj != null)
			{
				elem.SetResourceReference(FrameworkElement.StyleProperty, obj);
				return;
			}
		}
	}
}
