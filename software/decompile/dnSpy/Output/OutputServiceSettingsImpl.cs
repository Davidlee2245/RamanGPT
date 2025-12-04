using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Output
{
	// Token: 0x0200024E RID: 590
	[Export]
	[Export(typeof(IOutputServiceSettings))]
	internal sealed class OutputServiceSettingsImpl : OutputServiceSettings
	{
		// Token: 0x06001610 RID: 5648 RVA: 0x00058970 File Offset: 0x00056B70
		[ImportingConstructor]
		private OutputServiceSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			base.SelectedGuid = (settingsService.GetOrCreateSection(OutputServiceSettingsImpl.SETTINGS_GUID).Attribute<Guid?>("SelectedGuid") ?? base.SelectedGuid);
			base.PropertyChanged += this.OutputServiceSettingsImpl_PropertyChanged;
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x000589D2 File Offset: 0x00056BD2
		private void OutputServiceSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(OutputServiceSettingsImpl.SETTINGS_GUID).Attribute<Guid>("SelectedGuid", base.SelectedGuid);
		}

		// Token: 0x0400082B RID: 2091
		private static readonly Guid SETTINGS_GUID = new Guid("64414B81-EF07-4DA1-9D21-1F625A6E0080");

		// Token: 0x0400082C RID: 2092
		private readonly ISettingsService settingsService;
	}
}
