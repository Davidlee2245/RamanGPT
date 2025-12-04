using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001CD RID: 461
	public sealed class PdbUsingGroupsCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x0004D8C7 File Offset: 0x0004BAC7
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.UsingGroups;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x0004D8CA File Offset: 0x0004BACA
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001889 RID: 6281 RVA: 0x0004D8D1 File Offset: 0x0004BAD1
		public IList<ushort> UsingCounts
		{
			get
			{
				return this.usingCounts;
			}
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x0004D8D9 File Offset: 0x0004BAD9
		public PdbUsingGroupsCustomDebugInfo()
		{
			this.usingCounts = new List<ushort>();
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x0004D8EC File Offset: 0x0004BAEC
		public PdbUsingGroupsCustomDebugInfo(int capacity)
		{
			this.usingCounts = new List<ushort>(capacity);
		}

		// Token: 0x040008D3 RID: 2259
		private readonly IList<ushort> usingCounts;
	}
}
