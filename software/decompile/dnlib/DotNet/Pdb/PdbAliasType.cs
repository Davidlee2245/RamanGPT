using System;
using System.Diagnostics;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001F1 RID: 497
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	public sealed class PdbAliasType : PdbImport
	{
		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x0004E407 File Offset: 0x0004C607
		public sealed override PdbImportDefinitionKind Kind
		{
			get
			{
				return PdbImportDefinitionKind.AliasType;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x0004E40A File Offset: 0x0004C60A
		// (set) Token: 0x0600196F RID: 6511 RVA: 0x0004E412 File Offset: 0x0004C612
		public string Alias { get; set; }

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x0004E41B File Offset: 0x0004C61B
		// (set) Token: 0x06001971 RID: 6513 RVA: 0x0004E423 File Offset: 0x0004C623
		public ITypeDefOrRef TargetType { get; set; }

		// Token: 0x06001972 RID: 6514 RVA: 0x0004E42C File Offset: 0x0004C62C
		public PdbAliasType()
		{
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x0004E434 File Offset: 0x0004C634
		public PdbAliasType(string alias, ITypeDefOrRef targetType)
		{
			this.Alias = alias;
			this.TargetType = targetType;
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x0004E44A File Offset: 0x0004C64A
		internal sealed override void PreventNewClasses()
		{
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x0004E44C File Offset: 0x0004C64C
		private string GetDebuggerString()
		{
			return string.Format("{0}: {1} = {2}", this.Kind, this.Alias, this.TargetType);
		}
	}
}
