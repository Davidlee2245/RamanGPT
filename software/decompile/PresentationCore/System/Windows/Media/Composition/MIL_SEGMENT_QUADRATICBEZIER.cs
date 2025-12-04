using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x0200068E RID: 1678
	[StructLayout(LayoutKind.Explicit)]
	internal struct MIL_SEGMENT_QUADRATICBEZIER
	{
		// Token: 0x04002A2D RID: 10797
		[FieldOffset(0)]
		internal MIL_SEGMENT_TYPE Type;

		// Token: 0x04002A2E RID: 10798
		[FieldOffset(4)]
		internal MILCoreSegFlags Flags;

		// Token: 0x04002A2F RID: 10799
		[FieldOffset(8)]
		internal uint BackSize;

		// Token: 0x04002A30 RID: 10800
		[FieldOffset(12)]
		internal uint ForcePacking;

		// Token: 0x04002A31 RID: 10801
		[FieldOffset(16)]
		internal Point Point1;

		// Token: 0x04002A32 RID: 10802
		[FieldOffset(32)]
		internal Point Point2;
	}
}
