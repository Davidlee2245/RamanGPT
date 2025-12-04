using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001EB RID: 491
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbImportType : PdbImport
	{
		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x0004E1A3 File Offset: 0x0004C3A3
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.ImportType;
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x0004E1A6 File Offset: 0x0004C3A6
		// (set) Token: 0x0600193B RID: 6459 RVA: 0x0004E1AE File Offset: 0x0004C3AE
		public ITypeDefOrRef TargetType { get; set; }

		// Token: 0x0600193C RID: 6460 RVA: 0x0004E1B7 File Offset: 0x0004C3B7
		public PdbImportType()
		{
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x0004E1BF File Offset: 0x0004C3BF
		public PdbImportType(ITypeDefOrRef targetType)
		{
			this.TargetType = targetType;
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x0004E1CE File Offset: 0x0004C3CE
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x0004E1D0 File Offset: 0x0004C3D0
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1}", this.Kind, this.TargetType);
		}
	}
}
