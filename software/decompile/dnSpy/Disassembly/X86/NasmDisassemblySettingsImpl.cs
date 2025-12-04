using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000691 RID: 1681
	[Export(typeof(NasmDisassemblySettingsImpl))]
	internal sealed class NasmDisassemblySettingsImpl : NasmDisassemblySettings
	{
		// Token: 0x06003343 RID: 13123 RVA: 0x000CCA58 File Offset: 0x000CAC58
		[ImportingConstructor]
		private NasmDisassemblySettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(NasmDisassemblySettingsImpl.SETTINGS_GUID);
			base.ReadSettings(sect);
			base.PropertyChanged += this.OnPropertyChanged;
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x000CCA97 File Offset: 0x000CAC97
		private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.Save();
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x000CCAA0 File Offset: 0x000CACA0
		private void Save()
		{
			ISettingsSection sect = this.settingsService.RecreateSection(NasmDisassemblySettingsImpl.SETTINGS_GUID);
			base.WriteSettings(sect);
		}

		// Token: 0x040013C7 RID: 5063
		private static readonly Guid SETTINGS_GUID = new Guid("2F066064-741B-454E-9D21-B04BCF802018");

		// Token: 0x040013C8 RID: 5064
		private readonly ISettingsService settingsService;
	}
}
