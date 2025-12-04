using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001EF RID: 495
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbAliasNamespace : PdbImport
	{
		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x0004E307 File Offset: 0x0004C507
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.AliasNamespace;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x0004E30A File Offset: 0x0004C50A
		// (set) Token: 0x0600195B RID: 6491 RVA: 0x0004E312 File Offset: 0x0004C512
		public string Alias { get; set; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x0600195C RID: 6492 RVA: 0x0004E31B File Offset: 0x0004C51B
		// (set) Token: 0x0600195D RID: 6493 RVA: 0x0004E323 File Offset: 0x0004C523
		public string TargetNamespace { get; set; }

		// Token: 0x0600195E RID: 6494 RVA: 0x0004E32C File Offset: 0x0004C52C
		public PdbAliasNamespace()
		{
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x0004E334 File Offset: 0x0004C534
		public PdbAliasNamespace(string alias, string targetNamespace)
		{
			this.Alias = alias;
			this.TargetNamespace = targetNamespace;
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0004E34A File Offset: 0x0004C54A
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x0004E34C File Offset: 0x0004C54C
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1} = {2}", this.Kind, this.Alias, this.TargetNamespace);
		}
	}
}
