using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x02000015 RID: 21
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct MIL_PEN_DATA
	{
		// Token: 0x04000036 RID: 54
		internal double Thickness;

		// Token: 0x04000037 RID: 55
		internal double MiterLimit;

		// Token: 0x04000038 RID: 56
		internal double DashOffset;

		// Token: 0x04000039 RID: 57
		internal MIL_PEN_CAP StartLineCap;

		// Token: 0x0400003A RID: 58
		internal MIL_PEN_CAP EndLineCap;

		// Token: 0x0400003B RID: 59
		internal MIL_PEN_CAP DashCap;

		// Token: 0x0400003C RID: 60
		internal MIL_PEN_JOIN LineJoin;

		// Token: 0x0400003D RID: 61
		internal uint DashArraySize;
	}
}
