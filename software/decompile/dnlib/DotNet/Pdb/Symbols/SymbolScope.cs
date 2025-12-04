using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb.Symbols
{
	// Token: 0x0200020A RID: 522
	public abstract class SymbolScope
	{
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001A2F RID: 6703
		public abstract SymbolMethod Method { get; }

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001A30 RID: 6704
		public abstract SymbolScope Parent { get; }

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06001A31 RID: 6705
		public abstract int StartOffset { get; }

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001A32 RID: 6706
		public abstract int EndOffset { get; }

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001A33 RID: 6707
		public abstract IList<SymbolScope> Children { get; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001A34 RID: 6708
		public abstract IList<SymbolVariable> Locals { get; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001A35 RID: 6709
		public abstract IList<SymbolNamespace> Namespaces { get; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001A36 RID: 6710
		public abstract IList<PdbCustomDebugInfo> CustomDebugInfos { get; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06001A37 RID: 6711
		public abstract PdbImportScope ImportScope { get; }

		// Token: 0x06001A38 RID: 6712
		public abstract IList<PdbConstant> GetConstants(ModuleDef module, GenericParamContext gpContext);
	}
}
