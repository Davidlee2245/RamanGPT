using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000684 RID: 1668
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class CodeStyleSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06003246 RID: 12870 RVA: 0x000C9CB9 File Offset: 0x000C7EB9
		[ImportingConstructor]
		private CodeStyleSettingsPageProvider(MasmDisassemblySettingsImpl masmSettings, NasmDisassemblySettingsImpl nasmSettings, GasDisassemblySettingsImpl gasSettings)
		{
			this.masmSettings = masmSettings;
			this.nasmSettings = nasmSettings;
			this.gasSettings = gasSettings;
		}

		// Token: 0x06003247 RID: 12871 RVA: 0x000C9CD6 File Offset: 0x000C7ED6
		public IEnumerable<AppSettingsPage> Create()
		{
			yield return new MasmAppSettingsPage(this.masmSettings);
			yield return new NasmAppSettingsPage(this.nasmSettings);
			yield return new GasAppSettingsPage(this.gasSettings);
			yield break;
		}

		// Token: 0x04001362 RID: 4962
		private readonly MasmDisassemblySettingsImpl masmSettings;

		// Token: 0x04001363 RID: 4963
		private readonly NasmDisassemblySettingsImpl nasmSettings;

		// Token: 0x04001364 RID: 4964
		private readonly GasDisassemblySettingsImpl gasSettings;
	}
}
