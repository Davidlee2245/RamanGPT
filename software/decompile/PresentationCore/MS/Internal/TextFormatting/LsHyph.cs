using System;
using System.Runtime.InteropServices;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200023F RID: 575
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct LsHyph
	{
		// Token: 0x0400110F RID: 4367
		public LsKysr kysr;

		// Token: 0x04001110 RID: 4368
		public char wchYsr;

		// Token: 0x04001111 RID: 4369
		public char wchYsr2;

		// Token: 0x04001112 RID: 4370
		public LsHyphenQuality lshq;
	}
}
