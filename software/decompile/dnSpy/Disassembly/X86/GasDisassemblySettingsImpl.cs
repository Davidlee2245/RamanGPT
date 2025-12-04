using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x0200068B RID: 1675
	[Export(typeof(GasDisassemblySettingsImpl))]
	internal sealed class GasDisassemblySettingsImpl : GasDisassemblySettings
	{
		// Token: 0x0600332B RID: 13099 RVA: 0x000CC810 File Offset: 0x000CAA10
		[ImportingConstructor]
		private GasDisassemblySettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(GasDisassemblySettingsImpl.SETTINGS_GUID);
			base.ReadSettings(sect);
			base.PropertyChanged += this.OnPropertyChanged;
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x000CC84F File Offset: 0x000CAA4F
		private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.Save();
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x000CC858 File Offset: 0x000CAA58
		private void Save()
		{
			ISettingsSection sect = this.settingsService.RecreateSection(GasDisassemblySettingsImpl.SETTINGS_GUID);
			base.WriteSettings(sect);
		}

		// Token: 0x040013C3 RID: 5059
		private static readonly Guid SETTINGS_GUID = new Guid("40476B68-2E8A-4507-8F59-727FE87A04EE");

		// Token: 0x040013C4 RID: 5060
		private readonly ISettingsService settingsService;
	}
}
