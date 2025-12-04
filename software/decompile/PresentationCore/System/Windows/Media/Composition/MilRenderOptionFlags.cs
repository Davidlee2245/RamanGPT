using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x020006E5 RID: 1765
	[Flags]
	internal enum MilRenderOptionFlags
	{
		// Token: 0x04002B73 RID: 11123
		BitmapScalingMode = 1,
		// Token: 0x04002B74 RID: 11124
		EdgeMode = 2,
		// Token: 0x04002B75 RID: 11125
		CompositingMode = 4,
		// Token: 0x04002B76 RID: 11126
		ClearTypeHint = 8,
		// Token: 0x04002B77 RID: 11127
		TextRenderingMode = 16,
		// Token: 0x04002B78 RID: 11128
		TextHintingMode = 32,
		// Token: 0x04002B79 RID: 11129
		Last = 33,
		// Token: 0x04002B7A RID: 11130
		FORCE_DWORD = -1
	}
}
