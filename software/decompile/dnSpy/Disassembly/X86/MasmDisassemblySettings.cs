using System;
using System.ComponentModel;
using dnSpy.Contracts.Disassembly;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x0200068D RID: 1677
	internal class MasmDisassemblySettings : DisassemblySettings, IX86DisassemblySettings, INotifyPropertyChanged
	{
		// Token: 0x06003334 RID: 13108 RVA: 0x000CC8E4 File Offset: 0x000CAAE4
		public MasmDisassemblySettings()
		{
			base.HexSuffix = "h";
			base.OctalSuffix = "o";
			base.BinarySuffix = "b";
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x000CC90D File Offset: 0x000CAB0D
		public MasmDisassemblySettings Clone()
		{
			return this.CopyTo(new MasmDisassemblySettings());
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x000CC91A File Offset: 0x000CAB1A
		public MasmDisassemblySettings CopyTo(MasmDisassemblySettings other)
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
