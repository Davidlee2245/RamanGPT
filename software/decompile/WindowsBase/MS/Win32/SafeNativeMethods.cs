using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using MS.Internal.WindowsBase;
using MS.Utility;

namespace MS.Win32
{
	// Token: 0x0200000A RID: 10
	[FriendAccessAllowed]
	internal static class SafeNativeMethods
	{
		// Token: 0x0600014D RID: 333 RVA: 0x0002406A File Offset: 0x0002266A
		public static int GetMessagePos()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetMessagePos();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00024071 File Offset: 0x00022671
		public static IntPtr GetKeyboardLayout(int dwLayout)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetKeyboardLayout(dwLayout);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00024079 File Offset: 0x00022679
		public static IntPtr ActivateKeyboardLayout(HandleRef hkl, int uFlags)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.ActivateKeyboardLayout(hkl, uFlags);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00024084 File Offset: 0x00022684
		public static int GetKeyboardLayoutList(int size, [MarshalAs(UnmanagedType.LPArray)] [Out] IntPtr[] hkls)
		{
			int keyboardLayoutList = NativeMethodsSetLastError.GetKeyboardLayoutList(size, hkls);
			if (keyboardLayoutList == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 0)
				{
					throw new Win32Exception(lastWin32Error);
				}
			}
			return keyboardLayoutList;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000240AB File Offset: 0x000226AB
		internal static void GetMonitorInfo(HandleRef hmonitor, [In] [Out] NativeMethods.MONITORINFOEX info)
		{
			if (!SafeNativeMethods.SafeNativeMethodsPrivate.IntGetMonitorInfo(hmonitor, info))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000240BC File Offset: 0x000226BC
		public static IntPtr MonitorFromPoint(NativeMethods.POINTSTRUCT pt, int flags)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.MonitorFromPoint(pt, flags);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000240C5 File Offset: 0x000226C5
		public static IntPtr MonitorFromRect(ref NativeMethods.RECT rect, int flags)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.MonitorFromRect(ref rect, flags);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000240CE File Offset: 0x000226CE
		public static IntPtr MonitorFromWindow(HandleRef handle, int flags)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.MonitorFromWindow(handle, flags);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000240D8 File Offset: 0x000226D8
		public static NativeMethods.CursorHandle LoadCursor(HandleRef hInst, IntPtr iconId)
		{
			NativeMethods.CursorHandle cursorHandle = SafeNativeMethods.SafeNativeMethodsPrivate.LoadCursor(hInst, iconId);
			if (cursorHandle == null || cursorHandle.IsInvalid)
			{
				throw new Win32Exception();
			}
			return cursorHandle;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000240FF File Offset: 0x000226FF
		public static IntPtr GetCursor()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetCursor();
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00024106 File Offset: 0x00022706
		public static int ShowCursor(bool show)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.ShowCursor(show);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0002410E File Offset: 0x0002270E
		internal static bool AdjustWindowRectEx(ref NativeMethods.RECT lpRect, int dwStyle, bool bMenu, int dwExStyle)
		{
			bool flag = SafeNativeMethods.SafeNativeMethodsPrivate.IntAdjustWindowRectEx(ref lpRect, dwStyle, bMenu, dwExStyle);
			if (!flag)
			{
				throw new Win32Exception();
			}
			return flag;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00024122 File Offset: 0x00022722
		internal static void GetClientRect(HandleRef hWnd, [In] [Out] ref NativeMethods.RECT rect)
		{
			if (!SafeNativeMethods.SafeNativeMethodsPrivate.IntGetClientRect(hWnd, ref rect))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00024134 File Offset: 0x00022734
		internal static NativeMethods.RECT GetClientRect(HandleRef hWnd)
		{
			NativeMethods.RECT result = default(NativeMethods.RECT);
			SafeNativeMethods.GetClientRect(hWnd, ref result);
			return result;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00024152 File Offset: 0x00022752
		internal static void GetWindowRect(HandleRef hWnd, [In] [Out] ref NativeMethods.RECT rect)
		{
			if (!SafeNativeMethods.SafeNativeMethodsPrivate.IntGetWindowRect(hWnd, ref rect))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00024163 File Offset: 0x00022763
		public static int GetDoubleClickTime()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetDoubleClickTime();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0002416A File Offset: 0x0002276A
		public static bool IsWindowEnabled(HandleRef hWnd)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.IsWindowEnabled(hWnd);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00024172 File Offset: 0x00022772
		public static bool IsWindowVisible(HandleRef hWnd)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.IsWindowVisible(hWnd);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0002417A File Offset: 0x0002277A
		internal static bool ReleaseCapture()
		{
			bool flag = SafeNativeMethods.SafeNativeMethodsPrivate.IntReleaseCapture();
			if (!flag)
			{
				throw new Win32Exception();
			}
			return flag;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0002418C File Offset: 0x0002278C
		public static bool TrackMouseEvent(NativeMethods.TRACKMOUSEEVENT tme)
		{
			bool flag = SafeNativeMethods.SafeNativeMethodsPrivate.TrackMouseEvent(tme);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (!flag && lastWin32Error != 0)
			{
				throw new Win32Exception(lastWin32Error);
			}
			return flag;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000241B2 File Offset: 0x000227B2
		public static void SetTimer(HandleRef hWnd, int nIDEvent, int uElapse)
		{
			if (SafeNativeMethods.SafeNativeMethodsPrivate.SetTimer(hWnd, nIDEvent, uElapse, null) == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000241CF File Offset: 0x000227CF
		public static bool TrySetTimer(HandleRef hWnd, int nIDEvent, int uElapse)
		{
			return !(SafeNativeMethods.SafeNativeMethodsPrivate.TrySetTimer(hWnd, nIDEvent, uElapse, null) == IntPtr.Zero);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000241E9 File Offset: 0x000227E9
		public static bool KillTimer(HandleRef hwnd, int idEvent)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.KillTimer(hwnd, idEvent);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000241F2 File Offset: 0x000227F2
		public static int GetTickCount()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetTickCount();
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000241F9 File Offset: 0x000227F9
		public static int MessageBeep(int uType)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.MessageBeep(uType);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00024201 File Offset: 0x00022801
		public static bool IsWindowUnicode(HandleRef hWnd)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.IsWindowUnicode(hWnd);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00024209 File Offset: 0x00022809
		public static IntPtr SetCursor(HandleRef hcursor)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.SetCursor(hcursor);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00024211 File Offset: 0x00022811
		public static IntPtr SetCursor(SafeHandle hcursor)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.SetCursor(hcursor);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00024219 File Offset: 0x00022819
		public static void ScreenToClient(HandleRef hWnd, [In] [Out] NativeMethods.POINT pt)
		{
			if (SafeNativeMethods.SafeNativeMethodsPrivate.IntScreenToClient(hWnd, pt) == 0)
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0002422A File Offset: 0x0002282A
		public static int GetCurrentProcessId()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetCurrentProcessId();
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00024231 File Offset: 0x00022831
		public static int GetCurrentThreadId()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetCurrentThreadId();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00024238 File Offset: 0x00022838
		public static int? GetCurrentSessionId()
		{
			int? result = null;
			int value;
			if (SafeNativeMethods.SafeNativeMethodsPrivate.ProcessIdToSessionId(SafeNativeMethods.GetCurrentProcessId(), out value))
			{
				result = new int?(value);
			}
			return result;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00024264 File Offset: 0x00022864
		public static IntPtr GetCapture()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetCapture();
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0002426B File Offset: 0x0002286B
		public static IntPtr SetCapture(HandleRef hwnd)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.SetCapture(hwnd);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00024273 File Offset: 0x00022873
		internal static int MapVirtualKey(int nVirtKey, int nMapType)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.MapVirtualKey(nVirtKey, nMapType);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0002427C File Offset: 0x0002287C
		public static bool IsCurrentSessionConnectStateWTSActive(int? SessionId = null, bool defaultResult = true)
		{
			IntPtr zero = IntPtr.Zero;
			int sessionId = (SessionId != null) ? SessionId.Value : -1;
			bool result = defaultResult;
			try
			{
				int num;
				if (SafeNativeMethods.SafeNativeMethodsPrivate.WTSQuerySessionInformation(NativeMethods.WTS_CURRENT_SERVER_HANDLE, sessionId, NativeMethods.WTS_INFO_CLASS.WTSConnectState, out zero, out num) && num >= 4)
				{
					int num2 = Marshal.ReadInt32(zero);
					if (Enum.IsDefined(typeof(NativeMethods.WTS_CONNECTSTATE_CLASS), num2))
					{
						result = (num2 == 0);
					}
				}
			}
			finally
			{
				try
				{
					if (zero != IntPtr.Zero)
					{
						SafeNativeMethods.SafeNativeMethodsPrivate.WTSFreeMemory(zero);
					}
				}
				catch (Exception ex) when (ex is Win32Exception || ex is SEHException)
				{
				}
			}
			return result;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00024344 File Offset: 0x00022944
		internal static NativeMethods.PROCESS_DPI_AWARENESS GetProcessDpiAwareness(HandleRef hProcess)
		{
			IntPtr zero = IntPtr.Zero;
			int processDpiAwareness = (int)SafeNativeMethods.SafeNativeMethodsPrivate.GetProcessDpiAwareness(hProcess, out zero);
			if (processDpiAwareness != 0)
			{
				Marshal.ThrowExceptionForHR(processDpiAwareness);
			}
			return (NativeMethods.PROCESS_DPI_AWARENESS)NativeMethods.IntPtrToInt32(zero);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0002436F File Offset: 0x0002296F
		internal static DpiAwarenessContextHandle GetWindowDpiAwarenessContext(IntPtr hwnd)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetWindowDpiAwarenessContext(hwnd);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00024377 File Offset: 0x00022977
		internal static bool AreDpiAwarenessContextsEqual(IntPtr dpiContextA, IntPtr dpiContextB)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.AreDpiAwarenessContextsEqual(dpiContextA, dpiContextB);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00024380 File Offset: 0x00022980
		internal static uint GetDpiForWindow(HandleRef hwnd)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetDpiForWindow(hwnd);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00024388 File Offset: 0x00022988
		internal static uint GetDpiForSystem()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetDpiForSystem();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0002438F File Offset: 0x0002298F
		internal static NativeMethods.DPI_HOSTING_BEHAVIOR GetWindowDpiHostingBehavior(IntPtr hWnd)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetWindowDpiHostingBehavior(hWnd);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00024397 File Offset: 0x00022997
		internal static NativeMethods.DPI_HOSTING_BEHAVIOR GetThreadDpiHostingBehavior()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetThreadDpiHostingBehavior();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0002439E File Offset: 0x0002299E
		internal static bool AdjustWindowRectExForDpi(ref NativeMethods.RECT lpRect, int dwStyle, bool bMenu, int dwExStyle, int dpi)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.AdjustWindowRectExForDpi(ref lpRect, dwStyle, bMenu, dwExStyle, dpi);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000243AB File Offset: 0x000229AB
		internal static bool LogicalToPhysicalPointForPerMonitorDPI(HandleRef hWnd, ref NativeMethods.POINT lpPoint)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.LogicalToPhysicalPointForPerMonitorDPI(hWnd, ref lpPoint);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000243B4 File Offset: 0x000229B4
		internal static bool PhysicalToLogicalPointForPerMonitorDPI(HandleRef hWnd, ref NativeMethods.POINT lpPoint)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.PhysicalToLogicalPointForPerMonitorDPI(hWnd, ref lpPoint);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000243BD File Offset: 0x000229BD
		internal static bool InSendMessage()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.InSendMessage();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000243C4 File Offset: 0x000229C4
		public static bool IsUxThemeActive()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.IsThemeActive() != 0;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000243CE File Offset: 0x000229CE
		public static bool SetCaretPos(int x, int y)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.SetCaretPos(x, y);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000243D7 File Offset: 0x000229D7
		public static bool DestroyCaret()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.DestroyCaret();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000243DE File Offset: 0x000229DE
		public static int GetCaretBlinkTime()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetCaretBlinkTime();
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000243E8 File Offset: 0x000229E8
		public static bool GetStringTypeEx(uint locale, uint infoType, char[] sourceString, int count, ushort[] charTypes)
		{
			bool stringTypeEx = SafeNativeMethods.SafeNativeMethodsPrivate.GetStringTypeEx(locale, infoType, sourceString, count, charTypes);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (!stringTypeEx)
			{
				throw new Win32Exception(lastWin32Error);
			}
			return stringTypeEx;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00024410 File Offset: 0x00022A10
		public static int GetSysColor(int nIndex)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetSysColor(nIndex);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00024418 File Offset: 0x00022A18
		public static bool IsClipboardFormatAvailable(int format)
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.IsClipboardFormatAvailable(format);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00024420 File Offset: 0x00022A20
		public static bool IsDebuggerPresent()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.IsDebuggerPresent();
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00024427 File Offset: 0x00022A27
		public static void QueryPerformanceCounter(out long lpPerformanceCount)
		{
			if (!SafeNativeMethods.SafeNativeMethodsPrivate.QueryPerformanceCounter(out lpPerformanceCount))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0002443C File Offset: 0x00022A3C
		public static void QueryPerformanceFrequency(out long lpFrequency)
		{
			if (!SafeNativeMethods.SafeNativeMethodsPrivate.QueryPerformanceFrequency(out lpFrequency))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00024451 File Offset: 0x00022A51
		internal static int GetMessageTime()
		{
			return SafeNativeMethods.SafeNativeMethodsPrivate.GetMessageTime();
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00024458 File Offset: 0x00022A58
		internal static int GetWindowStyle(HandleRef hWnd, bool exStyle)
		{
			int nIndex = exStyle ? -20 : -16;
			return UnsafeNativeMethods.GetWindowLong(hWnd, nIndex);
		}

		// Token: 0x0400078B RID: 1931
		public const uint CT_CTYPE1 = 1U;

		// Token: 0x0400078C RID: 1932
		public const uint CT_CTYPE2 = 2U;

		// Token: 0x0400078D RID: 1933
		public const uint CT_CTYPE3 = 4U;

		// Token: 0x0400078E RID: 1934
		public const ushort C1_SPACE = 8;

		// Token: 0x0400078F RID: 1935
		public const ushort C1_PUNCT = 16;

		// Token: 0x04000790 RID: 1936
		public const ushort C1_BLANK = 64;

		// Token: 0x04000791 RID: 1937
		public const ushort C3_NONSPACING = 1;

		// Token: 0x04000792 RID: 1938
		public const ushort C3_DIACRITIC = 2;

		// Token: 0x04000793 RID: 1939
		public const ushort C3_VOWELMARK = 4;

		// Token: 0x04000794 RID: 1940
		public const ushort C3_KATAKANA = 16;

		// Token: 0x04000795 RID: 1941
		public const ushort C3_HIRAGANA = 32;

		// Token: 0x04000796 RID: 1942
		public const ushort C3_HALFWIDTH = 64;

		// Token: 0x04000797 RID: 1943
		public const ushort C3_FULLWIDTH = 128;

		// Token: 0x04000798 RID: 1944
		public const ushort C3_IDEOGRAPH = 256;

		// Token: 0x04000799 RID: 1945
		public const ushort C3_KASHIDA = 512;

		// Token: 0x020002B7 RID: 695
		private static class SafeNativeMethodsPrivate
		{
			// Token: 0x060014C6 RID: 5318
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern int GetCurrentProcessId();

			// Token: 0x060014C7 RID: 5319
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			public static extern bool ProcessIdToSessionId([In] int dwProcessId, out int pSessionId);

			// Token: 0x060014C8 RID: 5320
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern int GetCurrentThreadId();

			// Token: 0x060014C9 RID: 5321
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern IntPtr GetCapture();

			// Token: 0x060014CA RID: 5322
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern bool IsWindowVisible(HandleRef hWnd);

			// Token: 0x060014CB RID: 5323
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern int GetMessagePos();

			// Token: 0x060014CC RID: 5324
			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "ReleaseCapture", ExactSpelling = true, SetLastError = true)]
			public static extern bool IntReleaseCapture();

			// Token: 0x060014CD RID: 5325
			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowRect", ExactSpelling = true, SetLastError = true)]
			public static extern bool IntGetWindowRect(HandleRef hWnd, [In] [Out] ref NativeMethods.RECT rect);

			// Token: 0x060014CE RID: 5326
			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetClientRect", ExactSpelling = true, SetLastError = true)]
			public static extern bool IntGetClientRect(HandleRef hWnd, [In] [Out] ref NativeMethods.RECT rect);

			// Token: 0x060014CF RID: 5327
			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "AdjustWindowRectEx", ExactSpelling = true, SetLastError = true)]
			public static extern bool IntAdjustWindowRectEx(ref NativeMethods.RECT lpRect, int dwStyle, bool bMenu, int dwExStyle);

			// Token: 0x060014D0 RID: 5328
			[DllImport("user32.dll", ExactSpelling = true)]
			public static extern IntPtr MonitorFromRect(ref NativeMethods.RECT rect, int flags);

			// Token: 0x060014D1 RID: 5329
			[DllImport("user32.dll", ExactSpelling = true)]
			public static extern IntPtr MonitorFromPoint(NativeMethods.POINTSTRUCT pt, int flags);

			// Token: 0x060014D2 RID: 5330
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern IntPtr ActivateKeyboardLayout(HandleRef hkl, int uFlags);

			// Token: 0x060014D3 RID: 5331
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern IntPtr GetKeyboardLayout(int dwLayout);

			// Token: 0x060014D4 RID: 5332
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
			public static extern IntPtr SetTimer(HandleRef hWnd, int nIDEvent, int uElapse, NativeMethods.TimerProc lpTimerFunc);

			// Token: 0x060014D5 RID: 5333
			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "SetTimer")]
			public static extern IntPtr TrySetTimer(HandleRef hWnd, int nIDEvent, int uElapse, NativeMethods.TimerProc lpTimerFunc);

			// Token: 0x060014D6 RID: 5334
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern bool KillTimer(HandleRef hwnd, int idEvent);

			// Token: 0x060014D7 RID: 5335
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern bool IsWindowUnicode(HandleRef hWnd);

			// Token: 0x060014D8 RID: 5336
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern int GetDoubleClickTime();

			// Token: 0x060014D9 RID: 5337
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern bool IsWindowEnabled(HandleRef hWnd);

			// Token: 0x060014DA RID: 5338
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern IntPtr GetCursor();

			// Token: 0x060014DB RID: 5339
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern int ShowCursor(bool show);

			// Token: 0x060014DC RID: 5340
			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetMonitorInfo", SetLastError = true)]
			public static extern bool IntGetMonitorInfo(HandleRef hmonitor, [In] [Out] NativeMethods.MONITORINFOEX info);

			// Token: 0x060014DD RID: 5341
			[DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
			public static extern IntPtr MonitorFromWindow(HandleRef handle, int flags);

			// Token: 0x060014DE RID: 5342
			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			internal static extern int MapVirtualKey(int nVirtKey, int nMapType);

			// Token: 0x060014DF RID: 5343
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern IntPtr SetCapture(HandleRef hwnd);

			// Token: 0x060014E0 RID: 5344
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern IntPtr SetCursor(HandleRef hcursor);

			// Token: 0x060014E1 RID: 5345
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern IntPtr SetCursor(SafeHandle hcursor);

			// Token: 0x060014E2 RID: 5346
			[DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
			public static extern bool TrackMouseEvent(NativeMethods.TRACKMOUSEEVENT tme);

			// Token: 0x060014E3 RID: 5347
			[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
			public static extern NativeMethods.CursorHandle LoadCursor(HandleRef hInst, IntPtr iconId);

			// Token: 0x060014E4 RID: 5348
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern int GetTickCount();

			// Token: 0x060014E5 RID: 5349
			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "ScreenToClient", ExactSpelling = true, SetLastError = true)]
			public static extern int IntScreenToClient(HandleRef hWnd, [In] [Out] NativeMethods.POINT pt);

			// Token: 0x060014E6 RID: 5350
			[DllImport("user32.dll")]
			public static extern int MessageBeep(int uType);

			// Token: 0x060014E7 RID: 5351
			[DllImport("wtsapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			public static extern bool WTSQuerySessionInformation([In] IntPtr hServer, [In] int SessionId, [In] NativeMethods.WTS_INFO_CLASS WTSInfoClass, out IntPtr ppBuffer, out int BytesReturned);

			// Token: 0x060014E8 RID: 5352
			[DllImport("wtsapi32.dll", CharSet = CharSet.Auto)]
			public static extern bool WTSFreeMemory([In] IntPtr pMemory);

			// Token: 0x060014E9 RID: 5353
			[DllImport("shcore.dll")]
			internal static extern uint GetProcessDpiAwareness([In] HandleRef hProcess, out IntPtr awareness);

			// Token: 0x060014EA RID: 5354
			[DllImport("user32.dll", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool AdjustWindowRectExForDpi([In] [Out] ref NativeMethods.RECT lpRect, [In] int dwStyle, [MarshalAs(UnmanagedType.Bool)] [In] bool bMenu, [In] int dwExStyle, [In] int dpi);

			// Token: 0x060014EB RID: 5355
			[DllImport("user32.dll")]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool PhysicalToLogicalPointForPerMonitorDPI([In] HandleRef hWnd, [In] [Out] ref NativeMethods.POINT lpPoint);

			// Token: 0x060014EC RID: 5356
			[DllImport("user32.dll")]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool LogicalToPhysicalPointForPerMonitorDPI([In] HandleRef hWnd, [In] [Out] ref NativeMethods.POINT lpPoint);

			// Token: 0x060014ED RID: 5357
			[DllImport("user32.dll")]
			internal static extern DpiAwarenessContextHandle GetWindowDpiAwarenessContext([In] IntPtr hwnd);

			// Token: 0x060014EE RID: 5358
			[DllImport("user32.dll", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool AreDpiAwarenessContextsEqual([In] IntPtr dpiContextA, [In] IntPtr dpiContextB);

			// Token: 0x060014EF RID: 5359
			[DllImport("user32.dll", CharSet = CharSet.Unicode)]
			internal static extern uint GetDpiForWindow([In] HandleRef hwnd);

			// Token: 0x060014F0 RID: 5360
			[DllImport("user32.dll")]
			internal static extern uint GetDpiForSystem();

			// Token: 0x060014F1 RID: 5361
			[DllImport("user32.dll")]
			internal static extern NativeMethods.DPI_HOSTING_BEHAVIOR GetWindowDpiHostingBehavior(IntPtr hWnd);

			// Token: 0x060014F2 RID: 5362
			[DllImport("user32.dll")]
			internal static extern NativeMethods.DPI_HOSTING_BEHAVIOR GetThreadDpiHostingBehavior();

			// Token: 0x060014F3 RID: 5363
			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			internal static extern bool InSendMessage();

			// Token: 0x060014F4 RID: 5364
			[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
			public static extern int IsThemeActive();

			// Token: 0x060014F5 RID: 5365
			[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
			public static extern bool SetCaretPos(int x, int y);

			// Token: 0x060014F6 RID: 5366
			[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
			public static extern bool DestroyCaret();

			// Token: 0x060014F7 RID: 5367
			[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
			public static extern int GetCaretBlinkTime();

			// Token: 0x060014F8 RID: 5368
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
			public static extern bool GetStringTypeEx(uint locale, uint infoType, char[] sourceString, int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [Out] ushort[] charTypes);

			// Token: 0x060014F9 RID: 5369
			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			public static extern int GetSysColor(int nIndex);

			// Token: 0x060014FA RID: 5370
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern bool IsClipboardFormatAvailable(int format);

			// Token: 0x060014FB RID: 5371
			[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			internal static extern bool IsDebuggerPresent();

			// Token: 0x060014FC RID: 5372
			[DllImport("kernel32.dll", SetLastError = true)]
			public static extern bool QueryPerformanceCounter(out long lpPerformanceCount);

			// Token: 0x060014FD RID: 5373
			[DllImport("kernel32.dll", SetLastError = true)]
			public static extern bool QueryPerformanceFrequency(out long lpFrequency);

			// Token: 0x060014FE RID: 5374
			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			internal static extern int GetMessageTime();
		}

		// Token: 0x020002B8 RID: 696
		[Flags]
		internal enum PlaySoundFlags
		{
			// Token: 0x040017BB RID: 6075
			SND_SYNC = 0,
			// Token: 0x040017BC RID: 6076
			SND_ASYNC = 1,
			// Token: 0x040017BD RID: 6077
			SND_NODEFAULT = 2,
			// Token: 0x040017BE RID: 6078
			SND_MEMORY = 4,
			// Token: 0x040017BF RID: 6079
			SND_LOOP = 8,
			// Token: 0x040017C0 RID: 6080
			SND_NOSTOP = 16,
			// Token: 0x040017C1 RID: 6081
			SND_PURGE = 64,
			// Token: 0x040017C2 RID: 6082
			SND_APPLICATION = 128,
			// Token: 0x040017C3 RID: 6083
			SND_NOWAIT = 8192,
			// Token: 0x040017C4 RID: 6084
			SND_ALIAS = 65536,
			// Token: 0x040017C5 RID: 6085
			SND_FILENAME = 131072,
			// Token: 0x040017C6 RID: 6086
			SND_RESOURCE = 262144
		}
	}
}
