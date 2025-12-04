using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x0200069A RID: 1690
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class DisassemblySettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06003387 RID: 13191 RVA: 0x000CD7DB File Offset: 0x000CB9DB
		[ImportingConstructor]
		private DisassemblySettingsPageProvider(DisassemblyViewerService disassemblyViewerService, DisassemblyContentSettingsImpl disassemblyContentSettings)
		{
			this.disassemblyViewerService = disassemblyViewerService;
			this.disassemblyContentSettings = disassemblyContentSettings;
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x000CD7F1 File Offset: 0x000CB9F1
		public IEnumerable<AppSettingsPage> Create()
		{
			yield return new DisassemblyAppSettingsPage(this.disassemblyViewerService.Settings, this.disassemblyContentSettings);
			yield break;
		}

		// Token: 0x040013E8 RID: 5096
		private readonly DisassemblyViewerService disassemblyViewerService;

		// Token: 0x040013E9 RID: 5097
		private readonly DisassemblyContentSettingsImpl disassemblyContentSettings;
	}
}
