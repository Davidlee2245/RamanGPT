using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Disassembly;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Disassembly.X86;

namespace dnSpy.Disassembly.Viewer.X86
{
	// Token: 0x020006A0 RID: 1696
	[Export(typeof(DisassemblyContentProviderFactoryDependencies))]
	internal sealed class DisassemblyContentProviderFactoryDependencies
	{
		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06003398 RID: 13208 RVA: 0x000CE0C8 File Offset: 0x000CC2C8
		public DisassemblyContentSettings DisasmSettings { get; }

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06003399 RID: 13209 RVA: 0x000CE0D0 File Offset: 0x000CC2D0
		public IX86DisassemblySettings MasmSettings { get; }

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x0600339A RID: 13210 RVA: 0x000CE0D8 File Offset: 0x000CC2D8
		public IX86DisassemblySettings NasmSettings { get; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x0600339B RID: 13211 RVA: 0x000CE0E0 File Offset: 0x000CC2E0
		public IX86DisassemblySettings GasSettings { get; }

		// Token: 0x0600339C RID: 13212 RVA: 0x000CE0E8 File Offset: 0x000CC2E8
		[ImportingConstructor]
		private DisassemblyContentProviderFactoryDependencies(DisassemblyContentSettingsImpl disasm, MasmDisassemblySettingsImpl masm, NasmDisassemblySettingsImpl nasm, GasDisassemblySettingsImpl gas)
		{
			this.DisasmSettings = disasm;
			this.MasmSettings = masm;
			this.NasmSettings = nasm;
			this.GasSettings = gas;
		}
	}
}
