using System;
using System.Collections.Generic;
using System.Diagnostics;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001F7 RID: 503
	[DebuggerDisplay("{Start} - {End}")]
	public sealed class PdbScope : IHasCustomDebugInformation
	{
		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001992 RID: 6546 RVA: 0x0004E713 File Offset: 0x0004C913
		// (set) Token: 0x06001993 RID: 6547 RVA: 0x0004E71B File Offset: 0x0004C91B
		public Instruction Start { get; set; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001994 RID: 6548 RVA: 0x0004E724 File Offset: 0x0004C924
		// (set) Token: 0x06001995 RID: 6549 RVA: 0x0004E72C File Offset: 0x0004C92C
		public Instruction End { get; set; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001996 RID: 6550 RVA: 0x0004E735 File Offset: 0x0004C935
		public IList<PdbScope> Scopes
		{
			get
			{
				return this.scopes;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x0004E73D File Offset: 0x0004C93D
		public bool HasScopes
		{
			get
			{
				return this.scopes.Count > 0;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x0004E74D File Offset: 0x0004C94D
		public IList<PdbLocal> Variables
		{
			get
			{
				return this.locals;
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x0004E755 File Offset: 0x0004C955
		public bool HasVariables
		{
			get
			{
				return this.locals.Count > 0;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x0004E765 File Offset: 0x0004C965
		public IList<string> Namespaces
		{
			get
			{
				return this.namespaces;
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x0004E76D File Offset: 0x0004C96D
		public bool HasNamespaces
		{
			get
			{
				return this.namespaces.Count > 0;
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x0004E77D File Offset: 0x0004C97D
		// (set) Token: 0x0600199D RID: 6557 RVA: 0x0004E785 File Offset: 0x0004C985
		public PdbImportScope ImportScope { get; set; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x0004E78E File Offset: 0x0004C98E
		public IList<PdbConstant> Constants
		{
			get
			{
				return this.constants;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x0004E796 File Offset: 0x0004C996
		public bool HasConstants
		{
			get
			{
				return this.constants.Count > 0;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x0004E7A6 File Offset: 0x0004C9A6
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 23;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x0004E7AA File Offset: 0x0004C9AA
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x060019A2 RID: 6562 RVA: 0x0004E7BA File Offset: 0x0004C9BA
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				return this.customDebugInfos;
			}
		}

		// Token: 0x04000934 RID: 2356
		private readonly IList<PdbScope> scopes = new List<PdbScope>();

		// Token: 0x04000935 RID: 2357
		private readonly IList<PdbLocal> locals = new List<PdbLocal>();

		// Token: 0x04000936 RID: 2358
		private readonly IList<string> namespaces = new List<string>();

		// Token: 0x04000937 RID: 2359
		private readonly IList<PdbConstant> constants = new List<PdbConstant>();

		// Token: 0x0400093B RID: 2363
		private readonly IList<PdbCustomDebugInfo> customDebugInfos = new List<PdbCustomDebugInfo>();
	}
}
