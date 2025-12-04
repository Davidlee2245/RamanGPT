using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using MS.Internal;
using MS.Internal.Interop;

namespace MS.Win32
{
	// Token: 0x0200000E RID: 14
	internal static class ManagedWndProcTracker
	{
		// Token: 0x060001AB RID: 427 RVA: 0x00024FC7 File Offset: 0x000235C7
		static ManagedWndProcTracker()
		{
			new ManagedWndProcTracker.ManagedWndProcTrackerShutDownListener();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00024FF8 File Offset: 0x000235F8
		internal static void TrackHwndSubclass(HwndSubclass subclass, IntPtr hwnd)
		{
			Hashtable hwndList = ManagedWndProcTracker._hwndList;
			lock (hwndList)
			{
				ManagedWndProcTracker._hwndList[subclass] = hwnd;
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00025044 File Offset: 0x00023644
		internal static void UnhookHwndSubclass(HwndSubclass subclass)
		{
			if (ManagedWndProcTracker._exiting)
			{
				return;
			}
			Hashtable hwndList = ManagedWndProcTracker._hwndList;
			lock (hwndList)
			{
				ManagedWndProcTracker._hwndList.Remove(subclass);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00025090 File Offset: 0x00023690
		private static void OnAppDomainProcessExit()
		{
			ManagedWndProcTracker._exiting = true;
			Hashtable hwndList = ManagedWndProcTracker._hwndList;
			lock (hwndList)
			{
				foreach (object obj in ManagedWndProcTracker._hwndList)
				{
					IntPtr intPtr = (IntPtr)((DictionaryEntry)obj).Value;
					if ((UnsafeNativeMethods.GetWindowLong(new HandleRef(null, intPtr), -16) & 1073741824) != 0)
					{
						UnsafeNativeMethods.SendMessage(intPtr, HwndSubclass.DetachMessage, IntPtr.Zero, (IntPtr)2);
					}
					ManagedWndProcTracker.HookUpDefWindowProc(intPtr);
				}
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00025154 File Offset: 0x00023754
		private static void HookUpDefWindowProc(IntPtr hwnd)
		{
			IntPtr value = IntPtr.Zero;
			if (hwnd == IntPtr.Zero)
			{
				return;
			}
			IntPtr defWindowProcAddress = ManagedWndProcTracker.GetDefWindowProcAddress(hwnd);
			if (defWindowProcAddress != IntPtr.Zero)
			{
				try
				{
					value = UnsafeNativeMethods.SetWindowLong(new HandleRef(null, hwnd), -4, defWindowProcAddress);
				}
				catch (Win32Exception ex)
				{
					if (ex.NativeErrorCode != 1400)
					{
						throw;
					}
				}
				if (value != IntPtr.Zero)
				{
					UnsafeNativeMethods.PostMessage(new HandleRef(null, hwnd), WindowMessage.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
				}
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000251E0 File Offset: 0x000237E0
		private static IntPtr GetDefWindowProcAddress(IntPtr hwnd)
		{
			if (SafeNativeMethods.IsWindowUnicode(new HandleRef(null, hwnd)))
			{
				if (ManagedWndProcTracker._cachedDefWindowProcW == IntPtr.Zero)
				{
					ManagedWndProcTracker._cachedDefWindowProcW = ManagedWndProcTracker.GetUser32ProcAddress("DefWindowProcW");
				}
				return ManagedWndProcTracker._cachedDefWindowProcW;
			}
			if (ManagedWndProcTracker._cachedDefWindowProcA == IntPtr.Zero)
			{
				ManagedWndProcTracker._cachedDefWindowProcA = ManagedWndProcTracker.GetUser32ProcAddress("DefWindowProcA");
			}
			return ManagedWndProcTracker._cachedDefWindowProcA;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00025248 File Offset: 0x00023848
		private static IntPtr GetUser32ProcAddress(string export)
		{
			IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle("user32.dll");
			if (moduleHandle != IntPtr.Zero)
			{
				return UnsafeNativeMethods.GetProcAddress(new HandleRef(null, moduleHandle), export);
			}
			return IntPtr.Zero;
		}

		// Token: 0x040007AF RID: 1967
		private static IntPtr _cachedDefWindowProcA = IntPtr.Zero;

		// Token: 0x040007B0 RID: 1968
		private static IntPtr _cachedDefWindowProcW = IntPtr.Zero;

		// Token: 0x040007B1 RID: 1969
		private static Hashtable _hwndList = new Hashtable(10);

		// Token: 0x040007B2 RID: 1970
		private static bool _exiting = false;

		// Token: 0x020002BC RID: 700
		private sealed class ManagedWndProcTrackerShutDownListener : ShutDownListener
		{
			// Token: 0x06001503 RID: 5379 RVA: 0x0005F887 File Offset: 0x0005DE87
			public ManagedWndProcTrackerShutDownListener() : base(null, ShutDownEvents.AppDomain)
			{
			}

			// Token: 0x06001504 RID: 5380 RVA: 0x0005F891 File Offset: 0x0005DE91
			internal override void OnShutDown(object target, object sender, EventArgs e)
			{
				ManagedWndProcTracker.OnAppDomainProcessExit();
			}
		}
	}
}
