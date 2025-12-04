using System;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000077 RID: 119
	[Flags]
	internal enum ServiceType : uint
	{
		// Token: 0x04000901 RID: 2305
		Activation = 1U,
		// Token: 0x04000902 RID: 2306
		Certification = 2U,
		// Token: 0x04000903 RID: 2307
		Publishing = 4U,
		// Token: 0x04000904 RID: 2308
		ClientLicensor = 8U
	}
}
