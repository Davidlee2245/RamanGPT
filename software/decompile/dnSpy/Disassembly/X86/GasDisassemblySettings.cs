using System;
using System.ComponentModel;
using dnSpy.Contracts.Disassembly;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x0200068A RID: 1674
	internal class GasDisassemblySettings : DisassemblySettings, IX86DisassemblySettings, INotifyPropertyChanged
	{
		// Token: 0x06003328 RID: 13096 RVA: 0x000CC7BF File Offset: 0x000CA9BF
		public GasDisassemblySettings()
		{
			base.HexPrefix = "0x";
			base.OctalPrefix = "0";
			base.BinaryPrefix = "0b";
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x000CC7E8 File Offset: 0x000CA9E8
		public GasDisassemblySettings Clone()
		{
			return this.CopyTo(new GasDisassemblySettings());
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x000CC7F5 File Offset: 0x000CA9F5
		public GasDisassemblySettings CopyTo(GasDisassemblySettings other)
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
