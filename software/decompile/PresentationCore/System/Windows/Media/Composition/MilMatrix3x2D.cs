using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x02000016 RID: 22
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct MilMatrix3x2D
	{
		// Token: 0x0400003E RID: 62
		internal double S_11;

		// Token: 0x0400003F RID: 63
		internal double S_12;

		// Token: 0x04000040 RID: 64
		internal double S_21;

		// Token: 0x04000041 RID: 65
		internal double S_22;

		// Token: 0x04000042 RID: 66
		internal double DX;

		// Token: 0x04000043 RID: 67
		internal double DY;
	}
}
