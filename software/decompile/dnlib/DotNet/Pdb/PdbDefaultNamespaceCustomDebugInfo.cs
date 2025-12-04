using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001DB RID: 475
	public sealed class PdbDefaultNamespaceCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x0004DC7D File Offset: 0x0004BE7D
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.DefaultNamespace;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x0004DC84 File Offset: 0x0004BE84
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.DefaultNamespace;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x0004DC8B File Offset: 0x0004BE8B
		// (set) Token: 0x060018DB RID: 6363 RVA: 0x0004DC93 File Offset: 0x0004BE93
		public string Namespace { get; set; }

		// Token: 0x060018DC RID: 6364 RVA: 0x0004DC9C File Offset: 0x0004BE9C
		public PdbDefaultNamespaceCustomDebugInfo()
		{
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x0004DCA4 File Offset: 0x0004BEA4
		public PdbDefaultNamespaceCustomDebugInfo(string defaultNamespace)
		{
			this.Namespace = defaultNamespace;
		}
	}
}
