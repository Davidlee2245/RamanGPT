using System;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x02000221 RID: 545
	internal sealed class DbiNamespace : SymbolNamespace
	{
		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x00055982 File Offset: 0x00053B82
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x0005598A File Offset: 0x00053B8A
		public DbiNamespace(string ns)
		{
			this.name = ns;
		}

		// Token: 0x040009D6 RID: 2518
		private readonly string name;
	}
}
