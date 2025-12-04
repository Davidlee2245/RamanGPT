using System;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001F2 RID: 498
	internal sealed class FontSettingsData
	{
		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0004AE9E File Offset: 0x0004909E
		public Guid ThemeGuid { get; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0004AEA6 File Offset: 0x000490A6
		public string FontFamily { get; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0004AEAE File Offset: 0x000490AE
		public double FontSize { get; }

		// Token: 0x060010EF RID: 4335 RVA: 0x0004AEB6 File Offset: 0x000490B6
		public FontSettingsData(Guid themeGuid, string fontFamily, double fontSize)
		{
			this.ThemeGuid = themeGuid;
			this.FontFamily = fontFamily;
			this.FontSize = fontSize;
		}
	}
}
