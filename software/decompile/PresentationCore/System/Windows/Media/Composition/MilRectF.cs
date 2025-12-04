using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x020006F3 RID: 1779
	[StructLayout(LayoutKind.Explicit)]
	internal struct MilRectF
	{
		// Token: 0x04002BAD RID: 11181
		[FieldOffset(0)]
		internal float _left;

		// Token: 0x04002BAE RID: 11182
		[FieldOffset(4)]
		internal float _top;

		// Token: 0x04002BAF RID: 11183
		[FieldOffset(8)]
		internal float _right;

		// Token: 0x04002BB0 RID: 11184
		[FieldOffset(12)]
		internal float _bottom;
	}
}
