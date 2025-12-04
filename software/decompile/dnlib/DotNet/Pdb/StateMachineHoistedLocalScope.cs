using System;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D0 RID: 464
	public struct StateMachineHoistedLocalScope
	{
		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x0004D964 File Offset: 0x0004BB64
		public readonly bool IsSynthesizedLocal
		{
			get
			{
				return this.Start == null && this.End == null;
			}
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x0004D979 File Offset: 0x0004BB79
		public StateMachineHoistedLocalScope(Instruction start, Instruction end)
		{
			this.Start = start;
			this.End = end;
		}

		// Token: 0x040008D6 RID: 2262
		public Instruction Start;

		// Token: 0x040008D7 RID: 2263
		public Instruction End;
	}
}
