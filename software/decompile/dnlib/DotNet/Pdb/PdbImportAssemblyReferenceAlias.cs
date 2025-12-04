using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001ED RID: 493
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbImportAssemblyReferenceAlias : PdbImport
	{
		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x0004E255 File Offset: 0x0004C455
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.ImportAssemblyReferenceAlias;
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x0004E258 File Offset: 0x0004C458
		// (set) Token: 0x0600194B RID: 6475 RVA: 0x0004E260 File Offset: 0x0004C460
		public string Alias { get; set; }

		// Token: 0x0600194C RID: 6476 RVA: 0x0004E269 File Offset: 0x0004C469
		public PdbImportAssemblyReferenceAlias()
		{
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x0004E271 File Offset: 0x0004C471
		public PdbImportAssemblyReferenceAlias(string alias)
		{
			this.Alias = alias;
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x0004E280 File Offset: 0x0004C480
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x0004E282 File Offset: 0x0004C482
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1}", this.Kind, this.Alias);
		}
	}
}
