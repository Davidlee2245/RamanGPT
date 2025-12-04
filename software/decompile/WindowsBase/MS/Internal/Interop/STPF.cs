using System;

namespace MS.Internal.Interop
{
	// Token: 0x0200009E RID: 158
	[Flags]
	internal enum STPF
	{
		// Token: 0x04000AC8 RID: 2760
		NONE = 0,
		// Token: 0x04000AC9 RID: 2761
		USEAPPTHUMBNAILALWAYS = 1,
		// Token: 0x04000ACA RID: 2762
		USEAPPTHUMBNAILWHENACTIVE = 2,
		// Token: 0x04000ACB RID: 2763
		USEAPPPEEKALWAYS = 4,
		// Token: 0x04000ACC RID: 2764
		USEAPPPEEKWHENACTIVE = 8
	}
}
