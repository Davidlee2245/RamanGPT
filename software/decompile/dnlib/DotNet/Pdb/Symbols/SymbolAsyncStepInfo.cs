using System;

namespace dnlib.DotNet.Pdb.Symbols
{
	// Token: 0x02000205 RID: 517
	public struct SymbolAsyncStepInfo
	{
		// Token: 0x06001A17 RID: 6679 RVA: 0x00051761 File Offset: 0x0004F961
		public SymbolAsyncStepInfo(uint yieldOffset, uint breakpointOffset, uint breakpointMethod)
		{
			this.YieldOffset = yieldOffset;
			this.BreakpointOffset = breakpointOffset;
			this.BreakpointMethod = breakpointMethod;
		}

		// Token: 0x0400096E RID: 2414
		public uint YieldOffset;

		// Token: 0x0400096F RID: 2415
		public uint BreakpointOffset;

		// Token: 0x04000970 RID: 2416
		public uint BreakpointMethod;
	}
}
