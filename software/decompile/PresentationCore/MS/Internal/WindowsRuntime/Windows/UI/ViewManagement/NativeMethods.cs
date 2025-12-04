using System;
using System.Runtime.InteropServices;

namespace MS.Internal.WindowsRuntime.Windows.UI.ViewManagement
{
	// Token: 0x02000133 RID: 307
	internal static class NativeMethods
	{
		// Token: 0x06000FB3 RID: 4019
		[DllImport("api-ms-win-core-winrt-string-l1-1-0.dll", CallingConvention = CallingConvention.StdCall)]
		internal static extern int WindowsCreateString([MarshalAs(UnmanagedType.LPWStr)] string sourceString, int length, out IntPtr hstring);

		// Token: 0x06000FB4 RID: 4020
		[DllImport("api-ms-win-core-winrt-string-l1-1-0.dll", CallingConvention = CallingConvention.StdCall)]
		internal static extern int WindowsDeleteString(IntPtr hstring);

		// Token: 0x06000FB5 RID: 4021
		[DllImport("api-ms-win-core-winrt-l1-1-0.dll", CallingConvention = CallingConvention.StdCall)]
		internal static extern int RoGetActivationFactory(IntPtr runtimeClassId, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object factory);

		// Token: 0x04000B5E RID: 2910
		internal const int E_NOINTERFACE = -2147467262;

		// Token: 0x04000B5F RID: 2911
		internal const int REGDB_E_CLASSNOTREG = -2147221164;
	}
}
