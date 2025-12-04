using System;
using System.Runtime.InteropServices;

namespace MS.Win32
{
	// Token: 0x0200000A RID: 10
	internal static class WinInet
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00084720 File Offset: 0x00082D20
		internal static Uri InternetCacheFolder
		{
			get
			{
				NativeMethods.InternetCacheConfigInfo internetCacheConfigInfo = new NativeMethods.InternetCacheConfigInfo
				{
					CachePath = new string(new char[260])
				};
				uint dwStructSize = (uint)Marshal.SizeOf<NativeMethods.InternetCacheConfigInfo>(internetCacheConfigInfo);
				internetCacheConfigInfo.dwStructSize = dwStructSize;
				if (!UnsafeNativeMethods.GetUrlCacheConfigInfo(ref internetCacheConfigInfo, ref dwStructSize, 260U))
				{
					int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
					if (hrforLastWin32Error != 0)
					{
						Marshal.ThrowExceptionForHR(hrforLastWin32Error);
					}
				}
				return new Uri(internetCacheConfigInfo.CachePath);
			}
		}
	}
}
