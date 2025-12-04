using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001E9 RID: 489
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbImportNamespace : PdbImport
	{
		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x0004E0F1 File Offset: 0x0004C2F1
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.ImportNamespace;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x0004E0F4 File Offset: 0x0004C2F4
		// (set) Token: 0x0600192B RID: 6443 RVA: 0x0004E0FC File Offset: 0x0004C2FC
		public string TargetNamespace { get; set; }

		// Token: 0x0600192C RID: 6444 RVA: 0x0004E105 File Offset: 0x0004C305
		public PdbImportNamespace()
		{
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x0004E10D File Offset: 0x0004C30D
		public PdbImportNamespace(string targetNamespace)
		{
			this.TargetNamespace = targetNamespace;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x0004E11C File Offset: 0x0004C31C
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x0004E11E File Offset: 0x0004C31E
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1}", this.Kind, this.TargetNamespace);
		}
	}
}
