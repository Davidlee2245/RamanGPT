using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200007E RID: 126
	[StructLayout(LayoutKind.Sequential)]
	internal class ActivationServerInfo
	{
		// Token: 0x04000964 RID: 2404
		public uint Version;

		// Token: 0x04000965 RID: 2405
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string PubKey = "";

		// Token: 0x04000966 RID: 2406
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string Url = "";
	}
}
