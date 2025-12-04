using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x0200068E RID: 1678
	[Export(typeof(MasmDisassemblySettingsImpl))]
	internal sealed class MasmDisassemblySettingsImpl : MasmDisassemblySettings
	{
		// Token: 0x06003337 RID: 13111 RVA: 0x000CC934 File Offset: 0x000CAB34
		[ImportingConstructor]
		private MasmDisassemblySettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(MasmDisassemblySettingsImpl.SETTINGS_GUID);
			base.ReadSettings(sect);
			base.PropertyChanged += this.OnPropertyChanged;
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x000CC973 File Offset: 0x000CAB73
		private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.Save();
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x000CC97C File Offset: 0x000CAB7C
		private void Save()
		{
			ISettingsSection sect = this.settingsService.RecreateSection(MasmDisassemblySettingsImpl.SETTINGS_GUID);
			base.WriteSettings(sect);
		}

		// Token: 0x040013C5 RID: 5061
		private static readonly Guid SETTINGS_GUID = new Guid("F70D9AFD-0233-4630-A2A7-0C5A157158FF");

		// Token: 0x040013C6 RID: 5062
		private readonly ISettingsService settingsService;
	}
}
