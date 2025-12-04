using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media.Composition
{
	// Token: 0x0200068B RID: 1675
	[StructLayout(LayoutKind.Explicit)]
	internal struct MIL_SEGMENT
	{
		// Token: 0x04002A1E RID: 10782
		[FieldOffset(0)]
		internal MIL_SEGMENT_TYPE Type;

		// Token: 0x04002A1F RID: 10783
		[FieldOffset(4)]
		internal MILCoreSegFlags Flags;

		// Token: 0x04002A20 RID: 10784
		[FieldOffset(8)]
		internal uint BackSize;
	}
}
