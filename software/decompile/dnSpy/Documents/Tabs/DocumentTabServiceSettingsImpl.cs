using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000590 RID: 1424
	[Export]
	[Export(typeof(IDocumentTabServiceSettings))]
	internal sealed class DocumentTabServiceSettingsImpl : DocumentTabServiceSettings
	{
		// Token: 0x06002D1F RID: 11551 RVA: 0x000B7DF4 File Offset: 0x000B5FF4
		[ImportingConstructor]
		private DocumentTabServiceSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(DocumentTabServiceSettingsImpl.SETTINGS_GUID);
			base.RestoreTabs = (sect.Attribute<bool?>("RestoreTabs") ?? base.RestoreTabs);
			base.DecompileFullType = (sect.Attribute<bool?>("DecompileFullType") ?? base.DecompileFullType);
			base.PropertyChanged += this.DocumentTabServiceSettingsImpl_PropertyChanged;
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x000B7E80 File Offset: 0x000B6080
		private void DocumentTabServiceSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			ISettingsSection settingsSection = this.settingsService.RecreateSection(DocumentTabServiceSettingsImpl.SETTINGS_GUID);
			settingsSection.Attribute<bool>("RestoreTabs", base.RestoreTabs);
			settingsSection.Attribute<bool>("DecompileFullType", base.DecompileFullType);
		}

		// Token: 0x04001156 RID: 4438
		private static readonly Guid SETTINGS_GUID = new Guid("1ACE15FD-D689-40DC-B1E7-6EEC25B3116F");

		// Token: 0x04001157 RID: 4439
		private readonly ISettingsService settingsService;
	}
}
