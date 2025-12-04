using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001EC RID: 492
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbImportXmlNamespace : PdbImport
	{
		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001940 RID: 6464 RVA: 0x0004E1ED File Offset: 0x0004C3ED
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.ImportXmlNamespace;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x0004E1F0 File Offset: 0x0004C3F0
		// (set) Token: 0x06001942 RID: 6466 RVA: 0x0004E1F8 File Offset: 0x0004C3F8
		public string Alias { get; set; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x0004E201 File Offset: 0x0004C401
		// (set) Token: 0x06001944 RID: 6468 RVA: 0x0004E209 File Offset: 0x0004C409
		public string TargetNamespace { get; set; }

		// Token: 0x06001945 RID: 6469 RVA: 0x0004E212 File Offset: 0x0004C412
		public PdbImportXmlNamespace()
		{
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x0004E21A File Offset: 0x0004C41A
		public PdbImportXmlNamespace(string alias, string targetNamespace)
		{
			this.Alias = alias;
			this.TargetNamespace = targetNamespace;
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x0004E230 File Offset: 0x0004C430
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x0004E232 File Offset: 0x0004C432
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1} = {2}", this.Kind, this.Alias, this.TargetNamespace);
		}
	}
}
