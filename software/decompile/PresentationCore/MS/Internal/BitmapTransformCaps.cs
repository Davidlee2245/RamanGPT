using System;
using System.Runtime.InteropServices;

namespace MS.Internal
{
	// Token: 0x02000098 RID: 152
	internal struct BitmapTransformCaps
	{
		// Token: 0x040003B3 RID: 947
		private int nSize;

		// Token: 0x040003B4 RID: 948
		private int cMinInputs;

		// Token: 0x040003B5 RID: 949
		private int cMaxInputs;

		// Token: 0x040003B6 RID: 950
		[MarshalAs(UnmanagedType.Bool)]
		private bool fSupportMultiFormat;

		// Token: 0x040003B7 RID: 951
		[MarshalAs(UnmanagedType.Bool)]
		private bool fAuxiliaryData;

		// Token: 0x040003B8 RID: 952
		[MarshalAs(UnmanagedType.Bool)]
		private bool fSupportMultiOutput;

		// Token: 0x040003B9 RID: 953
		[MarshalAs(UnmanagedType.Bool)]
		private bool fSupportBanding;

		// Token: 0x040003BA RID: 954
		[MarshalAs(UnmanagedType.Bool)]
		private bool fSupportMultiResolution;
	}
}
