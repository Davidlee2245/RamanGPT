using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x0200068D RID: 1677
	[StructLayout(LayoutKind.Explicit)]
	internal struct MIL_SEGMENT_BEZIER
	{
		// Token: 0x04002A26 RID: 10790
		[FieldOffset(0)]
		internal MIL_SEGMENT_TYPE Type;

		// Token: 0x04002A27 RID: 10791
		[FieldOffset(4)]
		internal MILCoreSegFlags Flags;

		// Token: 0x04002A28 RID: 10792
		[FieldOffset(8)]
		internal uint BackSize;

		// Token: 0x04002A29 RID: 10793
		[FieldOffset(12)]
		internal uint ForcePacking;

		// Token: 0x04002A2A RID: 10794
		[FieldOffset(16)]
		internal Point Point1;

		// Token: 0x04002A2B RID: 10795
		[FieldOffset(32)]
		internal Point Point2;

		// Token: 0x04002A2C RID: 10796
		[FieldOffset(48)]
		internal Point Point3;
	}
}
