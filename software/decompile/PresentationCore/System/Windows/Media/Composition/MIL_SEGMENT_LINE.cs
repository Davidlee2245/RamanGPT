using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x0200068C RID: 1676
	[StructLayout(LayoutKind.Explicit)]
	internal struct MIL_SEGMENT_LINE
	{
		// Token: 0x04002A21 RID: 10785
		[FieldOffset(0)]
		internal MIL_SEGMENT_TYPE Type;

		// Token: 0x04002A22 RID: 10786
		[FieldOffset(4)]
		internal MILCoreSegFlags Flags;

		// Token: 0x04002A23 RID: 10787
		[FieldOffset(8)]
		internal uint BackSize;

		// Token: 0x04002A24 RID: 10788
		[FieldOffset(12)]
		internal uint ForcePacking;

		// Token: 0x04002A25 RID: 10789
		[FieldOffset(16)]
		internal Point Point;
	}
}
