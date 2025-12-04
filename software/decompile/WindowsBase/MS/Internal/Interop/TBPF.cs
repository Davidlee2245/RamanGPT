using System;

namespace MS.Internal.Interop
{
	// Token: 0x020000A0 RID: 160
	[Flags]
	internal enum TBPF
	{
		// Token: 0x04000AD4 RID: 2772
		NOPROGRESS = 0,
		// Token: 0x04000AD5 RID: 2773
		INDETERMINATE = 1,
		// Token: 0x04000AD6 RID: 2774
		NORMAL = 2,
		// Token: 0x04000AD7 RID: 2775
		ERROR = 4,
		// Token: 0x04000AD8 RID: 2776
		PAUSED = 8
	}
}
