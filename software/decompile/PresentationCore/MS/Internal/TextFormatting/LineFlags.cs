using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000227 RID: 551
	[Flags]
	internal enum LineFlags
	{
		// Token: 0x0400109D RID: 4253
		None = 0,
		// Token: 0x0400109E RID: 4254
		BreakClassWide = 1,
		// Token: 0x0400109F RID: 4255
		BreakClassStrict = 2,
		// Token: 0x040010A0 RID: 4256
		BreakAlways = 4,
		// Token: 0x040010A1 RID: 4257
		MinMax = 8,
		// Token: 0x040010A2 RID: 4258
		KeepState = 16
	}
}
