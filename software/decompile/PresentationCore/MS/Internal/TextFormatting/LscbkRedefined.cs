using System;
using System.Runtime.InteropServices;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200027E RID: 638
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct LscbkRedefined
	{
		// Token: 0x040011E7 RID: 4583
		public FetchRunRedefined pfnFetchRunRedefined;

		// Token: 0x040011E8 RID: 4584
		public GetGlyphsRedefined pfnGetGlyphsRedefined;

		// Token: 0x040011E9 RID: 4585
		public FetchLineProps pfnFetchLineProps;
	}
}
