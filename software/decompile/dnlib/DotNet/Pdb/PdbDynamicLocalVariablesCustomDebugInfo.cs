using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001DC RID: 476
	public sealed class PdbDynamicLocalVariablesCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x0004DCB3 File Offset: 0x0004BEB3
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.DynamicLocalVariables;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x0004DCBA File Offset: 0x0004BEBA
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.DynamicLocalVariables;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060018E0 RID: 6368 RVA: 0x0004DCC1 File Offset: 0x0004BEC1
		// (set) Token: 0x060018E1 RID: 6369 RVA: 0x0004DCC9 File Offset: 0x0004BEC9
		public bool[] Flags { get; set; }

		// Token: 0x060018E2 RID: 6370 RVA: 0x0004DCD2 File Offset: 0x0004BED2
		public PdbDynamicLocalVariablesCustomDebugInfo()
		{
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x0004DCDA File Offset: 0x0004BEDA
		public PdbDynamicLocalVariablesCustomDebugInfo(bool[] flags)
		{
			this.Flags = flags;
		}
	}
}
