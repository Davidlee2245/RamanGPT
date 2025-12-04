using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005E7 RID: 1511
	[StructLayout(LayoutKind.Explicit)]
	internal struct MIL_PATHFIGURE
	{
		// Token: 0x04002731 RID: 10033
		[FieldOffset(0)]
		internal uint BackSize;

		// Token: 0x04002732 RID: 10034
		[FieldOffset(4)]
		internal MilPathFigureFlags Flags;

		// Token: 0x04002733 RID: 10035
		[FieldOffset(8)]
		internal uint Count;

		// Token: 0x04002734 RID: 10036
		[FieldOffset(12)]
		internal uint Size;

		// Token: 0x04002735 RID: 10037
		[FieldOffset(16)]
		internal Point StartPoint;

		// Token: 0x04002736 RID: 10038
		[FieldOffset(32)]
		internal uint OffsetToLastSegment;

		// Token: 0x04002737 RID: 10039
		[FieldOffset(36)]
		internal uint ForcePacking;
	}
}
