using System;
using dnSpy.Contracts.BackgroundImage;

namespace dnSpy.BackgroundImage
{
	// Token: 0x0200074E RID: 1870
	internal interface IBackgroundImageSettingsService
	{
		// Token: 0x0600386A RID: 14442
		IBackgroundImageSettings GetSettings(Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> lazySettings);

		// Token: 0x0600386B RID: 14443
		ImageSettingsInfo[] GetRawSettings();

		// Token: 0x0600386C RID: 14444
		void SetRawSettings(RawSettings[] settings);

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x0600386D RID: 14445
		// (set) Token: 0x0600386E RID: 14446
		string LastSelectedId { get; set; }
	}
}
