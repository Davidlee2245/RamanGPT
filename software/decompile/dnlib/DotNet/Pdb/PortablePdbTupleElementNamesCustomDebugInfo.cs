using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D9 RID: 473
	public sealed class PortablePdbTupleElementNamesCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x0004DC06 File Offset: 0x0004BE06
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.TupleElementNames_PortablePdb;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x0004DC0D File Offset: 0x0004BE0D
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.TupleElementNames;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x0004DC14 File Offset: 0x0004BE14
		public IList<string> Names
		{
			get
			{
				return this.names;
			}
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x0004DC1C File Offset: 0x0004BE1C
		public PortablePdbTupleElementNamesCustomDebugInfo()
		{
			this.names = new List<string>();
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x0004DC2F File Offset: 0x0004BE2F
		public PortablePdbTupleElementNamesCustomDebugInfo(int capacity)
		{
			this.names = new List<string>(capacity);
		}

		// Token: 0x040008E6 RID: 2278
		private readonly IList<string> names;
	}
}
