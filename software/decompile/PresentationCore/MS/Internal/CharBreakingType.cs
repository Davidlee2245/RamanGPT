using System;

namespace MS.Internal
{
	// Token: 0x02000108 RID: 264
	internal enum CharBreakingType : byte
	{
		// Token: 0x040007CE RID: 1998
		NoBreak,
		// Token: 0x040007CF RID: 1999
		ControlBreak,
		// Token: 0x040007D0 RID: 2000
		DigitBreak,
		// Token: 0x040007D1 RID: 2001
		PairMirrorBreak = 4,
		// Token: 0x040007D2 RID: 2002
		SingleMirrorBreak = 8
	}
}
