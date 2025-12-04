using System;
using dnSpy.Contracts.Settings.Fonts;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001EE RID: 494
	internal sealed class FontSettingsCreatedEventArgs : EventArgs
	{
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0004AB45 File Offset: 0x00048D45
		public FontSettings FontSettings { get; }

		// Token: 0x060010DA RID: 4314 RVA: 0x0004AB4D File Offset: 0x00048D4D
		public FontSettingsCreatedEventArgs(FontSettings fontSettings)
		{
			if (fontSettings == null)
			{
				throw new ArgumentNullException("fontSettings");
			}
			this.FontSettings = fontSettings;
		}
	}
}
