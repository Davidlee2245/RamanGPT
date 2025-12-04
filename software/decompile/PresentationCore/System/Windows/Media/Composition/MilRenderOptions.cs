using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x020006E4 RID: 1764
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct MilRenderOptions
	{
		// Token: 0x04002B6B RID: 11115
		internal MilRenderOptionFlags Flags;

		// Token: 0x04002B6C RID: 11116
		internal EdgeMode EdgeMode;

		// Token: 0x04002B6D RID: 11117
		internal MilCompositingMode CompositingMode;

		// Token: 0x04002B6E RID: 11118
		internal BitmapScalingMode BitmapScalingMode;

		// Token: 0x04002B6F RID: 11119
		internal ClearTypeHint ClearTypeHint;

		// Token: 0x04002B70 RID: 11120
		internal TextRenderingMode TextRenderingMode;

		// Token: 0x04002B71 RID: 11121
		internal TextHintingMode TextHintingMode;
	}
}
