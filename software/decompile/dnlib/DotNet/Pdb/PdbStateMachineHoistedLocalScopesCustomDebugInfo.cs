using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D1 RID: 465
	public sealed class PdbStateMachineHoistedLocalScopesCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x0004D989 File Offset: 0x0004BB89
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.StateMachineHoistedLocalScopes;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x0004D98C File Offset: 0x0004BB8C
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.StateMachineHoistedLocalScopes;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x0004D993 File Offset: 0x0004BB93
		public IList<StateMachineHoistedLocalScope> Scopes
		{
			get
			{
				return this.scopes;
			}
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x0004D99B File Offset: 0x0004BB9B
		public PdbStateMachineHoistedLocalScopesCustomDebugInfo()
		{
			this.scopes = new List<StateMachineHoistedLocalScope>();
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x0004D9AE File Offset: 0x0004BBAE
		public PdbStateMachineHoistedLocalScopesCustomDebugInfo(int capacity)
		{
			this.scopes = new List<StateMachineHoistedLocalScope>(capacity);
		}

		// Token: 0x040008D8 RID: 2264
		private readonly IList<StateMachineHoistedLocalScope> scopes;
	}
}
