using System;
using System.Runtime.InteropServices;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200023B RID: 571
	internal struct LsTbd
	{
		// Token: 0x040010FC RID: 4348
		public LsKTab lskt;

		// Token: 0x040010FD RID: 4349
		public int ur;

		// Token: 0x040010FE RID: 4350
		[MarshalAs(UnmanagedType.U2)]
		public char wchTabLeader;

		// Token: 0x040010FF RID: 4351
		[MarshalAs(UnmanagedType.U2)]
		public char wchCharTab;
	}
}
