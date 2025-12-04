using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace MS.Internal.WindowsBase
{
	// Token: 0x020000F6 RID: 246
	[FriendAccessAllowed]
	internal static class SecurityHelper
	{
		// Token: 0x060007FA RID: 2042 RVA: 0x000413D9 File Offset: 0x0003F9D9
		internal static void RunClassConstructor(Type t)
		{
			RuntimeHelpers.RunClassConstructor(t.TypeHandle);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000413E6 File Offset: 0x0003F9E6
		internal static Exception GetExceptionForHR(int hr)
		{
			return Marshal.GetExceptionForHR(hr, new IntPtr(-1));
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x000413F4 File Offset: 0x0003F9F4
		internal static void ThrowExceptionForHR(int hr)
		{
			Marshal.ThrowExceptionForHR(hr, new IntPtr(-1));
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00041402 File Offset: 0x0003FA02
		internal static int GetHRForException(Exception exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			int hrforException = Marshal.GetHRForException(exception);
			Marshal.GetHRForException(new Exception());
			return hrforException;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00041423 File Offset: 0x0003FA23
		internal static bool AreStringTypesEqual(string m1, string m2)
		{
			return string.Compare(m1, m2, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00041430 File Offset: 0x0003FA30
		internal static object ReadRegistryValue(RegistryKey baseRegistryKey, string keyName, string valueName)
		{
			object result = null;
			RegistryKey registryKey = baseRegistryKey.OpenSubKey(keyName);
			if (registryKey != null)
			{
				using (registryKey)
				{
					result = registryKey.GetValue(valueName);
				}
			}
			return result;
		}
	}
}
