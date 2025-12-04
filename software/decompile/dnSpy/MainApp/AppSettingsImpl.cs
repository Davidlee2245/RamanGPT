using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.MainApp
{
	// Token: 0x0200027D RID: 637
	[Export]
	internal sealed class AppSettingsImpl : AppSettings
	{
		// Token: 0x060016F4 RID: 5876 RVA: 0x0005C6C8 File Offset: 0x0005A8C8
		[ImportingConstructor]
		private AppSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			base.AllowMoreThanOneInstance = (settingsService.GetOrCreateSection(AppSettingsImpl.SETTINGS_GUID).Attribute<bool?>("AllowMoreThanOneInstance") ?? base.AllowMoreThanOneInstance);
			base.PropertyChanged += this.AppSettingsImpl_PropertyChanged;
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x0005C72A File Offset: 0x0005A92A
		private void AppSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(AppSettingsImpl.SETTINGS_GUID).Attribute<bool>("AllowMoreThanOneInstance", base.AllowMoreThanOneInstance);
		}

		// Token: 0x04000898 RID: 2200
		private static readonly Guid SETTINGS_GUID = new Guid("071CF92D-ACFA-46A1-8EEF-DFAC1D01E644");

		// Token: 0x04000899 RID: 2201
		private readonly ISettingsService settingsService;
	}
}
