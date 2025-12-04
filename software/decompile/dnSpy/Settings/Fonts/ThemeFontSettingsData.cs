using System;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001F1 RID: 497
	internal sealed class ThemeFontSettingsData
	{
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0004AE78 File Offset: 0x00049078
		public string Name { get; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0004AE80 File Offset: 0x00049080
		public FontSettingsData[] FontSettings { get; }

		// Token: 0x060010EB RID: 4331 RVA: 0x0004AE88 File Offset: 0x00049088
		public ThemeFontSettingsData(string name, FontSettingsData[] fontSettings)
		{
			this.Name = name;
			this.FontSettings = fontSettings;
		}
	}
}
