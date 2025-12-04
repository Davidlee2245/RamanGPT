using System;
using System.ComponentModel;
using dnSpy.Contracts.Disassembly;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000690 RID: 1680
	internal class NasmDisassemblySettings : DisassemblySettings, IX86DisassemblySettings, INotifyPropertyChanged
	{
		// Token: 0x06003340 RID: 13120 RVA: 0x000CCA08 File Offset: 0x000CAC08
		public NasmDisassemblySettings()
		{
			base.HexSuffix = "h";
			base.OctalSuffix = "o";
			base.BinarySuffix = "b";
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x000CCA31 File Offset: 0x000CAC31
		public NasmDisassemblySettings Clone()
		{
			return this.CopyTo(new NasmDisassemblySettings());
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x000CCA3E File Offset: 0x000CAC3E
		public NasmDisassemblySettings CopyTo(NasmDisassemblySettings other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			base.CopyTo(other);
			return other;
		}
	}
}
