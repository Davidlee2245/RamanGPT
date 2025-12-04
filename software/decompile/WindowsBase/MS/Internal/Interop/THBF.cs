using System;

namespace MS.Internal.Interop
{
	// Token: 0x020000A2 RID: 162
	[Flags]
	internal enum THBF : uint
	{
		// Token: 0x04000ADF RID: 2783
		ENABLED = 0U,
		// Token: 0x04000AE0 RID: 2784
		DISABLED = 1U,
		// Token: 0x04000AE1 RID: 2785
		DISMISSONCLICK = 2U,
		// Token: 0x04000AE2 RID: 2786
		NOBACKGROUND = 4U,
		// Token: 0x04000AE3 RID: 2787
		HIDDEN = 8U,
		// Token: 0x04000AE4 RID: 2788
		NONINTERACTIVE = 16U
	}
}
