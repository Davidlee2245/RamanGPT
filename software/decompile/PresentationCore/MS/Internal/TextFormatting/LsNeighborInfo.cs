using System;
using System.Runtime.InteropServices;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200026B RID: 619
	internal struct LsNeighborInfo
	{
		// Token: 0x04001177 RID: 4471
		public uint fNeighborIsPresent;

		// Token: 0x04001178 RID: 4472
		public uint fNeighborIsText;

		// Token: 0x04001179 RID: 4473
		public Plsrun plsrun;

		// Token: 0x0400117A RID: 4474
		[MarshalAs(UnmanagedType.U2)]
		public char wch;

		// Token: 0x0400117B RID: 4475
		public uint fGlyphBased;

		// Token: 0x0400117C RID: 4476
		public ushort chprop;

		// Token: 0x0400117D RID: 4477
		public ushort gindex;

		// Token: 0x0400117E RID: 4478
		public uint gprop;
	}
}
