using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D3 RID: 467
	public sealed class PdbDynamicLocalsCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x0004D9F4 File Offset: 0x0004BBF4
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.DynamicLocals;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060018A6 RID: 6310 RVA: 0x0004D9F7 File Offset: 0x0004BBF7
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x0004D9FE File Offset: 0x0004BBFE
		public IList<PdbDynamicLocal> Locals
		{
			get
			{
				return this.locals;
			}
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0004DA06 File Offset: 0x0004BC06
		public PdbDynamicLocalsCustomDebugInfo()
		{
			this.locals = new List<PdbDynamicLocal>();
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x0004DA19 File Offset: 0x0004BC19
		public PdbDynamicLocalsCustomDebugInfo(int capacity)
		{
			this.locals = new List<PdbDynamicLocal>(capacity);
		}

		// Token: 0x040008DA RID: 2266
		private readonly IList<PdbDynamicLocal> locals;
	}
}
