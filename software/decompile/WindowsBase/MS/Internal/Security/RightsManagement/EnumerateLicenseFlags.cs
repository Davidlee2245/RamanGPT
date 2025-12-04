using System;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000075 RID: 117
	[Flags]
	internal enum EnumerateLicenseFlags : uint
	{
		// Token: 0x040008EB RID: 2283
		Machine = 1U,
		// Token: 0x040008EC RID: 2284
		GroupIdentity = 2U,
		// Token: 0x040008ED RID: 2285
		GroupIdentityName = 4U,
		// Token: 0x040008EE RID: 2286
		GroupIdentityLid = 8U,
		// Token: 0x040008EF RID: 2287
		SpecifiedGroupIdentity = 16U,
		// Token: 0x040008F0 RID: 2288
		Eul = 32U,
		// Token: 0x040008F1 RID: 2289
		EulLid = 64U,
		// Token: 0x040008F2 RID: 2290
		ClientLicensor = 128U,
		// Token: 0x040008F3 RID: 2291
		ClientLicensorLid = 256U,
		// Token: 0x040008F4 RID: 2292
		SpecifiedClientLicensor = 512U,
		// Token: 0x040008F5 RID: 2293
		RevocationList = 1024U,
		// Token: 0x040008F6 RID: 2294
		RevocationListLid = 2048U,
		// Token: 0x040008F7 RID: 2295
		Expired = 4096U
	}
}
