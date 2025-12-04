using System;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x0200021D RID: 541
	internal sealed class SymbolVariableImpl : SymbolVariable
	{
		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x00054FB9 File Offset: 0x000531B9
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x00054FC1 File Offset: 0x000531C1
		public override PdbLocalAttributes Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x00054FC9 File Offset: 0x000531C9
		public override int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x00054FD1 File Offset: 0x000531D1
		public override PdbCustomDebugInfo[] CustomDebugInfos
		{
			get
			{
				return this.customDebugInfos;
			}
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00054FD9 File Offset: 0x000531D9
		public SymbolVariableImpl(string name, PdbLocalAttributes attributes, int index, PdbCustomDebugInfo[] customDebugInfos)
		{
			this.name = name;
			this.attributes = attributes;
			this.index = index;
			this.customDebugInfos = customDebugInfos;
		}

		// Token: 0x040009BA RID: 2490
		private readonly string name;

		// Token: 0x040009BB RID: 2491
		private readonly PdbLocalAttributes attributes;

		// Token: 0x040009BC RID: 2492
		private readonly int index;

		// Token: 0x040009BD RID: 2493
		private readonly PdbCustomDebugInfo[] customDebugInfos;
	}
}
