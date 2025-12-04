using System;
using System.Windows;
using System.Windows.Media;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000149 RID: 329
	internal static class ResourceDictionaryUtilities
	{
		// Token: 0x06000AB3 RID: 2739 RVA: 0x00031E3D File Offset: 0x0003003D
		public static Brush GetForegroundBrush(ResourceDictionary dict, Brush defaultBrush = null)
		{
			return ResourceDictionaryUtilities.GetBrush(dict, "Foreground", defaultBrush);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00031E4B File Offset: 0x0003004B
		public static Brush GetBackgroundBrush(ResourceDictionary dict, Brush defaultBrush = null)
		{
			return ResourceDictionaryUtilities.GetBrush(dict, "Background", defaultBrush);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00031E5C File Offset: 0x0003005C
		public static Brush GetBrush(ResourceDictionary dict, string prop, Brush defaultBrush = null)
		{
			Brush brush = (dict[prop] as Brush) ?? defaultBrush;
			if (brush != null && brush.CanFreeze)
			{
				brush.Freeze();
			}
			return brush;
		}
	}
}
