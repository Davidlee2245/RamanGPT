using System;
using System.Windows.Media;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001EA RID: 490
	internal readonly struct DefaultFontInfo
	{
		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0004A8D6 File Offset: 0x00048AD6
		public FontFamily FontFamily { get; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0004A8DE File Offset: 0x00048ADE
		public double FontSize { get; }

		// Token: 0x060010C7 RID: 4295 RVA: 0x0004A8E6 File Offset: 0x00048AE6
		public DefaultFontInfo(FontFamily fontFamily, double fontSize)
		{
			this.FontFamily = fontFamily;
			this.FontSize = fontSize;
		}
	}
}
