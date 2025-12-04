using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001F0 RID: 496
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbAliasAssemblyNamespace : PdbImport
	{
		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x0004E36F File Offset: 0x0004C56F
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.AliasAssemblyNamespace;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001963 RID: 6499 RVA: 0x0004E372 File Offset: 0x0004C572
		// (set) Token: 0x06001964 RID: 6500 RVA: 0x0004E37A File Offset: 0x0004C57A
		public string Alias { get; set; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001965 RID: 6501 RVA: 0x0004E383 File Offset: 0x0004C583
		// (set) Token: 0x06001966 RID: 6502 RVA: 0x0004E38B File Offset: 0x0004C58B
		public AssemblyRef TargetAssembly { get; set; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x0004E394 File Offset: 0x0004C594
		// (set) Token: 0x06001968 RID: 6504 RVA: 0x0004E39C File Offset: 0x0004C59C
		public string TargetNamespace { get; set; }

		// Token: 0x06001969 RID: 6505 RVA: 0x0004E3A5 File Offset: 0x0004C5A5
		public PdbAliasAssemblyNamespace()
		{
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0004E3AD File Offset: 0x0004C5AD
		public PdbAliasAssemblyNamespace(string alias, AssemblyRef targetAssembly, string targetNamespace)
		{
			this.Alias = alias;
			this.TargetAssembly = targetAssembly;
			this.TargetNamespace = targetNamespace;
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x0004E3CA File Offset: 0x0004C5CA
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x0004E3CC File Offset: 0x0004C5CC
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1} = {2} {3}", new object[]
			{
				this.Kind,
				this.Alias,
				this.TargetAssembly,
				this.TargetNamespace
			});
		}
	}
}
