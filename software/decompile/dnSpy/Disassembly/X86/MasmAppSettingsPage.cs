using System;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x0200068C RID: 1676
	internal sealed class MasmAppSettingsPage : DisassemblyCodeStyleAppSettingsPage
	{
		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x0600332F RID: 13103 RVA: 0x000CC88E File Offset: 0x000CAA8E
		public override double Order
		{
			get
			{
				return 1000.0;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003330 RID: 13104 RVA: 0x000CC899 File Offset: 0x000CAA99
		public override Guid Guid
		{
			get
			{
				return new Guid("B92522C8-3B79-4CC0-8E15-47F62F271269");
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003331 RID: 13105 RVA: 0x000CC8A5 File Offset: 0x000CAAA5
		public override string Title
		{
			get
			{
				return "masm";
			}
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x000CC8AC File Offset: 0x000CAAAC
		public MasmAppSettingsPage(MasmDisassemblySettings x86DisassemblySettings) : base(x86DisassemblySettings, x86DisassemblySettings.Clone(), new MasmFormatter(DisassemblyCodeStyleAppSettingsPage.SymbolResolver.Instance, null))
		{
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x000CC8C6 File Offset: 0x000CAAC6
		public override void OnApply()
		{
			((MasmDisassemblySettings)this.x86DisassemblySettings).CopyTo((MasmDisassemblySettings)this._global_x86DisassemblySettings);
		}
	}
}
