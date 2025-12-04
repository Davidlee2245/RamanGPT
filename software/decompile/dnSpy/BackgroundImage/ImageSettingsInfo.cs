using System;
using dnSpy.Contracts.BackgroundImage;

namespace dnSpy.BackgroundImage
{
	// Token: 0x0200074D RID: 1869
	internal readonly struct ImageSettingsInfo
	{
		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06003867 RID: 14439 RVA: 0x000DB96D File Offset: 0x000D9B6D
		public Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> Lazy { get; }

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06003868 RID: 14440 RVA: 0x000DB975 File Offset: 0x000D9B75
		public RawSettings RawSettings { get; }

		// Token: 0x06003869 RID: 14441 RVA: 0x000DB97D File Offset: 0x000D9B7D
		public ImageSettingsInfo(Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> lazy, RawSettings rawSettings)
		{
			this.Lazy = lazy;
			this.RawSettings = rawSettings;
		}
	}
}
