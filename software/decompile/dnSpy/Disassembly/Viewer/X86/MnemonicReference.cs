using System;
using Iced.Intel;

namespace dnSpy.Disassembly.Viewer.X86
{
	// Token: 0x020006A4 RID: 1700
	internal sealed class MnemonicReference
	{
		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x060033B6 RID: 13238 RVA: 0x000CEC38 File Offset: 0x000CCE38
		public Code Code { get; }

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x060033B7 RID: 13239 RVA: 0x000CEC40 File Offset: 0x000CCE40
		public string Mnemonic { get; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x060033B8 RID: 13240 RVA: 0x000CEC48 File Offset: 0x000CCE48
		public CpuidFeature[] CpuidFeatures { get; }

		// Token: 0x060033B9 RID: 13241 RVA: 0x000CEC50 File Offset: 0x000CCE50
		public MnemonicReference(Code code, string mnemonic, CpuidFeature[] cpuidFeatures)
		{
			this.Code = code;
			this.Mnemonic = mnemonic;
			this.CpuidFeatures = cpuidFeatures;
		}

		// Token: 0x060033BA RID: 13242 RVA: 0x000CEC70 File Offset: 0x000CCE70
		public override bool Equals(object obj)
		{
			MnemonicReference other = obj as MnemonicReference;
			return other != null && other.Mnemonic == this.Mnemonic;
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x000CEC9A File Offset: 0x000CCE9A
		public override int GetHashCode()
		{
			return StringComparer.Ordinal.GetHashCode(this.Mnemonic);
		}
	}
}
