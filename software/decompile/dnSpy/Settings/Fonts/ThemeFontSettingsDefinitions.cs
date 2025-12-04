using System;
using dnSpy.Contracts.Settings.Fonts;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001EC RID: 492
	internal static class ThemeFontSettingsDefinitions
	{
		// Token: 0x04000704 RID: 1796
		[ExportThemeFontSettingsDefinition("text", FontType.TextEditor)]
		private static readonly ThemeFontSettingsDefinition textEditorThemeFontSettingsDefinition;

		// Token: 0x04000705 RID: 1797
		[ExportThemeFontSettingsDefinition("HexEditor", FontType.HexEditor)]
		private static readonly ThemeFontSettingsDefinition hexEditorThemeFontSettingsDefinition;

		// Token: 0x04000706 RID: 1798
		[ExportThemeFontSettingsDefinition("UIMisc", FontType.UI)]
		private static readonly ThemeFontSettingsDefinition uiThemeFontSettingsDefinition;
	}
}
