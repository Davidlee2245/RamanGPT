using System;
using dnSpy.Contracts.Settings.Fonts;

namespace dnSpy.Settings.Fonts
{
	// Token: 0x020001EF RID: 495
	internal abstract class ThemeFontSettingsSerializer
	{
		// Token: 0x060010DB RID: 4315
		public abstract ThemeFontSettingsData[] Deserialize();

		// Token: 0x060010DC RID: 4316
		public abstract void Remove(string name);

		// Token: 0x060010DD RID: 4317
		public abstract void Serialize(FontSettings fontSettings);
	}
}
