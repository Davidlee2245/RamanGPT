using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using Microsoft.Win32.SafeHandles;
using MS.Utility;
using MS.Win32;

namespace MS.Internal
{
	// Token: 0x020000E1 RID: 225
	internal static class DpiUtil
	{
		// Token: 0x0600093A RID: 2362 RVA: 0x0009B330 File Offset: 0x00099930
		internal static DpiAwarenessContextHandle GetDpiAwarenessContext(IntPtr hWnd)
		{
			return DpiUtil.DpiAwarenessContextHelper.GetDpiAwarenessContext(hWnd);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0009B338 File Offset: 0x00099938
		internal static NativeMethods.PROCESS_DPI_AWARENESS GetProcessDpiAwareness(IntPtr hWnd)
		{
			return DpiUtil.ProcessDpiAwarenessHelper.GetProcessDpiAwareness(hWnd);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0009B340 File Offset: 0x00099940
		internal static DpiAwarenessContextValue GetProcessDpiAwarenessContextValue(IntPtr hWnd)
		{
			return (DpiAwarenessContextValue)DpiUtil.DpiAwarenessContextHelper.GetProcessDpiAwarenessContext(DpiUtil.ProcessDpiAwarenessHelper.GetProcessDpiAwareness(hWnd));
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0009B352 File Offset: 0x00099952
		internal static NativeMethods.PROCESS_DPI_AWARENESS GetLegacyProcessDpiAwareness()
		{
			return DpiUtil.ProcessDpiAwarenessHelper.GetLegacyProcessDpiAwareness();
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0009B359 File Offset: 0x00099959
		internal static DpiScale2 GetSystemDpi()
		{
			return DpiUtil.SystemDpiHelper.GetSystemDpi();
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0009B360 File Offset: 0x00099960
		internal static DpiScale2 GetSystemDpiFromUIElementCache()
		{
			return DpiUtil.SystemDpiHelper.GetSystemDpiFromUIElementCache();
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0009B367 File Offset: 0x00099967
		internal static void UpdateUIElementCacheForSystemDpi(DpiScale2 systemDpiScale)
		{
			DpiUtil.SystemDpiHelper.UpdateUIElementCacheForSystemDpi(systemDpiScale);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0009B36F File Offset: 0x0009996F
		internal static DpiScale2 GetWindowDpi(IntPtr hWnd, bool fallbackToNearestMonitorHeuristic)
		{
			return DpiUtil.WindowDpiScaleHelper.GetWindowDpi(hWnd, fallbackToNearestMonitorHeuristic);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0009B378 File Offset: 0x00099978
		internal static DpiUtil.HwndDpiInfo GetExtendedDpiInfoForWindow(IntPtr hWnd, bool fallbackToNearestMonitorHeuristic)
		{
			return new DpiUtil.HwndDpiInfo(hWnd, fallbackToNearestMonitorHeuristic);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0009B381 File Offset: 0x00099981
		internal static DpiUtil.HwndDpiInfo GetExtendedDpiInfoForWindow(IntPtr hWnd)
		{
			return DpiUtil.GetExtendedDpiInfoForWindow(hWnd, true);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0009B38A File Offset: 0x0009998A
		internal static IDisposable WithDpiAwarenessContext(DpiAwarenessContextValue dpiAwarenessContext)
		{
			return new DpiUtil.DpiAwarenessScope(dpiAwarenessContext);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0009B394 File Offset: 0x00099994
		internal static DpiFlags UpdateDpiScalesAndGetIndex(double pixelsPerInchX, double pixelsPerInchY)
		{
			object dpiLock = UIElement.DpiLock;
			DpiFlags result;
			lock (dpiLock)
			{
				int count = UIElement.DpiScaleXValues.Count;
				int num = 0;
				while (num < count && (UIElement.DpiScaleXValues[num] != pixelsPerInchX / 96.0 || UIElement.DpiScaleYValues[num] != pixelsPerInchY / 96.0))
				{
					num++;
				}
				if (num == count)
				{
					UIElement.DpiScaleXValues.Add(pixelsPerInchX / 96.0);
					UIElement.DpiScaleYValues.Add(pixelsPerInchY / 96.0);
				}
				bool dpiScaleFlag;
				bool dpiScaleFlag2;
				if (num < 3)
				{
					dpiScaleFlag = ((num & 1) != 0);
					dpiScaleFlag2 = ((num & 2) != 0);
				}
				else
				{
					dpiScaleFlag2 = (dpiScaleFlag = true);
				}
				result = new DpiFlags(dpiScaleFlag, dpiScaleFlag2, num);
			}
			return result;
		}

		// Token: 0x04000687 RID: 1671
		internal const double DefaultPixelsPerInch = 96.0;

		// Token: 0x020000E2 RID: 226
		private static class DpiAwarenessContextHelper
		{
			// Token: 0x1700013C RID: 316
			// (get) Token: 0x06000946 RID: 2374 RVA: 0x0009B478 File Offset: 0x00099A78
			// (set) Token: 0x06000947 RID: 2375 RVA: 0x0009B47F File Offset: 0x00099A7F
			private static bool IsGetWindowDpiAwarenessContextMethodSupported { get; set; } = true;

			// Token: 0x06000948 RID: 2376 RVA: 0x0009B488 File Offset: 0x00099A88
			internal static DpiAwarenessContextHandle GetDpiAwarenessContext(IntPtr hWnd)
			{
				if (DpiUtil.DpiAwarenessContextHelper.IsGetWindowDpiAwarenessContextMethodSupported)
				{
					try
					{
						return DpiUtil.DpiAwarenessContextHelper.GetWindowDpiAwarenessContext(hWnd);
					}
					catch (Exception ex) when (ex is EntryPointNotFoundException || ex is MissingMethodException || ex is DllNotFoundException)
					{
						DpiUtil.DpiAwarenessContextHelper.IsGetWindowDpiAwarenessContextMethodSupported = false;
					}
				}
				return DpiUtil.DpiAwarenessContextHelper.GetProcessDpiAwarenessContext(hWnd);
			}

			// Token: 0x06000949 RID: 2377 RVA: 0x0009B4F4 File Offset: 0x00099AF4
			private static DpiAwarenessContextHandle GetProcessDpiAwarenessContext(IntPtr hWnd)
			{
				return DpiUtil.DpiAwarenessContextHelper.GetProcessDpiAwarenessContext(DpiUtil.ProcessDpiAwarenessHelper.GetProcessDpiAwareness(hWnd));
			}

			// Token: 0x0600094A RID: 2378 RVA: 0x0009B501 File Offset: 0x00099B01
			internal static DpiAwarenessContextHandle GetProcessDpiAwarenessContext(NativeMethods.PROCESS_DPI_AWARENESS dpiAwareness)
			{
				switch (dpiAwareness)
				{
				case NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_SYSTEM_DPI_AWARE:
					return NativeMethods.DPI_AWARENESS_CONTEXT_SYSTEM_AWARE;
				case NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_PER_MONITOR_DPI_AWARE:
					return NativeMethods.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE;
				}
				return NativeMethods.DPI_AWARENESS_CONTEXT_UNAWARE;
			}

			// Token: 0x0600094B RID: 2379 RVA: 0x0009B528 File Offset: 0x00099B28
			private static DpiAwarenessContextHandle GetWindowDpiAwarenessContext(IntPtr hWnd)
			{
				return SafeNativeMethods.GetWindowDpiAwarenessContext(hWnd);
			}
		}

		// Token: 0x020000E3 RID: 227
		private static class ProcessDpiAwarenessHelper
		{
			// Token: 0x1700013D RID: 317
			// (get) Token: 0x0600094D RID: 2381 RVA: 0x0009B538 File Offset: 0x00099B38
			// (set) Token: 0x0600094E RID: 2382 RVA: 0x0009B53F File Offset: 0x00099B3F
			private static bool IsGetProcessDpiAwarenessFunctionSupported { get; set; } = true;

			// Token: 0x0600094F RID: 2383 RVA: 0x0009B547 File Offset: 0x00099B47
			internal static NativeMethods.PROCESS_DPI_AWARENESS GetLegacyProcessDpiAwareness()
			{
				if (!UnsafeNativeMethods.IsProcessDPIAware())
				{
					return NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_DPI_UNAWARE;
				}
				return NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_SYSTEM_DPI_AWARE;
			}

			// Token: 0x06000950 RID: 2384 RVA: 0x0009B554 File Offset: 0x00099B54
			internal static NativeMethods.PROCESS_DPI_AWARENESS GetProcessDpiAwareness(IntPtr hWnd)
			{
				if (DpiUtil.ProcessDpiAwarenessHelper.IsGetProcessDpiAwarenessFunctionSupported)
				{
					try
					{
						return DpiUtil.ProcessDpiAwarenessHelper.GetProcessDpiAwarenessFromWindow(hWnd);
					}
					catch (Exception ex) when (ex is EntryPointNotFoundException || ex is MissingMethodException || ex is DllNotFoundException)
					{
						DpiUtil.ProcessDpiAwarenessHelper.IsGetProcessDpiAwarenessFunctionSupported = false;
					}
					catch (Exception ex2) when (ex2 is ArgumentException || ex2 is UnauthorizedAccessException || ex2 is COMException)
					{
					}
				}
				return DpiUtil.ProcessDpiAwarenessHelper.GetLegacyProcessDpiAwareness();
			}

			// Token: 0x06000951 RID: 2385 RVA: 0x0009B5FC File Offset: 0x00099BFC
			private static NativeMethods.PROCESS_DPI_AWARENESS GetProcessDpiAwarenessFromWindow(IntPtr hWnd)
			{
				int dwProcessId = 0;
				if (hWnd != IntPtr.Zero)
				{
					UnsafeNativeMethods.GetWindowThreadProcessId(new HandleRef(null, hWnd), out dwProcessId);
				}
				else
				{
					dwProcessId = SafeNativeMethods.GetCurrentProcessId();
				}
				NativeMethods.PROCESS_DPI_AWARENESS processDpiAwareness;
				using (SafeProcessHandle safeProcessHandle = new SafeProcessHandle(UnsafeNativeMethods.OpenProcess(2035711, false, dwProcessId), true))
				{
					processDpiAwareness = SafeNativeMethods.GetProcessDpiAwareness(new HandleRef(null, safeProcessHandle.DangerousGetHandle()));
				}
				return processDpiAwareness;
			}
		}

		// Token: 0x020000E4 RID: 228
		internal class DpiAwarenessScope : IDisposable
		{
			// Token: 0x06000953 RID: 2387 RVA: 0x0009B67C File Offset: 0x00099C7C
			public DpiAwarenessScope(DpiAwarenessContextValue dpiAwarenessContextEnumValue) : this(dpiAwarenessContextEnumValue, false, false, IntPtr.Zero)
			{
			}

			// Token: 0x06000954 RID: 2388 RVA: 0x0009B68C File Offset: 0x00099C8C
			public DpiAwarenessScope(DpiAwarenessContextValue dpiAwarenessContextEnumValue, bool updateIfThreadInMixedHostingMode) : this(dpiAwarenessContextEnumValue, updateIfThreadInMixedHostingMode, false, IntPtr.Zero)
			{
			}

			// Token: 0x06000955 RID: 2389 RVA: 0x0009B69C File Offset: 0x00099C9C
			public DpiAwarenessScope(DpiAwarenessContextValue dpiAwarenessContextEnumValue, bool updateIfThreadInMixedHostingMode, IntPtr hWnd) : this(dpiAwarenessContextEnumValue, updateIfThreadInMixedHostingMode, true, hWnd)
			{
			}

			// Token: 0x06000956 RID: 2390 RVA: 0x0009B6A8 File Offset: 0x00099CA8
			private DpiAwarenessScope(DpiAwarenessContextValue dpiAwarenessContextValue, bool updateIfThreadInMixedHostingMode, bool updateIfWindowIsSystemAwareOrUnaware, IntPtr hWnd)
			{
				if (dpiAwarenessContextValue == DpiAwarenessContextValue.Invalid)
				{
					return;
				}
				if (!DpiUtil.DpiAwarenessScope.OperationSupported)
				{
					return;
				}
				if (updateIfThreadInMixedHostingMode && !this.IsThreadInMixedHostingBehavior)
				{
					return;
				}
				if (updateIfWindowIsSystemAwareOrUnaware && (hWnd == IntPtr.Zero || !this.IsWindowUnawareOrSystemAware(hWnd)))
				{
					return;
				}
				try
				{
					this.OldDpiAwarenessContext = UnsafeNativeMethods.SetThreadDpiAwarenessContext(new DpiAwarenessContextHandle(dpiAwarenessContextValue));
				}
				catch (Exception ex) when (ex is EntryPointNotFoundException || ex is MissingMethodException || ex is DllNotFoundException)
				{
					DpiUtil.DpiAwarenessScope.OperationSupported = false;
				}
			}

			// Token: 0x1700013E RID: 318
			// (get) Token: 0x06000957 RID: 2391 RVA: 0x0009B74C File Offset: 0x00099D4C
			// (set) Token: 0x06000958 RID: 2392 RVA: 0x0009B753 File Offset: 0x00099D53
			private static bool OperationSupported { get; set; } = true;

			// Token: 0x1700013F RID: 319
			// (get) Token: 0x06000959 RID: 2393 RVA: 0x0009B75B File Offset: 0x00099D5B
			private bool IsThreadInMixedHostingBehavior
			{
				get
				{
					return SafeNativeMethods.GetThreadDpiHostingBehavior() == NativeMethods.DPI_HOSTING_BEHAVIOR.DPI_HOSTING_BEHAVIOR_MIXED;
				}
			}

			// Token: 0x17000140 RID: 320
			// (get) Token: 0x0600095A RID: 2394 RVA: 0x0009B765 File Offset: 0x00099D65
			// (set) Token: 0x0600095B RID: 2395 RVA: 0x0009B76D File Offset: 0x00099D6D
			private DpiAwarenessContextHandle OldDpiAwarenessContext { get; set; }

			// Token: 0x0600095C RID: 2396 RVA: 0x0009B776 File Offset: 0x00099D76
			public void Dispose()
			{
				if (this.OldDpiAwarenessContext != null)
				{
					UnsafeNativeMethods.SetThreadDpiAwarenessContext(this.OldDpiAwarenessContext);
					this.OldDpiAwarenessContext = null;
				}
			}

			// Token: 0x0600095D RID: 2397 RVA: 0x0009B794 File Offset: 0x00099D94
			private bool IsWindowUnawareOrSystemAware(IntPtr hWnd)
			{
				DpiAwarenessContextHandle dpiAwarenessContext = DpiUtil.GetDpiAwarenessContext(hWnd);
				return dpiAwarenessContext.Equals(DpiAwarenessContextValue.Unaware) || dpiAwarenessContext.Equals(DpiAwarenessContextValue.SystemAware);
			}
		}

		// Token: 0x020000E5 RID: 229
		public class HwndDpiInfo : Tuple<DpiAwarenessContextValue, DpiScale2>
		{
			// Token: 0x0600095F RID: 2399 RVA: 0x0009B7C3 File Offset: 0x00099DC3
			internal HwndDpiInfo(IntPtr hWnd, bool fallbackToNearestMonitorHeuristic) : base((DpiAwarenessContextValue)DpiUtil.GetDpiAwarenessContext(hWnd), DpiUtil.GetWindowDpi(hWnd, fallbackToNearestMonitorHeuristic))
			{
				this.ContainingMonitorScreenRect = DpiUtil.HwndDpiInfo.NearestMonitorInfoFromWindow(hWnd).rcMonitor;
			}

			// Token: 0x06000960 RID: 2400 RVA: 0x0009B7EE File Offset: 0x00099DEE
			internal HwndDpiInfo(DpiAwarenessContextValue dpiAwarenessContextValue, DpiScale2 dpiScale) : base(dpiAwarenessContextValue, dpiScale)
			{
				this.ContainingMonitorScreenRect = DpiUtil.HwndDpiInfo.NearestMonitorInfoFromWindow(IntPtr.Zero).rcMonitor;
			}

			// Token: 0x06000961 RID: 2401 RVA: 0x0009B810 File Offset: 0x00099E10
			private static NativeMethods.MONITORINFOEX NearestMonitorInfoFromWindow(IntPtr hwnd)
			{
				IntPtr intPtr = SafeNativeMethods.MonitorFromWindow(new HandleRef(null, hwnd), 2);
				if (intPtr == IntPtr.Zero)
				{
					throw new Win32Exception();
				}
				NativeMethods.MONITORINFOEX monitorinfoex = new NativeMethods.MONITORINFOEX();
				SafeNativeMethods.GetMonitorInfo(new HandleRef(null, intPtr), monitorinfoex);
				return monitorinfoex;
			}

			// Token: 0x17000141 RID: 321
			// (get) Token: 0x06000962 RID: 2402 RVA: 0x0009B852 File Offset: 0x00099E52
			internal NativeMethods.RECT ContainingMonitorScreenRect { get; }

			// Token: 0x17000142 RID: 322
			// (get) Token: 0x06000963 RID: 2403 RVA: 0x0009B85A File Offset: 0x00099E5A
			internal DpiAwarenessContextValue DpiAwarenessContextValue
			{
				get
				{
					return base.Item1;
				}
			}

			// Token: 0x17000143 RID: 323
			// (get) Token: 0x06000964 RID: 2404 RVA: 0x0009B862 File Offset: 0x00099E62
			internal DpiScale2 DpiScale
			{
				get
				{
					return base.Item2;
				}
			}
		}

		// Token: 0x020000E6 RID: 230
		private static class SystemDpiHelper
		{
			// Token: 0x17000144 RID: 324
			// (get) Token: 0x06000965 RID: 2405 RVA: 0x0009B86A File Offset: 0x00099E6A
			// (set) Token: 0x06000966 RID: 2406 RVA: 0x0009B871 File Offset: 0x00099E71
			private static bool IsGetDpiForSystemFunctionAvailable { get; set; } = true;

			// Token: 0x06000967 RID: 2407 RVA: 0x0009B87C File Offset: 0x00099E7C
			internal static DpiScale2 GetSystemDpi()
			{
				if (DpiUtil.SystemDpiHelper.IsGetDpiForSystemFunctionAvailable)
				{
					try
					{
						return DpiUtil.SystemDpiHelper.GetDpiForSystem();
					}
					catch (Exception ex) when (ex is EntryPointNotFoundException || ex is MissingMethodException || ex is DllNotFoundException)
					{
						DpiUtil.SystemDpiHelper.IsGetDpiForSystemFunctionAvailable = false;
					}
				}
				return DpiUtil.SystemDpiHelper.GetSystemDpiFromDeviceCaps();
			}

			// Token: 0x06000968 RID: 2408 RVA: 0x0009B8E8 File Offset: 0x00099EE8
			internal static DpiScale2 GetSystemDpiFromUIElementCache()
			{
				object dpiLock = UIElement.DpiLock;
				DpiScale2 result;
				lock (dpiLock)
				{
					result = new DpiScale2(UIElement.DpiScaleXValues[0], UIElement.DpiScaleYValues[0]);
				}
				return result;
			}

			// Token: 0x06000969 RID: 2409 RVA: 0x0009B940 File Offset: 0x00099F40
			internal static void UpdateUIElementCacheForSystemDpi(DpiScale2 systemDpiScale)
			{
				object dpiLock = UIElement.DpiLock;
				lock (dpiLock)
				{
					UIElement.DpiScaleXValues.Insert(0, systemDpiScale.DpiScaleX);
					UIElement.DpiScaleYValues.Insert(0, systemDpiScale.DpiScaleY);
				}
			}

			// Token: 0x0600096A RID: 2410 RVA: 0x0009B99C File Offset: 0x00099F9C
			private static DpiScale2 GetDpiForSystem()
			{
				uint dpiForSystem = SafeNativeMethods.GetDpiForSystem();
				return DpiScale2.FromPixelsPerInch(dpiForSystem, dpiForSystem);
			}

			// Token: 0x0600096B RID: 2411 RVA: 0x0009B9BC File Offset: 0x00099FBC
			private static DpiScale2 GetSystemDpiFromDeviceCaps()
			{
				HandleRef hWnd = new HandleRef(IntPtr.Zero, IntPtr.Zero);
				HandleRef hDC = new HandleRef(IntPtr.Zero, UnsafeNativeMethods.GetDC(hWnd));
				if (hDC.Handle == IntPtr.Zero)
				{
					return null;
				}
				DpiScale2 result;
				try
				{
					double deviceCaps = (double)UnsafeNativeMethods.GetDeviceCaps(hDC, 88);
					int deviceCaps2 = UnsafeNativeMethods.GetDeviceCaps(hDC, 90);
					result = DpiScale2.FromPixelsPerInch(deviceCaps, (double)deviceCaps2);
				}
				finally
				{
					UnsafeNativeMethods.ReleaseDC(hWnd, hDC);
				}
				return result;
			}
		}

		// Token: 0x020000E7 RID: 231
		private static class WindowDpiScaleHelper
		{
			// Token: 0x17000145 RID: 325
			// (get) Token: 0x0600096D RID: 2413 RVA: 0x0009BA4C File Offset: 0x0009A04C
			// (set) Token: 0x0600096E RID: 2414 RVA: 0x0009BA53 File Offset: 0x0009A053
			private static bool IsGetDpiForWindowFunctionEnabled { get; set; } = true;

			// Token: 0x0600096F RID: 2415 RVA: 0x0009BA5C File Offset: 0x0009A05C
			internal static DpiScale2 GetWindowDpi(IntPtr hWnd, bool fallbackToNearestMonitorHeuristic)
			{
				if (DpiUtil.WindowDpiScaleHelper.IsGetDpiForWindowFunctionEnabled)
				{
					try
					{
						return DpiUtil.WindowDpiScaleHelper.GetDpiForWindow(hWnd);
					}
					catch (Exception ex) when (ex is EntryPointNotFoundException || ex is MissingMethodException || ex is DllNotFoundException)
					{
						DpiUtil.WindowDpiScaleHelper.IsGetDpiForWindowFunctionEnabled = false;
					}
					catch (Exception ex2) when (ex2 is COMException)
					{
					}
				}
				if (fallbackToNearestMonitorHeuristic)
				{
					try
					{
						return DpiUtil.WindowDpiScaleHelper.GetDpiForWindowFromNearestMonitor(hWnd);
					}
					catch (Exception ex3) when (ex3 is COMException)
					{
					}
				}
				return null;
			}

			// Token: 0x06000970 RID: 2416 RVA: 0x0009BB20 File Offset: 0x0009A120
			private static DpiScale2 GetDpiForWindow(IntPtr hWnd)
			{
				uint dpiForWindow = SafeNativeMethods.GetDpiForWindow(new HandleRef(IntPtr.Zero, hWnd));
				return DpiScale2.FromPixelsPerInch(dpiForWindow, dpiForWindow);
			}

			// Token: 0x06000971 RID: 2417 RVA: 0x0009BB50 File Offset: 0x0009A150
			private static DpiScale2 GetDpiForWindowFromNearestMonitor(IntPtr hWnd)
			{
				IntPtr handle = SafeNativeMethods.MonitorFromWindow(new HandleRef(IntPtr.Zero, hWnd), 2);
				uint num;
				uint num2;
				Marshal.ThrowExceptionForHR((int)UnsafeNativeMethods.GetDpiForMonitor(new HandleRef(IntPtr.Zero, handle), NativeMethods.MONITOR_DPI_TYPE.MDT_EFFECTIVE_DPI, out num, out num2));
				return DpiScale2.FromPixelsPerInch(num, num2);
			}
		}
	}
}
