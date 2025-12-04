using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000080 RID: 128
	[StructLayout(LayoutKind.Sequential)]
	internal class BoundLicenseParams
	{
		// Token: 0x0400096F RID: 2415
		internal uint uVersion;

		// Token: 0x04000970 RID: 2416
		internal uint hEnablingPrincipal;

		// Token: 0x04000971 RID: 2417
		internal uint hSecureStore;

		// Token: 0x04000972 RID: 2418
		[MarshalAs(UnmanagedType.LPWStr)]
		public string wszRightsRequested;

		// Token: 0x04000973 RID: 2419
		[MarshalAs(UnmanagedType.LPWStr)]
		public string wszRightsGroup;

		// Token: 0x04000974 RID: 2420
		internal uint DRMIDuVersion;

		// Token: 0x04000975 RID: 2421
		[MarshalAs(UnmanagedType.LPWStr)]
		public string DRMIDIdType;

		// Token: 0x04000976 RID: 2422
		[MarshalAs(UnmanagedType.LPWStr)]
		public string DRMIDId;

		// Token: 0x04000977 RID: 2423
		internal uint cAuthenticatorCount;

		// Token: 0x04000978 RID: 2424
		internal IntPtr rghAuthenticators = IntPtr.Zero;

		// Token: 0x04000979 RID: 2425
		[MarshalAs(UnmanagedType.LPWStr)]
		public string wszDefaultEnablingPrincipalCredentials;

		// Token: 0x0400097A RID: 2426
		internal uint dwFlags;
	}
}
