using System;
using System.Diagnostics;

namespace dnSpy.Themes
{
	// Token: 0x0200001E RID: 30
	[DebuggerDisplay("{ColorInfo.ColorType}")]
	internal sealed class Color
	{
		// Token: 0x06000111 RID: 273 RVA: 0x00004B89 File Offset: 0x00002D89
		public Color(ColorInfo colorInfo)
		{
			this.ColorInfo = colorInfo;
		}

		// Token: 0x0400003D RID: 61
		public readonly ColorInfo ColorInfo;

		// Token: 0x0400003E RID: 62
		public ThemeColor OriginalColor;

		// Token: 0x0400003F RID: 63
		public ThemeColor TextInheritedColor;

		// Token: 0x04000040 RID: 64
		public ThemeColor InheritedColor;
	}
}
