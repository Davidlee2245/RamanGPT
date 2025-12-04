using System;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200007A RID: 122
	[Flags]
	internal enum SignIssuanceLicenseFlags : uint
	{
		// Token: 0x0400090F RID: 2319
		Online = 1U,
		// Token: 0x04000910 RID: 2320
		Offline = 2U,
		// Token: 0x04000911 RID: 2321
		Cancel = 4U,
		// Token: 0x04000912 RID: 2322
		ServerIssuanceLicense = 8U,
		// Token: 0x04000913 RID: 2323
		AutoGenerateKey = 16U,
		// Token: 0x04000914 RID: 2324
		OwnerLicenseNoPersist = 32U
	}
}
