using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005EB RID: 1515
	[StructLayout(LayoutKind.Explicit)]
	internal struct MIL_SEGMENT_ARC
	{
		// Token: 0x0400274E RID: 10062
		[FieldOffset(0)]
		internal MIL_SEGMENT_TYPE Type;

		// Token: 0x0400274F RID: 10063
		[FieldOffset(4)]
		internal MILCoreSegFlags Flags;

		// Token: 0x04002750 RID: 10064
		[FieldOffset(8)]
		internal uint BackSize;

		// Token: 0x04002751 RID: 10065
		[FieldOffset(12)]
		internal uint LargeArc;

		// Token: 0x04002752 RID: 10066
		[FieldOffset(16)]
		internal Point Point;

		// Token: 0x04002753 RID: 10067
		[FieldOffset(32)]
		internal Size Size;

		// Token: 0x04002754 RID: 10068
		[FieldOffset(48)]
		internal double XRotation;

		// Token: 0x04002755 RID: 10069
		[FieldOffset(56)]
		internal uint Sweep;

		// Token: 0x04002756 RID: 10070
		[FieldOffset(60)]
		internal uint ForcePacking;
	}
}
