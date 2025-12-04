using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005E8 RID: 1512
	[StructLayout(LayoutKind.Explicit)]
	internal struct MIL_SEGMENT_POLY
	{
		// Token: 0x04002738 RID: 10040
		[FieldOffset(0)]
		internal MIL_SEGMENT_TYPE Type;

		// Token: 0x04002739 RID: 10041
		[FieldOffset(4)]
		internal MILCoreSegFlags Flags;

		// Token: 0x0400273A RID: 10042
		[FieldOffset(8)]
		internal uint BackSize;

		// Token: 0x0400273B RID: 10043
		[FieldOffset(12)]
		internal uint Count;
	}
}
