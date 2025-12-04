using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb.Symbols
{
	// Token: 0x02000207 RID: 519
	public abstract class SymbolMethod
	{
		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06001A20 RID: 6688
		public abstract int Token { get; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06001A21 RID: 6689
		public abstract SymbolScope RootScope { get; }

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001A22 RID: 6690
		public abstract IList<SymbolSequencePoint> SequencePoints { get; }

		// Token: 0x06001A23 RID: 6691
		public abstract void GetCustomDebugInfos(MethodDef method, CilBody body, IList<PdbCustomDebugInfo> result);
	}
}
