using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Decompiler
{
	// Token: 0x020006AB RID: 1707
	[Export]
	[Export(typeof(IDecompilerServiceSettings))]
	internal sealed class DecompilerServiceSettingsImpl : DecompilerServiceSettings
	{
		// Token: 0x060033CC RID: 13260 RVA: 0x000CF6C4 File Offset: 0x000CD8C4
		[ImportingConstructor]
		private DecompilerServiceSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			base.LanguageGuid = (settingsService.GetOrCreateSection(DecompilerServiceSettingsImpl.SETTINGS_GUID).Attribute<Guid?>("LanguageGuid") ?? base.LanguageGuid);
			base.PropertyChanged += this.DecompilerServiceSettingsImpl_PropertyChanged;
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x000CF726 File Offset: 0x000CD926
		private void DecompilerServiceSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(DecompilerServiceSettingsImpl.SETTINGS_GUID).Attribute<Guid>("LanguageGuid", base.LanguageGuid);
		}

		// Token: 0x04001428 RID: 5160
		private static readonly Guid SETTINGS_GUID = new Guid("6A7E565D-DC09-4AAE-A7C8-E86A835FCBFC");

		// Token: 0x04001429 RID: 5161
		private readonly ISettingsService settingsService;
	}
}
