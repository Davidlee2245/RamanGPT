using System;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000079 RID: 121
	[Flags]
	internal enum AcquireLicenseFlags : uint
	{
		// Token: 0x04000909 RID: 2313
		NonSilent = 1U,
		// Token: 0x0400090A RID: 2314
		NoPersist = 2U,
		// Token: 0x0400090B RID: 2315
		Cancel = 4U,
		// Token: 0x0400090C RID: 2316
		FetchAdvisory = 8U,
		// Token: 0x0400090D RID: 2317
		NoUI = 16U
	}
}
