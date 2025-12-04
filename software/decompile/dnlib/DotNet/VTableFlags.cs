using System;

namespace dnlib.DotNet
{
	// Token: 0x0200015E RID: 350
	[Flags]
	public enum VTableFlags : ushort
	{
		// Token: 0x040005BC RID: 1468
		Bit32 = 1,
		// Token: 0x040005BD RID: 1469
		Bit64 = 2,
		// Token: 0x040005BE RID: 1470
		FromUnmanaged = 4,
		// Token: 0x040005BF RID: 1471
		FromUnmanagedRetainAppDomain = 8,
		// Token: 0x040005C0 RID: 1472
		CallMostDerived = 16
	}
}
