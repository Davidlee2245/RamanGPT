using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001EA RID: 490
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbImportAssemblyNamespace : PdbImport
	{
		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x0004E13B File Offset: 0x0004C33B
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.ImportAssemblyNamespace;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001931 RID: 6449 RVA: 0x0004E13E File Offset: 0x0004C33E
		// (set) Token: 0x06001932 RID: 6450 RVA: 0x0004E146 File Offset: 0x0004C346
		public AssemblyRef TargetAssembly { get; set; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x0004E14F File Offset: 0x0004C34F
		// (set) Token: 0x06001934 RID: 6452 RVA: 0x0004E157 File Offset: 0x0004C357
		public string TargetNamespace { get; set; }

		// Token: 0x06001935 RID: 6453 RVA: 0x0004E160 File Offset: 0x0004C360
		public PdbImportAssemblyNamespace()
		{
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x0004E168 File Offset: 0x0004C368
		public PdbImportAssemblyNamespace(AssemblyRef targetAssembly, string targetNamespace)
		{
			this.TargetAssembly = targetAssembly;
			this.TargetNamespace = targetNamespace;
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x0004E17E File Offset: 0x0004C37E
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x0004E180 File Offset: 0x0004C380
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1} {2}", this.Kind, this.TargetAssembly, this.TargetNamespace);
		}
	}
}
