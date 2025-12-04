using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005E6 RID: 1510
	[StructLayout(LayoutKind.Explicit)]
	internal struct MIL_PATHGEOMETRY
	{
		// Token: 0x0400272C RID: 10028
		[FieldOffset(0)]
		internal uint Size;

		// Token: 0x0400272D RID: 10029
		[FieldOffset(4)]
		internal MilPathGeometryFlags Flags;

		// Token: 0x0400272E RID: 10030
		[FieldOffset(8)]
		internal MilRectD Bounds;

		// Token: 0x0400272F RID: 10031
		[FieldOffset(40)]
		internal uint FigureCount;

		// Token: 0x04002730 RID: 10032
		[FieldOffset(44)]
		internal uint ForcePacking;
	}
}
