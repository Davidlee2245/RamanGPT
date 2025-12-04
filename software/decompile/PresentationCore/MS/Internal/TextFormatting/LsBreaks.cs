using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200021D RID: 541
	internal struct LsBreaks
	{
		// Token: 0x0400101D RID: 4125
		public int cBreaks;

		// Token: 0x0400101E RID: 4126
		public unsafe LsLInfo* plslinfoArray;

		// Token: 0x0400101F RID: 4127
		public unsafe IntPtr* plinepenaltyArray;

		// Token: 0x04001020 RID: 4128
		public unsafe IntPtr* pplolineArray;
	}
}
