using System;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x0200068F RID: 1679
	internal sealed class NasmAppSettingsPage : DisassemblyCodeStyleAppSettingsPage
	{
		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x0600333B RID: 13115 RVA: 0x000CC9B2 File Offset: 0x000CABB2
		public override double Order
		{
			get
			{
				return 2000.0;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x0600333C RID: 13116 RVA: 0x000CC9BD File Offset: 0x000CABBD
		public override Guid Guid
		{
			get
			{
				return new Guid("929A1758-C8CC-450E-A214-90B390A846DF");
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x0600333D RID: 13117 RVA: 0x000CC9C9 File Offset: 0x000CABC9
		public override string Title
		{
			get
			{
				return "nasm";
			}
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x000CC9D0 File Offset: 0x000CABD0
		public NasmAppSettingsPage(NasmDisassemblySettings x86DisassemblySettings) : base(x86DisassemblySettings, x86DisassemblySettings.Clone(), new NasmFormatter(DisassemblyCodeStyleAppSettingsPage.SymbolResolver.Instance, null))
		{
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x000CC9EA File Offset: 0x000CABEA
		public override void OnApply()
		{
			((NasmDisassemblySettings)this.x86DisassemblySettings).CopyTo((NasmDisassemblySettings)this._global_x86DisassemblySettings);
		}
	}
}
