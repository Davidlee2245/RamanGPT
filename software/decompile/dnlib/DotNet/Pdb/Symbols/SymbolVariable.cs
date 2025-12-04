using System;

namespace dnlib.DotNet.Pdb.Symbols
{
	// Token: 0x0200020C RID: 524
	public abstract class SymbolVariable
	{
		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06001A3B RID: 6715
		public abstract string Name { get; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001A3C RID: 6716
		public abstract PdbLocalAttributes Attributes { get; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001A3D RID: 6717
		public abstract int Index { get; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001A3E RID: 6718
		public abstract PdbCustomDebugInfo[] CustomDebugInfos { get; }
	}
}
