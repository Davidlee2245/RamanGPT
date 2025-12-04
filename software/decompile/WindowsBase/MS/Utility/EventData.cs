using System;
using System.Runtime.InteropServices;

namespace MS.Utility
{
	// Token: 0x02000028 RID: 40
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	internal struct EventData
	{
		// Token: 0x04000808 RID: 2056
		[FieldOffset(0)]
		internal ulong Ptr;

		// Token: 0x04000809 RID: 2057
		[FieldOffset(8)]
		internal uint Size;

		// Token: 0x0400080A RID: 2058
		[FieldOffset(12)]
		internal uint Reserved;
	}
}
