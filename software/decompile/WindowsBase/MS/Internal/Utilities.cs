using System;
using System.Runtime.InteropServices;
using MS.Win32;

namespace MS.Internal
{
	// Token: 0x02000058 RID: 88
	internal static class Utilities
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x000317A0 File Offset: 0x0002FDA0
		internal static bool IsOSVistaOrNewer
		{
			get
			{
				return Utilities._osVersion >= new Version(6, 0);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x000317B3 File Offset: 0x0002FDB3
		internal static bool IsOSWindows7OrNewer
		{
			get
			{
				return Utilities._osVersion >= new Version(6, 1);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x000317C6 File Offset: 0x0002FDC6
		internal static bool IsOSWindows8OrNewer
		{
			get
			{
				return Utilities._osVersion >= new Version(6, 2);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x000317DC File Offset: 0x0002FDDC
		internal static bool IsCompositionEnabled
		{
			get
			{
				if (!Utilities.IsOSVistaOrNewer)
				{
					return false;
				}
				int num = 0;
				UnsafeNativeMethods.HRESULT.Check(UnsafeNativeMethods.DwmIsCompositionEnabled(out num));
				return num != 0;
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00031804 File Offset: 0x0002FE04
		internal static void SafeDispose<T>(ref T disposable) where T : IDisposable
		{
			IDisposable disposable2 = disposable;
			disposable = default(T);
			if (disposable2 != null)
			{
				disposable2.Dispose();
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00031830 File Offset: 0x0002FE30
		internal static void SafeRelease<T>(ref T comObject) where T : class
		{
			T t = comObject;
			comObject = default(T);
			if (t != null)
			{
				Marshal.ReleaseComObject(t);
			}
		}

		// Token: 0x040008A6 RID: 2214
		private static readonly Version _osVersion = Environment.OSVersion.Version;
	}
}
