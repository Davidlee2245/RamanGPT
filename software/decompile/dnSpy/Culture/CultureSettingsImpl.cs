using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Culture
{
	// Token: 0x020006B8 RID: 1720
	[Export]
	[Export(typeof(ICultureSettings))]
	internal sealed class CultureSettingsImpl : CultureSettings
	{
		// Token: 0x0600341B RID: 13339 RVA: 0x000D0994 File Offset: 0x000CEB94
		[ImportingConstructor]
		private CultureSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(CultureSettingsImpl.SETTINGS_GUID);
			base.UIName = (sect.Attribute<string>("UIName") ?? base.UIName);
			base.PropertyChanged += this.CultureSettingsImpl_PropertyChanged;
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x000D09E7 File Offset: 0x000CEBE7
		private void CultureSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(CultureSettingsImpl.SETTINGS_GUID).Attribute<string>("UIName", base.UIName);
		}

		// Token: 0x0400143D RID: 5181
		private static readonly Guid SETTINGS_GUID = new Guid("4D05C47D-3F6A-429E-9CB3-232E10D45468");

		// Token: 0x0400143E RID: 5182
		private readonly ISettingsService settingsService;
	}
}
