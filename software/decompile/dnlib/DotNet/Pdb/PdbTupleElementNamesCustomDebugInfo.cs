using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D7 RID: 471
	public sealed class PdbTupleElementNamesCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x0004DB1C File Offset: 0x0004BD1C
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.TupleElementNames;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x0004DB1F File Offset: 0x0004BD1F
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x0004DB26 File Offset: 0x0004BD26
		public IList<PdbTupleElementNames> Names
		{
			get
			{
				return this.names;
			}
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0004DB2E File Offset: 0x0004BD2E
		public PdbTupleElementNamesCustomDebugInfo()
		{
			this.names = new List<PdbTupleElementNames>();
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x0004DB41 File Offset: 0x0004BD41
		public PdbTupleElementNamesCustomDebugInfo(int capacity)
		{
			this.names = new List<PdbTupleElementNames>(capacity);
		}

		// Token: 0x040008E0 RID: 2272
		private readonly IList<PdbTupleElementNames> names;
	}
}
