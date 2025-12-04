using System;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001E1 RID: 481
	public struct PdbAsyncStepInfo
	{
		// Token: 0x060018FF RID: 6399 RVA: 0x0004DDEA File Offset: 0x0004BFEA
		public PdbAsyncStepInfo(Instruction yieldInstruction, MethodDef breakpointMethod, Instruction breakpointInstruction)
		{
			this.YieldInstruction = yieldInstruction;
			this.BreakpointMethod = breakpointMethod;
			this.BreakpointInstruction = breakpointInstruction;
		}

		// Token: 0x040008F1 RID: 2289
		public Instruction YieldInstruction;

		// Token: 0x040008F2 RID: 2290
		public MethodDef BreakpointMethod;

		// Token: 0x040008F3 RID: 2291
		public Instruction BreakpointInstruction;
	}
}
