using System;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000076 RID: 118
	[Flags]
	internal enum ActivationFlags : uint
	{
		// Token: 0x040008F9 RID: 2297
		Machine = 1U,
		// Token: 0x040008FA RID: 2298
		GroupIdentity = 2U,
		// Token: 0x040008FB RID: 2299
		Temporary = 4U,
		// Token: 0x040008FC RID: 2300
		Cancel = 8U,
		// Token: 0x040008FD RID: 2301
		Silent = 16U,
		// Token: 0x040008FE RID: 2302
		SharedGroupIdentity = 32U,
		// Token: 0x040008FF RID: 2303
		Delayed = 64U
	}
}
