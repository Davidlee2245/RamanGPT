using System;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000689 RID: 1673
	internal sealed class GasAppSettingsPage : DisassemblyCodeStyleAppSettingsPage
	{
		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06003323 RID: 13091 RVA: 0x000CC769 File Offset: 0x000CA969
		public override double Order
		{
			get
			{
				return 3000.0;
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06003324 RID: 13092 RVA: 0x000CC774 File Offset: 0x000CA974
		public override Guid Guid
		{
			get
			{
				return new Guid("B2A9B538-925A-4029-9158-8C2FE632764D");
			}
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003325 RID: 13093 RVA: 0x000CC780 File Offset: 0x000CA980
		public override string Title
		{
			get
			{
				return "AT&T";
			}
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x000CC787 File Offset: 0x000CA987
		public GasAppSettingsPage(GasDisassemblySettings x86DisassemblySettings) : base(x86DisassemblySettings, x86DisassemblySettings.Clone(), new GasFormatter(DisassemblyCodeStyleAppSettingsPage.SymbolResolver.Instance, null))
		{
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x000CC7A1 File Offset: 0x000CA9A1
		public override void OnApply()
		{
			((GasDisassemblySettings)this.x86DisassemblySettings).CopyTo((GasDisassemblySettings)this._global_x86DisassemblySettings);
		}
	}
}
