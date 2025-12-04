using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal
{
	// Token: 0x020000A8 RID: 168
	internal static class SecurityHelper
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x000878F4 File Offset: 0x00085EF4
		internal static Uri GetBaseDirectory(AppDomain domain)
		{
			return new Uri(domain.BaseDirectory);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00087904 File Offset: 0x00085F04
		internal static int MapUrlToZoneWrapper(Uri uri)
		{
			int num = 0;
			object obj = null;
			int num2 = UnsafeNativeMethods.CoInternetCreateSecurityManager(null, out obj, 0);
			if (NativeMethods.Failed(num2))
			{
				throw new Win32Exception(num2);
			}
			UnsafeNativeMethods.IInternetSecurityManager internetSecurityManager = (UnsafeNativeMethods.IInternetSecurityManager)obj;
			string pwszUrl = BindUriHelper.UriToString(uri);
			if (uri.IsFile)
			{
				internetSecurityManager.MapUrlToZone(pwszUrl, out num, 1);
			}
			else
			{
				internetSecurityManager.MapUrlToZone(pwszUrl, out num, 0);
			}
			if (num < 0)
			{
				throw new SecurityException(SR.Get("Invalid_URI"));
			}
			obj = null;
			return num;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00087978 File Offset: 0x00085F78
		internal static Exception GetExceptionForHR(int hr)
		{
			return Marshal.GetExceptionForHR(hr, new IntPtr(-1));
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00087986 File Offset: 0x00085F86
		internal static void ThrowExceptionForHR(int hr)
		{
			Marshal.ThrowExceptionForHR(hr, new IntPtr(-1));
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00087994 File Offset: 0x00085F94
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

		// Token: 0x060001CD RID: 461 RVA: 0x000879B5 File Offset: 0x00085FB5
		internal static bool AreStringTypesEqual(string m1, string m2)
		{
			return string.Compare(m1, m2, StringComparison.OrdinalIgnoreCase) == 0;
		}
	}
}
