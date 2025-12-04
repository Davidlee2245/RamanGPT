using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x02000118 RID: 280
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct UriHolder
	{
		// Token: 0x04000A55 RID: 2645
		internal Uri BaseUri;

		// Token: 0x04000A56 RID: 2646
		internal Uri OriginalUri;
	}
}
