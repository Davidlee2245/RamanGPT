using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents
{
	// Token: 0x02000508 RID: 1288
	[Export]
	[Export(typeof(IDsDocumentServiceSettings))]
	internal sealed class DsDocumentServiceSettingsImpl : DsDocumentServiceSettings
	{
		// Token: 0x060029B0 RID: 10672 RVA: 0x000AD02C File Offset: 0x000AB22C
		[ImportingConstructor]
		private DsDocumentServiceSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			base.UseMemoryMappedIO = (settingsService.GetOrCreateSection(DsDocumentServiceSettingsImpl.SETTINGS_GUID).Attribute<bool?>("UseMemoryMappedIO") ?? base.UseMemoryMappedIO);
			base.PropertyChanged += this.DsDocumentServiceSettingsImpl_PropertyChanged;
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x000AD08E File Offset: 0x000AB28E
		private void DsDocumentServiceSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(DsDocumentServiceSettingsImpl.SETTINGS_GUID).Attribute<bool>("UseMemoryMappedIO", base.UseMemoryMappedIO);
		}

		// Token: 0x04001011 RID: 4113
		private static readonly Guid SETTINGS_GUID = new Guid("3643CE93-84D5-455A-9183-94B58BC80942");

		// Token: 0x04001012 RID: 4114
		private readonly ISettingsService settingsService;
	}
}
