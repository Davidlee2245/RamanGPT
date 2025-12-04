using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x0200021A RID: 538
	internal sealed class SymbolMethodImpl : SymbolMethod
	{
		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x00054B67 File Offset: 0x00052D67
		public override int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x00054B6F File Offset: 0x00052D6F
		public override SymbolScope RootScope
		{
			get
			{
				return this.rootScope;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x00054B77 File Offset: 0x00052D77
		public override IList<SymbolSequencePoint> SequencePoints
		{
			get
			{
				return this.sequencePoints;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001AA6 RID: 6822 RVA: 0x00054B7F File Offset: 0x00052D7F
		public int KickoffMethod
		{
			get
			{
				return this.kickoffMethod;
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x00054B87 File Offset: 0x00052D87
		public SymbolMethodImpl(PortablePdbReader reader, int token, SymbolScope rootScope, SymbolSequencePoint[] sequencePoints, int kickoffMethod)
		{
			this.reader = reader;
			this.token = token;
			this.rootScope = rootScope;
			this.sequencePoints = sequencePoints;
			this.kickoffMethod = kickoffMethod;
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00054BB4 File Offset: 0x00052DB4
		public override void GetCustomDebugInfos(MethodDef method, CilBody body, IList<PdbCustomDebugInfo> result)
		{
			this.reader.GetCustomDebugInfos(this, method, body, result);
		}

		// Token: 0x040009A9 RID: 2473
		private readonly PortablePdbReader reader;

		// Token: 0x040009AA RID: 2474
		private readonly int token;

		// Token: 0x040009AB RID: 2475
		private readonly SymbolScope rootScope;

		// Token: 0x040009AC RID: 2476
		private readonly SymbolSequencePoint[] sequencePoints;

		// Token: 0x040009AD RID: 2477
		private readonly int kickoffMethod;
	}
}
