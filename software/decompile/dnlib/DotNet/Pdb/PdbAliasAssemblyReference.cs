using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001EE RID: 494
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbAliasAssemblyReference : PdbImport
	{
		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x0004E29F File Offset: 0x0004C49F
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.AliasAssemblyReference;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x0004E2A2 File Offset: 0x0004C4A2
		// (set) Token: 0x06001952 RID: 6482 RVA: 0x0004E2AA File Offset: 0x0004C4AA
		public string Alias { get; set; }

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x0004E2B3 File Offset: 0x0004C4B3
		// (set) Token: 0x06001954 RID: 6484 RVA: 0x0004E2BB File Offset: 0x0004C4BB
		public AssemblyRef TargetAssembly { get; set; }

		// Token: 0x06001955 RID: 6485 RVA: 0x0004E2C4 File Offset: 0x0004C4C4
		public PdbAliasAssemblyReference()
		{
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x0004E2CC File Offset: 0x0004C4CC
		public PdbAliasAssemblyReference(string alias, AssemblyRef targetAssembly)
		{
			this.Alias = alias;
			this.TargetAssembly = targetAssembly;
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0004E2E2 File Offset: 0x0004C4E2
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0004E2E4 File Offset: 0x0004C4E4
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1} = {2}", this.Kind, this.Alias, this.TargetAssembly);
		}
	}
}
