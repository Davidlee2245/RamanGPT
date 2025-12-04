using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x020008E9 RID: 2281
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct MilGraphicsAccelerationAssessment
	{
		// Token: 0x040031C8 RID: 12744
		internal uint VideoMemoryBandwidth;

		// Token: 0x040031C9 RID: 12745
		internal uint VideoMemorySize;
	}
}
