using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using Accessibility;
using Microsoft.Win32.SafeHandles;
using MS.Internal;
using MS.Internal.Interop;
using MS.Internal.WindowsBase;
using MS.Utility;

namespace MS.Win32
{
	// Token: 0x02000007 RID: 7
	[FriendAccessAllowed]
	internal sealed class UnsafeNativeMethods
	{
		// Token: 0x0600001B RID: 27 RVA: 0x000230C9 File Offset: 0x000216C9
		public static object PtrToStructure(IntPtr lparam, Type cls)
		{
			return Marshal.PtrToStructure(lparam, cls);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000230D2 File Offset: 0x000216D2
		public static T PtrToStructure<T>(IntPtr lParam)
		{
			return (T)((object)Marshal.PtrToStructure(lParam, typeof(T)));
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000230E9 File Offset: 0x000216E9
		public static void StructureToPtr(object structure, IntPtr ptr, bool fDeleteOld)
		{
			Marshal.StructureToPtr(structure, ptr, fDeleteOld);
		}

		// Token: 0x0600001E RID: 30
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int OleGetClipboard(ref IDataObject data);

		// Token: 0x0600001F RID: 31
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int OleSetClipboard(IDataObject pDataObj);

		// Token: 0x06000020 RID: 32
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int OleFlushClipboard();

		// Token: 0x06000021 RID: 33
		[DllImport("uxtheme.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
		public static extern int GetCurrentThemeName(StringBuilder pszThemeFileName, int dwMaxNameChars, StringBuilder pszColorBuff, int dwMaxColorChars, StringBuilder pszSizeBuff, int cchMaxSizeChars);

		// Token: 0x06000022 RID: 34
		[DllImport("dwmapi.dll", BestFitMapping = false)]
		public static extern int DwmIsCompositionEnabled(out int enabled);

		// Token: 0x06000023 RID: 35
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetCurrentThread();

		// Token: 0x06000024 RID: 36
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
		public static extern WindowMessage RegisterWindowMessage(string msg);

		// Token: 0x06000025 RID: 37
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern bool SetWindowPos(HandleRef hWnd, HandleRef hWndInsertAfter, int x, int y, int cx, int cy, int flags);

		// Token: 0x06000026 RID: 38
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr GetWindow(HandleRef hWnd, int uCmd);

		// Token: 0x06000027 RID: 39
		[DllImport("shcore.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern uint GetDpiForMonitor(HandleRef hMonitor, NativeMethods.MONITOR_DPI_TYPE dpiType, out uint dpiX, out uint dpiY);

		// Token: 0x06000028 RID: 40
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern bool IsProcessDPIAware();

		// Token: 0x06000029 RID: 41
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr OpenProcess(int dwDesiredAccess, bool fInherit, int dwProcessId);

		// Token: 0x0600002A RID: 42
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool EnableNonClientDpiScaling(HandleRef hWnd);

		// Token: 0x0600002B RID: 43
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int GetClassName(HandleRef hwnd, StringBuilder lpClassName, int nMaxCount);

		// Token: 0x0600002C RID: 44
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int MessageBox(HandleRef hWnd, string text, string caption, int type);

		// Token: 0x0600002D RID: 45
		[DllImport("uxtheme.dll", BestFitMapping = false, CharSet = CharSet.Auto, EntryPoint = "SetWindowTheme")]
		public static extern int CriticalSetWindowTheme(HandleRef hWnd, string subAppName, string subIdList);

		// Token: 0x0600002E RID: 46
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr CreateCompatibleBitmap(HandleRef hDC, int width, int height);

		// Token: 0x0600002F RID: 47
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateCompatibleBitmap", ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr CriticalCreateCompatibleBitmap(HandleRef hDC, int width, int height);

		// Token: 0x06000030 RID: 48
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "GetStockObject", SetLastError = true)]
		public static extern IntPtr CriticalGetStockObject(int stockObject);

		// Token: 0x06000031 RID: 49
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "FillRect", SetLastError = true)]
		public static extern int CriticalFillRect(IntPtr hdc, ref NativeMethods.RECT rcFill, IntPtr brush);

		// Token: 0x06000032 RID: 50
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern int GetBitmapBits(HandleRef hbmp, int cbBuffer, byte[] lpvBits);

		// Token: 0x06000033 RID: 51
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool ShowWindow(HandleRef hWnd, int nCmdShow);

		// Token: 0x06000034 RID: 52 RVA: 0x000230F3 File Offset: 0x000216F3
		public static void DeleteObject(HandleRef hObject)
		{
			HandleCollector.Remove((IntPtr)hObject, NativeMethods.CommonHandles.GDI);
			if (!UnsafeNativeMethods.IntDeleteObject(hObject))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00023114 File Offset: 0x00021714
		public static bool DeleteObjectNoThrow(HandleRef hObject)
		{
			HandleCollector.Remove((IntPtr)hObject, NativeMethods.CommonHandles.GDI);
			bool result = UnsafeNativeMethods.IntDeleteObject(hObject);
			Marshal.GetLastWin32Error();
			return result;
		}

		// Token: 0x06000036 RID: 54
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "DeleteObject", ExactSpelling = true, SetLastError = true)]
		public static extern bool IntDeleteObject(HandleRef hObject);

		// Token: 0x06000037 RID: 55
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr SelectObject(HandleRef hdc, IntPtr obj);

		// Token: 0x06000038 RID: 56
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr SelectObject(HandleRef hdc, NativeMethods.BitmapHandle obj);

		// Token: 0x06000039 RID: 57
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "SelectObject", ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr CriticalSelectObject(HandleRef hdc, IntPtr obj);

		// Token: 0x0600003A RID: 58
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int GetClipboardFormatName(int format, StringBuilder lpString, int cchMax);

		// Token: 0x0600003B RID: 59
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int RegisterClipboardFormat(string format);

		// Token: 0x0600003C RID: 60
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern bool BitBlt(HandleRef hDC, int x, int y, int nWidth, int nHeight, HandleRef hSrcDC, int xSrc, int ySrc, int dwRop);

		// Token: 0x0600003D RID: 61
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "PrintWindow", ExactSpelling = true, SetLastError = true)]
		public static extern bool CriticalPrintWindow(HandleRef hWnd, HandleRef hDC, int flags);

		// Token: 0x0600003E RID: 62
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "RedrawWindow", ExactSpelling = true)]
		public static extern bool CriticalRedrawWindow(HandleRef hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, int flags);

		// Token: 0x0600003F RID: 63
		[DllImport("shell32.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
		public static extern int DragQueryFile(HandleRef hDrop, int iFile, StringBuilder lpszFile, int cch);

		// Token: 0x06000040 RID: 64
		[DllImport("shell32.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
		public static extern IntPtr ShellExecute(HandleRef hwnd, string lpOperation, string lpFile, string lpParameters, string lpDirectory, int nShowCmd);

		// Token: 0x06000041 RID: 65
		[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool ShellExecuteEx([In] [Out] UnsafeNativeMethods.ShellExecuteInfo lpExecInfo);

		// Token: 0x06000042 RID: 66
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		public static extern int MultiByteToWideChar(int CodePage, int dwFlags, byte[] lpMultiByteStr, int cchMultiByte, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder lpWideCharStr, int cchWideChar);

		// Token: 0x06000043 RID: 67
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		public static extern int WideCharToMultiByte(int codePage, int flags, [MarshalAs(UnmanagedType.LPWStr)] string wideStr, int chars, [In] [Out] byte[] pOutBytes, int bufferBytes, IntPtr defaultChar, IntPtr pDefaultUsed);

		// Token: 0x06000044 RID: 68
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "RtlMoveMemory", ExactSpelling = true)]
		public static extern void CopyMemoryW(IntPtr pdst, string psrc, int cb);

		// Token: 0x06000045 RID: 69
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "RtlMoveMemory", ExactSpelling = true)]
		public static extern void CopyMemoryW(IntPtr pdst, char[] psrc, int cb);

		// Token: 0x06000046 RID: 70
		[DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory", ExactSpelling = true)]
		public static extern void CopyMemory(IntPtr pdst, byte[] psrc, int cb);

		// Token: 0x06000047 RID: 71
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetKeyboardState", SetLastError = true)]
		private static extern int IntGetKeyboardState(byte[] keystate);

		// Token: 0x06000048 RID: 72 RVA: 0x00023135 File Offset: 0x00021735
		public static void GetKeyboardState(byte[] keystate)
		{
			if (UnsafeNativeMethods.IntGetKeyboardState(keystate) == 0)
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x06000049 RID: 73
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleFileName", SetLastError = true)]
		private static extern int IntGetModuleFileName(HandleRef hModule, StringBuilder buffer, int length);

		// Token: 0x0600004A RID: 74 RVA: 0x00023148 File Offset: 0x00021748
		internal static string GetModuleFileName(HandleRef hModule)
		{
			StringBuilder stringBuilder = new StringBuilder(260);
			for (;;)
			{
				int num = UnsafeNativeMethods.IntGetModuleFileName(hModule, stringBuilder, stringBuilder.Capacity);
				if (num == 0)
				{
					break;
				}
				if (num != stringBuilder.Capacity)
				{
					goto IL_3A;
				}
				stringBuilder.EnsureCapacity(stringBuilder.Capacity * 2);
			}
			throw new Win32Exception();
			IL_3A:
			return stringBuilder.ToString();
		}

		// Token: 0x0600004B RID: 75
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool TranslateMessage([In] [Out] ref MSG msg);

		// Token: 0x0600004C RID: 76
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr DispatchMessage([In] ref MSG msg);

		// Token: 0x0600004D RID: 77
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "PostThreadMessage", SetLastError = true)]
		private static extern int IntPostThreadMessage(int id, int msg, IntPtr wparam, IntPtr lparam);

		// Token: 0x0600004E RID: 78 RVA: 0x00023195 File Offset: 0x00021795
		public static void PostThreadMessage(int id, int msg, IntPtr wparam, IntPtr lparam)
		{
			if (UnsafeNativeMethods.IntPostThreadMessage(id, msg, wparam, lparam) == 0)
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x0600004F RID: 79
		[DllImport("oleacc.dll")]
		internal static extern int ObjectFromLresult(IntPtr lResult, ref Guid iid, IntPtr wParam, [In] [Out] ref IAccessible ppvObject);

		// Token: 0x06000050 RID: 80
		[DllImport("user32.dll")]
		internal static extern bool IsWinEventHookInstalled(int winevent);

		// Token: 0x06000051 RID: 81
		[DllImport("ole32.dll", EntryPoint = "OleInitialize")]
		private static extern int IntOleInitialize(IntPtr val);

		// Token: 0x06000052 RID: 82 RVA: 0x000231A8 File Offset: 0x000217A8
		public static int OleInitialize()
		{
			return UnsafeNativeMethods.IntOleInitialize(IntPtr.Zero);
		}

		// Token: 0x06000053 RID: 83
		[DllImport("ole32.dll")]
		public static extern int CoRegisterPSClsid(ref Guid riid, ref Guid rclsid);

		// Token: 0x06000054 RID: 84
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool EnumThreadWindows(int dwThreadId, NativeMethods.EnumThreadWindowsCallback lpfn, HandleRef lParam);

		// Token: 0x06000055 RID: 85
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern int OleUninitialize();

		// Token: 0x06000056 RID: 86
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, EntryPoint = "CloseHandle", SetLastError = true)]
		private static extern bool IntCloseHandle(HandleRef handle);

		// Token: 0x06000057 RID: 87 RVA: 0x000231B4 File Offset: 0x000217B4
		public static bool CloseHandleNoThrow(HandleRef handle)
		{
			HandleCollector.Remove((IntPtr)handle, NativeMethods.CommonHandles.Kernel);
			bool result = UnsafeNativeMethods.IntCloseHandle(handle);
			Marshal.GetLastWin32Error();
			return result;
		}

		// Token: 0x06000058 RID: 88
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int CreateStreamOnHGlobal(IntPtr hGlobal, bool fDeleteOnRelease, ref System.Runtime.InteropServices.ComTypes.IStream istream);

		// Token: 0x06000059 RID: 89
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateCompatibleDC", SetLastError = true)]
		private static extern IntPtr IntCreateCompatibleDC(HandleRef hDC);

		// Token: 0x0600005A RID: 90
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateCompatibleDC", SetLastError = true)]
		public static extern IntPtr CriticalCreateCompatibleDC(HandleRef hDC);

		// Token: 0x0600005B RID: 91 RVA: 0x000231D5 File Offset: 0x000217D5
		public static IntPtr CreateCompatibleDC(HandleRef hDC)
		{
			IntPtr intPtr = UnsafeNativeMethods.IntCreateCompatibleDC(hDC);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			return HandleCollector.Add(intPtr, NativeMethods.CommonHandles.HDC);
		}

		// Token: 0x0600005C RID: 92
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, EntryPoint = "UnmapViewOfFile", SetLastError = true)]
		private static extern bool IntUnmapViewOfFile(HandleRef pvBaseAddress);

		// Token: 0x0600005D RID: 93 RVA: 0x000231FA File Offset: 0x000217FA
		public static bool UnmapViewOfFileNoThrow(HandleRef pvBaseAddress)
		{
			HandleCollector.Remove((IntPtr)pvBaseAddress, NativeMethods.CommonHandles.Kernel);
			bool result = UnsafeNativeMethods.IntUnmapViewOfFile(pvBaseAddress);
			Marshal.GetLastWin32Error();
			return result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0002321C File Offset: 0x0002181C
		public static bool EnableWindow(HandleRef hWnd, bool enable)
		{
			bool flag = NativeMethodsSetLastError.EnableWindow(hWnd, enable);
			if (!flag)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 0)
				{
					throw new Win32Exception(lastWin32Error);
				}
			}
			return flag;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00023243 File Offset: 0x00021843
		public static bool EnableWindowNoThrow(HandleRef hWnd, bool enable)
		{
			return NativeMethodsSetLastError.EnableWindow(hWnd, enable);
		}

		// Token: 0x06000060 RID: 96
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int GetObject(HandleRef hObject, int nSize, [In] [Out] NativeMethods.BITMAP bm);

		// Token: 0x06000061 RID: 97
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetFocus();

		// Token: 0x06000062 RID: 98
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetCursorPos", ExactSpelling = true, SetLastError = true)]
		private static extern bool IntGetCursorPos([In] [Out] NativeMethods.POINT pt);

		// Token: 0x06000063 RID: 99 RVA: 0x0002324C File Offset: 0x0002184C
		internal static bool GetCursorPos([In] [Out] NativeMethods.POINT pt)
		{
			bool flag = UnsafeNativeMethods.IntGetCursorPos(pt);
			if (!flag)
			{
				throw new Win32Exception();
			}
			return flag;
		}

		// Token: 0x06000064 RID: 100
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetCursorPos", ExactSpelling = true)]
		private static extern bool IntTryGetCursorPos([In] [Out] NativeMethods.POINT pt);

		// Token: 0x06000065 RID: 101 RVA: 0x0002325D File Offset: 0x0002185D
		internal static bool TryGetCursorPos([In] [Out] NativeMethods.POINT pt)
		{
			bool flag = UnsafeNativeMethods.IntTryGetCursorPos(pt);
			if (!flag)
			{
				pt.x = 0;
				pt.y = 0;
			}
			return flag;
		}

		// Token: 0x06000066 RID: 102
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int GetWindowThreadProcessId(HandleRef hWnd, out int lpdwProcessId);

		// Token: 0x06000067 RID: 103
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern short GetKeyState(int keyCode);

		// Token: 0x06000068 RID: 104
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true, PreserveSig = false)]
		public static extern void DoDragDrop(IDataObject dataObject, UnsafeNativeMethods.IOleDropSource dropSource, int allowedEffects, int[] finalEffect);

		// Token: 0x06000069 RID: 105
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		internal static extern void ReleaseStgMedium(ref STGMEDIUM medium);

		// Token: 0x0600006A RID: 106
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool InvalidateRect(HandleRef hWnd, IntPtr rect, bool erase);

		// Token: 0x0600006B RID: 107 RVA: 0x00023278 File Offset: 0x00021878
		internal static int GetWindowText(HandleRef hWnd, [Out] StringBuilder lpString, int nMaxCount)
		{
			int windowText = NativeMethodsSetLastError.GetWindowText(hWnd, lpString, nMaxCount);
			if (windowText == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 0)
				{
					throw new Win32Exception(lastWin32Error);
				}
			}
			return windowText;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000232A0 File Offset: 0x000218A0
		internal static int GetWindowTextLength(HandleRef hWnd)
		{
			int windowTextLength = NativeMethodsSetLastError.GetWindowTextLength(hWnd);
			if (windowTextLength == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 0)
				{
					throw new Win32Exception(lastWin32Error);
				}
			}
			return windowTextLength;
		}

		// Token: 0x0600006D RID: 109
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr GlobalAlloc(int uFlags, IntPtr dwBytes);

		// Token: 0x0600006E RID: 110
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr GlobalReAlloc(HandleRef handle, IntPtr bytes, int flags);

		// Token: 0x0600006F RID: 111
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr GlobalLock(HandleRef handle);

		// Token: 0x06000070 RID: 112
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern bool GlobalUnlock(HandleRef handle);

		// Token: 0x06000071 RID: 113
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr GlobalFree(HandleRef handle);

		// Token: 0x06000072 RID: 114
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr GlobalSize(HandleRef handle);

		// Token: 0x06000073 RID: 115
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern bool ImmSetConversionStatus(HandleRef hIMC, int conversion, int sentence);

		// Token: 0x06000074 RID: 116
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern bool ImmGetConversionStatus(HandleRef hIMC, ref int conversion, ref int sentence);

		// Token: 0x06000075 RID: 117
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr ImmGetContext(HandleRef hWnd);

		// Token: 0x06000076 RID: 118
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern bool ImmReleaseContext(HandleRef hWnd, HandleRef hIMC);

		// Token: 0x06000077 RID: 119
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr ImmAssociateContext(HandleRef hWnd, HandleRef hIMC);

		// Token: 0x06000078 RID: 120
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern bool ImmSetOpenStatus(HandleRef hIMC, bool open);

		// Token: 0x06000079 RID: 121
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern bool ImmGetOpenStatus(HandleRef hIMC);

		// Token: 0x0600007A RID: 122
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern bool ImmNotifyIME(HandleRef hIMC, int dwAction, int dwIndex, int dwValue);

		// Token: 0x0600007B RID: 123
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmGetProperty(HandleRef hkl, int flags);

		// Token: 0x0600007C RID: 124
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmGetCompositionString(HandleRef hIMC, int dwIndex, char[] lpBuf, int dwBufLen);

		// Token: 0x0600007D RID: 125
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmGetCompositionString(HandleRef hIMC, int dwIndex, byte[] lpBuf, int dwBufLen);

		// Token: 0x0600007E RID: 126
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmGetCompositionString(HandleRef hIMC, int dwIndex, int[] lpBuf, int dwBufLen);

		// Token: 0x0600007F RID: 127
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmGetCompositionString(HandleRef hIMC, int dwIndex, IntPtr lpBuf, int dwBufLen);

		// Token: 0x06000080 RID: 128
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmConfigureIME(HandleRef hkl, HandleRef hwnd, int dwData, IntPtr pvoid);

		// Token: 0x06000081 RID: 129
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmConfigureIME(HandleRef hkl, HandleRef hwnd, int dwData, [In] ref NativeMethods.REGISTERWORD registerWord);

		// Token: 0x06000082 RID: 130
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmSetCompositionWindow(HandleRef hIMC, [In] [Out] ref NativeMethods.COMPOSITIONFORM compform);

		// Token: 0x06000083 RID: 131
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern int ImmSetCandidateWindow(HandleRef hIMC, [In] [Out] ref NativeMethods.CANDIDATEFORM candform);

		// Token: 0x06000084 RID: 132
		[DllImport("imm32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr ImmGetDefaultIMEWnd(HandleRef hwnd);

		// Token: 0x06000085 RID: 133 RVA: 0x000232C8 File Offset: 0x000218C8
		internal static IntPtr SetFocus(HandleRef hWnd)
		{
			IntPtr zero = IntPtr.Zero;
			if (!UnsafeNativeMethods.TrySetFocus(hWnd, ref zero))
			{
				throw new Win32Exception();
			}
			return zero;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000232EC File Offset: 0x000218EC
		internal static bool TrySetFocus(HandleRef hWnd)
		{
			IntPtr zero = IntPtr.Zero;
			return UnsafeNativeMethods.TrySetFocus(hWnd, ref zero);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00023308 File Offset: 0x00021908
		internal static bool TrySetFocus(HandleRef hWnd, ref IntPtr result)
		{
			result = NativeMethodsSetLastError.SetFocus(hWnd);
			int lastWin32Error = Marshal.GetLastWin32Error();
			return !(result == IntPtr.Zero) || lastWin32Error == 0;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00023338 File Offset: 0x00021938
		internal static IntPtr GetParent(HandleRef hWnd)
		{
			IntPtr parent = NativeMethodsSetLastError.GetParent(hWnd);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (parent == IntPtr.Zero && lastWin32Error != 0)
			{
				throw new Win32Exception(lastWin32Error);
			}
			return parent;
		}

		// Token: 0x06000089 RID: 137
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetAncestor(HandleRef hWnd, int flags);

		// Token: 0x0600008A RID: 138
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern bool IsChild(HandleRef hWndParent, HandleRef hwnd);

		// Token: 0x0600008B RID: 139
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr SetParent(HandleRef hWnd, HandleRef hWndParent);

		// Token: 0x0600008C RID: 140
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, EntryPoint = "GetModuleHandle", SetLastError = true, ThrowOnUnmappableChar = true)]
		private static extern IntPtr IntGetModuleHandle(string modName);

		// Token: 0x0600008D RID: 141 RVA: 0x00023368 File Offset: 0x00021968
		internal static IntPtr GetModuleHandle(string modName)
		{
			IntPtr intPtr = UnsafeNativeMethods.IntGetModuleHandle(modName);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			return intPtr;
		}

		// Token: 0x0600008E RID: 142
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr CallWindowProc(IntPtr wndProc, IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x0600008F RID: 143
		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "DefWindowProcW")]
		public static extern IntPtr DefWindowProc(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x06000090 RID: 144
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress", SetLastError = true)]
		public static extern IntPtr IntGetProcAddress(HandleRef hModule, string lpProcName);

		// Token: 0x06000091 RID: 145 RVA: 0x00023383 File Offset: 0x00021983
		public static IntPtr GetProcAddress(HandleRef hModule, string lpProcName)
		{
			IntPtr intPtr = UnsafeNativeMethods.IntGetProcAddress(hModule, lpProcName);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			return intPtr;
		}

		// Token: 0x06000092 RID: 146
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress")]
		public static extern IntPtr GetProcAddressNoThrow(HandleRef hModule, string lpProcName);

		// Token: 0x06000093 RID: 147
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr LoadLibrary(string lpFileName);

		// Token: 0x06000094 RID: 148
		[Obsolete("Use LoadLibraryHelper.SafeLoadLibraryEx instead")]
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr LoadLibraryEx([MarshalAs(UnmanagedType.LPTStr)] [In] string lpFileName, IntPtr hFile, [In] UnsafeNativeMethods.LoadLibraryFlags dwFlags);

		// Token: 0x06000095 RID: 149
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool GetModuleHandleEx([In] UnsafeNativeMethods.GetModuleHandleFlags dwFlags, [MarshalAs(UnmanagedType.LPTStr)] [In] [Optional] string lpModuleName, out IntPtr hModule);

		// Token: 0x06000096 RID: 150
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool FreeLibrary([In] IntPtr hModule);

		// Token: 0x06000097 RID: 151
		[DllImport("user32.dll")]
		public static extern int GetSystemMetrics(SM nIndex);

		// Token: 0x06000098 RID: 152
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool SystemParametersInfo(int nAction, int nParam, ref NativeMethods.RECT rc, int nUpdate);

		// Token: 0x06000099 RID: 153
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool SystemParametersInfo(int nAction, int nParam, ref int value, int ignore);

		// Token: 0x0600009A RID: 154
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool SystemParametersInfo(int nAction, int nParam, ref bool value, int ignore);

		// Token: 0x0600009B RID: 155
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool SystemParametersInfo(int nAction, int nParam, ref NativeMethods.HIGHCONTRAST_I rc, int nUpdate);

		// Token: 0x0600009C RID: 156
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool SystemParametersInfo(int nAction, int nParam, [In] [Out] NativeMethods.NONCLIENTMETRICS metrics, int nUpdate);

		// Token: 0x0600009D RID: 157
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool GetSystemPowerStatus(ref NativeMethods.SYSTEM_POWER_STATUS systemPowerStatus);

		// Token: 0x0600009E RID: 158
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "ClientToScreen", ExactSpelling = true, SetLastError = true)]
		private static extern int IntClientToScreen(HandleRef hWnd, [In] [Out] NativeMethods.POINT pt);

		// Token: 0x0600009F RID: 159 RVA: 0x0002339F File Offset: 0x0002199F
		public static void ClientToScreen(HandleRef hWnd, [In] [Out] NativeMethods.POINT pt)
		{
			if (UnsafeNativeMethods.IntClientToScreen(hWnd, pt) == 0)
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x060000A0 RID: 160
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetDesktopWindow();

		// Token: 0x060000A1 RID: 161
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetForegroundWindow();

		// Token: 0x060000A2 RID: 162
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int RegisterDragDrop(HandleRef hwnd, UnsafeNativeMethods.IOleDropTarget target);

		// Token: 0x060000A3 RID: 163
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int RevokeDragDrop(HandleRef hwnd);

		// Token: 0x060000A4 RID: 164
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern bool PeekMessage([In] [Out] ref MSG msg, HandleRef hwnd, WindowMessage msgMin, WindowMessage msgMax, int remove);

		// Token: 0x060000A5 RID: 165
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
		public static extern bool SetProp(HandleRef hWnd, string propName, HandleRef data);

		// Token: 0x060000A6 RID: 166
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "PostMessage", SetLastError = true)]
		private static extern bool IntPostMessage(HandleRef hwnd, WindowMessage msg, IntPtr wparam, IntPtr lparam);

		// Token: 0x060000A7 RID: 167 RVA: 0x000233B0 File Offset: 0x000219B0
		internal static void PostMessage(HandleRef hwnd, WindowMessage msg, IntPtr wparam, IntPtr lparam)
		{
			if (!UnsafeNativeMethods.IntPostMessage(hwnd, msg, wparam, lparam))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x060000A8 RID: 168
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "PostMessage")]
		internal static extern bool TryPostMessage(HandleRef hwnd, WindowMessage msg, IntPtr wparam, IntPtr lparam);

		// Token: 0x060000A9 RID: 169
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern void NotifyWinEvent(int winEvent, HandleRef hwnd, int objType, int objID);

		// Token: 0x060000AA RID: 170
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "BeginPaint", ExactSpelling = true)]
		private static extern IntPtr IntBeginPaint(HandleRef hWnd, [In] [Out] ref NativeMethods.PAINTSTRUCT lpPaint);

		// Token: 0x060000AB RID: 171 RVA: 0x000233C3 File Offset: 0x000219C3
		public static IntPtr BeginPaint(HandleRef hWnd, [MarshalAs(UnmanagedType.LPStruct)] [In] [Out] ref NativeMethods.PAINTSTRUCT lpPaint)
		{
			return HandleCollector.Add(UnsafeNativeMethods.IntBeginPaint(hWnd, ref lpPaint), NativeMethods.CommonHandles.HDC);
		}

		// Token: 0x060000AC RID: 172
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "EndPaint", ExactSpelling = true)]
		private static extern bool IntEndPaint(HandleRef hWnd, ref NativeMethods.PAINTSTRUCT lpPaint);

		// Token: 0x060000AD RID: 173 RVA: 0x000233D6 File Offset: 0x000219D6
		public static bool EndPaint(HandleRef hWnd, [MarshalAs(UnmanagedType.LPStruct)] [In] ref NativeMethods.PAINTSTRUCT lpPaint)
		{
			HandleCollector.Remove(lpPaint.hdc, NativeMethods.CommonHandles.HDC);
			return UnsafeNativeMethods.IntEndPaint(hWnd, ref lpPaint);
		}

		// Token: 0x060000AE RID: 174
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetDC", ExactSpelling = true, SetLastError = true)]
		private static extern IntPtr IntGetDC(HandleRef hWnd);

		// Token: 0x060000AF RID: 175 RVA: 0x000233F0 File Offset: 0x000219F0
		public static IntPtr GetDC(HandleRef hWnd)
		{
			IntPtr intPtr = UnsafeNativeMethods.IntGetDC(hWnd);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			return HandleCollector.Add(intPtr, NativeMethods.CommonHandles.HDC);
		}

		// Token: 0x060000B0 RID: 176
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "ReleaseDC", ExactSpelling = true)]
		private static extern int IntReleaseDC(HandleRef hWnd, HandleRef hDC);

		// Token: 0x060000B1 RID: 177 RVA: 0x00023415 File Offset: 0x00021A15
		public static int ReleaseDC(HandleRef hWnd, HandleRef hDC)
		{
			HandleCollector.Remove((IntPtr)hDC, NativeMethods.CommonHandles.HDC);
			return UnsafeNativeMethods.IntReleaseDC(hWnd, hDC);
		}

		// Token: 0x060000B2 RID: 178
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern int GetDeviceCaps(HandleRef hDC, int nIndex);

		// Token: 0x060000B3 RID: 179
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetActiveWindow();

		// Token: 0x060000B4 RID: 180
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool SetForegroundWindow(HandleRef hWnd);

		// Token: 0x060000B5 RID: 181
		[DllImport("comdlg32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		internal static extern int CommDlgExtendedError();

		// Token: 0x060000B6 RID: 182
		[DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool GetOpenFileName([In] [Out] NativeMethods.OPENFILENAME_I ofn);

		// Token: 0x060000B7 RID: 183
		[DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool GetSaveFileName([In] [Out] NativeMethods.OPENFILENAME_I ofn);

		// Token: 0x060000B8 RID: 184
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool SetLayeredWindowAttributes(HandleRef hwnd, int crKey, byte bAlpha, int dwFlags);

		// Token: 0x060000B9 RID: 185
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, NativeMethods.POINT pptDst, NativeMethods.POINT pSizeDst, IntPtr hdcSrc, NativeMethods.POINT pptSrc, int crKey, ref NativeMethods.BLENDFUNCTION pBlend, int dwFlags);

		// Token: 0x060000BA RID: 186
		[DllImport("user32.dll", SetLastError = true)]
		public static extern IntPtr SetActiveWindow(HandleRef hWnd);

		// Token: 0x060000BB RID: 187
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "DestroyCursor", ExactSpelling = true)]
		private static extern bool IntDestroyCursor(IntPtr hCurs);

		// Token: 0x060000BC RID: 188 RVA: 0x0002342F File Offset: 0x00021A2F
		public static bool DestroyCursor(IntPtr hCurs)
		{
			return UnsafeNativeMethods.IntDestroyCursor(hCurs);
		}

		// Token: 0x060000BD RID: 189
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "DestroyIcon", SetLastError = true)]
		private static extern bool IntDestroyIcon(IntPtr hIcon);

		// Token: 0x060000BE RID: 190 RVA: 0x00023437 File Offset: 0x00021A37
		public static bool DestroyIcon(IntPtr hIcon)
		{
			bool result = UnsafeNativeMethods.IntDestroyIcon(hIcon);
			Marshal.GetLastWin32Error();
			return result;
		}

		// Token: 0x060000BF RID: 191
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "DeleteObject", SetLastError = true)]
		private static extern bool IntDeleteObject(IntPtr hObject);

		// Token: 0x060000C0 RID: 192 RVA: 0x00023447 File Offset: 0x00021A47
		public static bool DeleteObject(IntPtr hObject)
		{
			bool result = UnsafeNativeMethods.IntDeleteObject(hObject);
			Marshal.GetLastWin32Error();
			return result;
		}

		// Token: 0x060000C1 RID: 193
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateDIBSection", ExactSpelling = true, SetLastError = true)]
		private static extern NativeMethods.BitmapHandle PrivateCreateDIBSection(HandleRef hdc, ref NativeMethods.BITMAPINFO bitmapInfo, int iUsage, ref IntPtr ppvBits, UnsafeNativeMethods.SafeFileMappingHandle hSection, int dwOffset);

		// Token: 0x060000C2 RID: 194 RVA: 0x00023457 File Offset: 0x00021A57
		internal static NativeMethods.BitmapHandle CreateDIBSection(HandleRef hdc, ref NativeMethods.BITMAPINFO bitmapInfo, int iUsage, ref IntPtr ppvBits, UnsafeNativeMethods.SafeFileMappingHandle hSection, int dwOffset)
		{
			if (hSection == null)
			{
				hSection = new UnsafeNativeMethods.SafeFileMappingHandle(IntPtr.Zero);
			}
			NativeMethods.BitmapHandle bitmapHandle = UnsafeNativeMethods.PrivateCreateDIBSection(hdc, ref bitmapInfo, iUsage, ref ppvBits, hSection, dwOffset);
			Marshal.GetLastWin32Error();
			bool isInvalid = bitmapHandle.IsInvalid;
			return bitmapHandle;
		}

		// Token: 0x060000C3 RID: 195
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateBitmap", ExactSpelling = true, SetLastError = true)]
		private static extern NativeMethods.BitmapHandle PrivateCreateBitmap(int width, int height, int planes, int bitsPerPixel, byte[] lpvBits);

		// Token: 0x060000C4 RID: 196 RVA: 0x00023483 File Offset: 0x00021A83
		internal static NativeMethods.BitmapHandle CreateBitmap(int width, int height, int planes, int bitsPerPixel, byte[] lpvBits)
		{
			NativeMethods.BitmapHandle bitmapHandle = UnsafeNativeMethods.PrivateCreateBitmap(width, height, planes, bitsPerPixel, lpvBits);
			Marshal.GetLastWin32Error();
			bool isInvalid = bitmapHandle.IsInvalid;
			return bitmapHandle;
		}

		// Token: 0x060000C5 RID: 197
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "DestroyIcon", ExactSpelling = true, SetLastError = true)]
		private static extern bool PrivateDestroyIcon(HandleRef handle);

		// Token: 0x060000C6 RID: 198 RVA: 0x0002349D File Offset: 0x00021A9D
		internal static bool DestroyIcon(HandleRef handle)
		{
			HandleCollector.Remove((IntPtr)handle, NativeMethods.CommonHandles.Icon);
			bool result = UnsafeNativeMethods.PrivateDestroyIcon(handle);
			Marshal.GetLastWin32Error();
			return result;
		}

		// Token: 0x060000C7 RID: 199
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateIconIndirect", ExactSpelling = true, SetLastError = true)]
		private static extern NativeMethods.IconHandle PrivateCreateIconIndirect([MarshalAs(UnmanagedType.LPStruct)] [In] NativeMethods.ICONINFO iconInfo);

		// Token: 0x060000C8 RID: 200 RVA: 0x000234BE File Offset: 0x00021ABE
		internal static NativeMethods.IconHandle CreateIconIndirect([MarshalAs(UnmanagedType.LPStruct)] [In] NativeMethods.ICONINFO iconInfo)
		{
			NativeMethods.IconHandle iconHandle = UnsafeNativeMethods.PrivateCreateIconIndirect(iconInfo);
			Marshal.GetLastWin32Error();
			bool isInvalid = iconHandle.IsInvalid;
			return iconHandle;
		}

		// Token: 0x060000C9 RID: 201
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool IsWindow(HandleRef hWnd);

		// Token: 0x060000CA RID: 202
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "DeleteDC", ExactSpelling = true, SetLastError = true)]
		private static extern bool IntDeleteDC(HandleRef hDC);

		// Token: 0x060000CB RID: 203 RVA: 0x000234D3 File Offset: 0x00021AD3
		public static void DeleteDC(HandleRef hDC)
		{
			HandleCollector.Remove((IntPtr)hDC, NativeMethods.CommonHandles.HDC);
			if (!UnsafeNativeMethods.IntDeleteDC(hDC))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x060000CC RID: 204
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "DeleteDC", ExactSpelling = true, SetLastError = true)]
		private static extern bool IntCriticalDeleteDC(HandleRef hDC);

		// Token: 0x060000CD RID: 205 RVA: 0x000234F4 File Offset: 0x00021AF4
		public static void CriticalDeleteDC(HandleRef hDC)
		{
			HandleCollector.Remove((IntPtr)hDC, NativeMethods.CommonHandles.HDC);
			if (!UnsafeNativeMethods.IntCriticalDeleteDC(hDC))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x060000CE RID: 206
		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMessageW", ExactSpelling = true, SetLastError = true)]
		private static extern int IntGetMessageW([In] [Out] ref MSG msg, HandleRef hWnd, int uMsgFilterMin, int uMsgFilterMax);

		// Token: 0x060000CF RID: 207 RVA: 0x00023518 File Offset: 0x00021B18
		public static bool GetMessageW([In] [Out] ref MSG msg, HandleRef hWnd, int uMsgFilterMin, int uMsgFilterMax)
		{
			int num = UnsafeNativeMethods.IntGetMessageW(ref msg, hWnd, uMsgFilterMin, uMsgFilterMax);
			if (num == -1)
			{
				throw new Win32Exception();
			}
			return num != 0;
		}

		// Token: 0x060000D0 RID: 208
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "WindowFromPoint", ExactSpelling = true)]
		private static extern IntPtr IntWindowFromPoint(UnsafeNativeMethods.POINTSTRUCT pt);

		// Token: 0x060000D1 RID: 209 RVA: 0x00023545 File Offset: 0x00021B45
		public static IntPtr WindowFromPoint(int x, int y)
		{
			return UnsafeNativeMethods.IntWindowFromPoint(new UnsafeNativeMethods.POINTSTRUCT(x, y));
		}

		// Token: 0x060000D2 RID: 210
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, EntryPoint = "CreateWindowEx", SetLastError = true)]
		public static extern IntPtr IntCreateWindowEx(int dwExStyle, string lpszClassName, string lpszWindowName, int style, int x, int y, int width, int height, HandleRef hWndParent, HandleRef hMenu, HandleRef hInst, [MarshalAs(UnmanagedType.AsAny)] object pvParam);

		// Token: 0x060000D3 RID: 211 RVA: 0x00023554 File Offset: 0x00021B54
		public static IntPtr CreateWindowEx(int dwExStyle, string lpszClassName, string lpszWindowName, int style, int x, int y, int width, int height, HandleRef hWndParent, HandleRef hMenu, HandleRef hInst, [MarshalAs(UnmanagedType.AsAny)] object pvParam)
		{
			IntPtr intPtr = UnsafeNativeMethods.IntCreateWindowEx(dwExStyle, lpszClassName, lpszWindowName, style, x, y, width, height, hWndParent, hMenu, hInst, pvParam);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			return intPtr;
		}

		// Token: 0x060000D4 RID: 212
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "DestroyWindow", SetLastError = true)]
		public static extern bool IntDestroyWindow(HandleRef hWnd);

		// Token: 0x060000D5 RID: 213 RVA: 0x0002358D File Offset: 0x00021B8D
		public static void DestroyWindow(HandleRef hWnd)
		{
			if (!UnsafeNativeMethods.IntDestroyWindow(hWnd))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x060000D6 RID: 214
		[DllImport("user32.dll")]
		internal static extern IntPtr SetWinEventHook(int eventMin, int eventMax, IntPtr hmodWinEventProc, NativeMethods.WinEventProcDef WinEventReentrancyFilter, uint idProcess, uint idThread, int dwFlags);

		// Token: 0x060000D7 RID: 215
		[DllImport("user32.dll")]
		internal static extern bool UnhookWinEvent(IntPtr winEventHook);

		// Token: 0x060000D8 RID: 216 RVA: 0x0002359D File Offset: 0x00021B9D
		public static void EnumChildWindows(HandleRef hwndParent, UnsafeNativeMethods.EnumChildrenCallback lpEnumFunc, HandleRef lParam)
		{
			UnsafeNativeMethods.IntEnumChildWindows(hwndParent, lpEnumFunc, lParam);
		}

		// Token: 0x060000D9 RID: 217
		[DllImport("user32.dll", EntryPoint = "EnumChildWindows", ExactSpelling = true)]
		private static extern bool IntEnumChildWindows(HandleRef hwndParent, UnsafeNativeMethods.EnumChildrenCallback lpEnumFunc, HandleRef lParam);

		// Token: 0x060000DA RID: 218
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int GetWindowRgn(HandleRef hWnd, HandleRef hRgn);

		// Token: 0x060000DB RID: 219
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool PtInRegion(HandleRef hRgn, int X, int Y);

		// Token: 0x060000DC RID: 220
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr CreateRectRgn(int x1, int y1, int x2, int y2);

		// Token: 0x060000DD RID: 221
		[DllImport("oleaut32.dll")]
		private static extern int VariantClear(IntPtr pObject);

		// Token: 0x060000DE RID: 222
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern uint GetRawInputDeviceList([In] [Out] NativeMethods.RAWINPUTDEVICELIST[] ridl, [In] [Out] ref uint numDevices, uint sizeInBytes);

		// Token: 0x060000DF RID: 223
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern uint GetRawInputDeviceInfo(IntPtr hDevice, uint command, [In] ref NativeMethods.RID_DEVICE_INFO ridInfo, ref uint sizeInBytes);

		// Token: 0x060000E0 RID: 224
		[DllImport("user32.dll")]
		internal static extern IntPtr GetMenu([In] HandleRef hWnd);

		// Token: 0x060000E1 RID: 225
		[DllImport("user32.dll")]
		internal static extern DpiAwarenessContextHandle SetThreadDpiAwarenessContext(DpiAwarenessContextHandle dpiContext);

		// Token: 0x060000E2 RID: 226
		[DllImport("user32.dll")]
		internal static extern DpiAwarenessContextHandle GetThreadDpiAwarenessContext();

		// Token: 0x060000E3 RID: 227
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, NativeMethods.MonitorEnumProc lpfnEnum, IntPtr lParam);

		// Token: 0x060000E4 RID: 228
		[DllImport("wldp.dll", ExactSpelling = true)]
		internal static extern int WldpIsDynamicCodePolicyEnabled(out bool enabled);

		// Token: 0x060000E5 RID: 229
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetTempFileName", SetLastError = true)]
		internal static extern uint _GetTempFileName(string tmpPath, string prefix, uint uniqueIdOrZero, StringBuilder tmpFileName);

		// Token: 0x060000E6 RID: 230 RVA: 0x000235A8 File Offset: 0x00021BA8
		internal static uint GetTempFileName(string tmpPath, string prefix, uint uniqueIdOrZero, StringBuilder tmpFileName)
		{
			uint num = UnsafeNativeMethods._GetTempFileName(tmpPath, prefix, uniqueIdOrZero, tmpFileName);
			if (num == 0U)
			{
				throw new Win32Exception();
			}
			return num;
		}

		// Token: 0x060000E7 RID: 231
		[DllImport("shell32.dll", BestFitMapping = false, CharSet = CharSet.Auto, ThrowOnUnmappableChar = true)]
		internal static extern int ExtractIconEx(string szExeFileName, int nIconIndex, out NativeMethods.IconHandle phiconLarge, out NativeMethods.IconHandle phiconSmall, int nIcons);

		// Token: 0x060000E8 RID: 232
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern NativeMethods.IconHandle CreateIcon(IntPtr hInstance, int nWidth, int nHeight, byte cPlanes, byte cBitsPixel, byte[] lpbANDbits, byte[] lpbXORbits);

		// Token: 0x060000E9 RID: 233
		[DllImport("user32.dll", SetLastError = true)]
		public static extern bool CreateCaret(HandleRef hwnd, NativeMethods.BitmapHandle hbitmap, int width, int height);

		// Token: 0x060000EA RID: 234
		[DllImport("user32.dll", SetLastError = true)]
		public static extern bool ShowCaret(HandleRef hwnd);

		// Token: 0x060000EB RID: 235
		[DllImport("user32.dll", SetLastError = true)]
		public static extern bool HideCaret(HandleRef hwnd);

		// Token: 0x060000EC RID: 236
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool ShowWindowAsync(HandleRef hWnd, int nCmdShow);

		// Token: 0x060000ED RID: 237
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, EntryPoint = "LoadImage", SetLastError = true, ThrowOnUnmappableChar = true)]
		internal static extern NativeMethods.IconHandle LoadImageIcon(IntPtr hinst, string stName, int nType, int cxDesired, int cyDesired, int nFlags);

		// Token: 0x060000EE RID: 238
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, EntryPoint = "LoadImage", SetLastError = true, ThrowOnUnmappableChar = true)]
		internal static extern NativeMethods.CursorHandle LoadImageCursor(IntPtr hinst, string stName, int nType, int cxDesired, int cyDesired, int nFlags);

		// Token: 0x060000EF RID: 239
		[DllImport("urlmon.dll", ExactSpelling = true)]
		internal static extern int CoInternetIsFeatureEnabled(int featureEntry, int dwFlags);

		// Token: 0x060000F0 RID: 240
		[DllImport("urlmon.dll", ExactSpelling = true)]
		internal static extern int CoInternetSetFeatureEnabled(int featureEntry, int dwFlags, bool fEnable);

		// Token: 0x060000F1 RID: 241
		[DllImport("urlmon.dll", ExactSpelling = true)]
		internal static extern int CoInternetIsFeatureZoneElevationEnabled([MarshalAs(UnmanagedType.LPWStr)] string szFromURL, [MarshalAs(UnmanagedType.LPWStr)] string szToURL, UnsafeNativeMethods.IInternetSecurityManager secMgr, int dwFlags);

		// Token: 0x060000F2 RID: 242
		[DllImport("PresentationHost_cor3.dll", EntryPoint = "ProcessUnhandledException")]
		internal static extern void ProcessUnhandledException_DLL([MarshalAs(UnmanagedType.BStr)] string errMsg);

		// Token: 0x060000F3 RID: 243
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool GetVersionEx([In] [Out] NativeMethods.OSVERSIONINFOEX ver);

		// Token: 0x060000F4 RID: 244
		[DllImport("urlmon.dll", ExactSpelling = true)]
		internal static extern int CoInternetCreateSecurityManager([MarshalAs(UnmanagedType.Interface)] object pIServiceProvider, [MarshalAs(UnmanagedType.Interface)] out object ppISecurityManager, int dwReserved);

		// Token: 0x060000F5 RID: 245
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern IntPtr LocalFree(IntPtr hMem);

		// Token: 0x060000F6 RID: 246
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
		internal static extern SafeFileHandle CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, [In] NativeMethods.SECURITY_ATTRIBUTES lpSecurityAttributes, int dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile);

		// Token: 0x060000F7 RID: 247
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		internal static extern IntPtr GetMessageExtraInfo();

		// Token: 0x060000F8 RID: 248
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, EntryPoint = "WaitForMultipleObjectsEx", SetLastError = true)]
		private static extern int IntWaitForMultipleObjectsEx(int nCount, IntPtr[] pHandles, bool bWaitAll, int dwMilliseconds, bool bAlertable);

		// Token: 0x060000F9 RID: 249 RVA: 0x000235BC File Offset: 0x00021BBC
		internal static int WaitForMultipleObjectsEx(int nCount, IntPtr[] pHandles, bool bWaitAll, int dwMilliseconds, bool bAlertable)
		{
			int num = UnsafeNativeMethods.IntWaitForMultipleObjectsEx(nCount, pHandles, bWaitAll, dwMilliseconds, bAlertable);
			if (num == -1)
			{
				throw new Win32Exception();
			}
			return num;
		}

		// Token: 0x060000FA RID: 250
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "MsgWaitForMultipleObjectsEx", ExactSpelling = true, SetLastError = true)]
		private static extern int IntMsgWaitForMultipleObjectsEx(int nCount, IntPtr[] pHandles, int dwMilliseconds, int dwWakeMask, int dwFlags);

		// Token: 0x060000FB RID: 251 RVA: 0x000235D3 File Offset: 0x00021BD3
		internal static int MsgWaitForMultipleObjectsEx(int nCount, IntPtr[] pHandles, int dwMilliseconds, int dwWakeMask, int dwFlags)
		{
			int num = UnsafeNativeMethods.IntMsgWaitForMultipleObjectsEx(nCount, pHandles, dwMilliseconds, dwWakeMask, dwFlags);
			if (num == -1)
			{
				throw new Win32Exception();
			}
			return num;
		}

		// Token: 0x060000FC RID: 252
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Unicode, EntryPoint = "RegisterClassEx", SetLastError = true)]
		internal static extern ushort IntRegisterClassEx(NativeMethods.WNDCLASSEX_D wc_d);

		// Token: 0x060000FD RID: 253 RVA: 0x000235EA File Offset: 0x00021BEA
		internal static ushort RegisterClassEx(NativeMethods.WNDCLASSEX_D wc_d)
		{
			ushort num = UnsafeNativeMethods.IntRegisterClassEx(wc_d);
			if (num == 0)
			{
				throw new Win32Exception();
			}
			return num;
		}

		// Token: 0x060000FE RID: 254
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, EntryPoint = "UnregisterClass", SetLastError = true)]
		internal static extern int IntUnregisterClass(IntPtr atomString, IntPtr hInstance);

		// Token: 0x060000FF RID: 255 RVA: 0x000235FB File Offset: 0x00021BFB
		internal static void UnregisterClass(IntPtr atomString, IntPtr hInstance)
		{
			if (UnsafeNativeMethods.IntUnregisterClass(atomString, hInstance) == 0)
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x06000100 RID: 256
		[DllImport("user32.dll", EntryPoint = "ChangeWindowMessageFilter", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool IntChangeWindowMessageFilter(WindowMessage message, MSGFLT dwFlag);

		// Token: 0x06000101 RID: 257
		[DllImport("user32.dll", EntryPoint = "ChangeWindowMessageFilterEx", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool IntChangeWindowMessageFilterEx(IntPtr hwnd, WindowMessage message, MSGFLT action, [In] [Out] [Optional] ref CHANGEFILTERSTRUCT pChangeFilterStruct);

		// Token: 0x06000102 RID: 258 RVA: 0x0002360C File Offset: 0x00021C0C
		internal static MS.Internal.Interop.HRESULT ChangeWindowMessageFilterEx(IntPtr hwnd, WindowMessage message, MSGFLT action, out MSGFLTINFO extStatus)
		{
			extStatus = MSGFLTINFO.NONE;
			if (!Utilities.IsOSVistaOrNewer)
			{
				return MS.Internal.Interop.HRESULT.S_FALSE;
			}
			if (!Utilities.IsOSWindows7OrNewer)
			{
				if (!UnsafeNativeMethods.IntChangeWindowMessageFilter(message, action))
				{
					return (MS.Internal.Interop.HRESULT)Win32Error.GetLastError();
				}
				return MS.Internal.Interop.HRESULT.S_OK;
			}
			else
			{
				CHANGEFILTERSTRUCT changefilterstruct = new CHANGEFILTERSTRUCT
				{
					cbSize = (uint)Marshal.SizeOf(typeof(CHANGEFILTERSTRUCT))
				};
				if (!UnsafeNativeMethods.IntChangeWindowMessageFilterEx(hwnd, message, action, ref changefilterstruct))
				{
					return (MS.Internal.Interop.HRESULT)Win32Error.GetLastError();
				}
				extStatus = changefilterstruct.ExtStatus;
				return MS.Internal.Interop.HRESULT.S_OK;
			}
		}

		// Token: 0x06000103 RID: 259
		[DllImport("urlmon.dll", BestFitMapping = false, CharSet = CharSet.Ansi, ExactSpelling = true, ThrowOnUnmappableChar = true)]
		private static extern MS.Internal.Interop.HRESULT ObtainUserAgentString(int dwOption, StringBuilder userAgent, ref int length);

		// Token: 0x06000104 RID: 260 RVA: 0x00023690 File Offset: 0x00021C90
		internal static string ObtainUserAgentString()
		{
			int capacity = 260;
			StringBuilder stringBuilder = new StringBuilder(capacity);
			MS.Internal.Interop.HRESULT hrLeft = UnsafeNativeMethods.ObtainUserAgentString(0, stringBuilder, ref capacity);
			if (hrLeft == MS.Internal.Interop.HRESULT.E_OUTOFMEMORY)
			{
				stringBuilder = new StringBuilder(capacity);
				hrLeft = UnsafeNativeMethods.ObtainUserAgentString(0, stringBuilder, ref capacity);
			}
			hrLeft.ThrowIfFailed();
			return stringBuilder.ToString();
		}

		// Token: 0x06000105 RID: 261
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		internal static extern IntPtr SendMessage(IntPtr hWnd, WindowMessage msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x06000106 RID: 262
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "SendMessage")]
		internal static extern IntPtr UnsafeSendMessage(IntPtr hWnd, WindowMessage msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x06000107 RID: 263
		[DllImport("user32.dll")]
		internal unsafe static extern IntPtr RegisterPowerSettingNotification(IntPtr hRecipient, Guid* pGuid, int Flags);

		// Token: 0x06000108 RID: 264
		[DllImport("user32.dll")]
		internal static extern IntPtr UnregisterPowerSettingNotification(IntPtr hPowerNotify);

		// Token: 0x06000109 RID: 265
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern IntPtr SendMessage(HandleRef hWnd, WindowMessage msg, IntPtr wParam, NativeMethods.IconHandle iconHandle);

		// Token: 0x0600010A RID: 266
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		internal static extern void SetLastError(int dwErrorCode);

		// Token: 0x0600010B RID: 267
		[DllImport("user32.dll")]
		public static extern bool GetLayeredWindowAttributes(HandleRef hwnd, IntPtr pcrKey, IntPtr pbAlpha, IntPtr pdwFlags);

		// Token: 0x0600010C RID: 268
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
		internal static extern UnsafeNativeMethods.SafeFileMappingHandle CreateFileMapping(SafeFileHandle hFile, NativeMethods.SECURITY_ATTRIBUTES lpFileMappingAttributes, int flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, string lpName);

		// Token: 0x0600010D RID: 269
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern UnsafeNativeMethods.SafeViewOfFileHandle MapViewOfFileEx(UnsafeNativeMethods.SafeFileMappingHandle hFileMappingObject, int dwDesiredAccess, int dwFileOffsetHigh, int dwFileOffsetLow, IntPtr dwNumberOfBytesToMap, IntPtr lpBaseAddress);

		// Token: 0x0600010E RID: 270 RVA: 0x000236E0 File Offset: 0x00021CE0
		internal static IntPtr SetWindowLong(HandleRef hWnd, int nIndex, IntPtr dwNewLong)
		{
			IntPtr result = IntPtr.Zero;
			if (IntPtr.Size == 4)
			{
				int value = NativeMethodsSetLastError.SetWindowLong(hWnd, nIndex, NativeMethods.IntPtrToInt32(dwNewLong));
				result = new IntPtr(value);
			}
			else
			{
				result = NativeMethodsSetLastError.SetWindowLongPtr(hWnd, nIndex, dwNewLong);
			}
			return result;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000236E0 File Offset: 0x00021CE0
		internal static IntPtr CriticalSetWindowLong(HandleRef hWnd, int nIndex, IntPtr dwNewLong)
		{
			IntPtr result = IntPtr.Zero;
			if (IntPtr.Size == 4)
			{
				int value = NativeMethodsSetLastError.SetWindowLong(hWnd, nIndex, NativeMethods.IntPtrToInt32(dwNewLong));
				result = new IntPtr(value);
			}
			else
			{
				result = NativeMethodsSetLastError.SetWindowLongPtr(hWnd, nIndex, dwNewLong);
			}
			return result;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00023720 File Offset: 0x00021D20
		internal static IntPtr CriticalSetWindowLong(HandleRef hWnd, int nIndex, NativeMethods.WndProc dwNewLong)
		{
			int lastWin32Error;
			IntPtr intPtr;
			if (IntPtr.Size == 4)
			{
				int value = NativeMethodsSetLastError.SetWindowLongWndProc(hWnd, nIndex, dwNewLong);
				lastWin32Error = Marshal.GetLastWin32Error();
				intPtr = new IntPtr(value);
			}
			else
			{
				intPtr = NativeMethodsSetLastError.SetWindowLongPtrWndProc(hWnd, nIndex, dwNewLong);
				lastWin32Error = Marshal.GetLastWin32Error();
			}
			if (intPtr == IntPtr.Zero && lastWin32Error != 0)
			{
				throw new Win32Exception(lastWin32Error);
			}
			return intPtr;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00023778 File Offset: 0x00021D78
		internal static IntPtr GetWindowLongPtr(HandleRef hWnd, int nIndex)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (IntPtr.Size == 4)
			{
				int windowLong = NativeMethodsSetLastError.GetWindowLong(hWnd, nIndex);
				int lastWin32Error = Marshal.GetLastWin32Error();
				intPtr = new IntPtr(windowLong);
			}
			else
			{
				intPtr = NativeMethodsSetLastError.GetWindowLongPtr(hWnd, nIndex);
				int lastWin32Error = Marshal.GetLastWin32Error();
			}
			if (intPtr == IntPtr.Zero)
			{
			}
			return intPtr;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000237CC File Offset: 0x00021DCC
		internal static int GetWindowLong(HandleRef hWnd, int nIndex)
		{
			IntPtr intPtr = IntPtr.Zero;
			int num;
			if (IntPtr.Size == 4)
			{
				num = NativeMethodsSetLastError.GetWindowLong(hWnd, nIndex);
				int lastWin32Error = Marshal.GetLastWin32Error();
				intPtr = new IntPtr(num);
			}
			else
			{
				intPtr = NativeMethodsSetLastError.GetWindowLongPtr(hWnd, nIndex);
				int lastWin32Error = Marshal.GetLastWin32Error();
				num = NativeMethods.IntPtrToInt32(intPtr);
			}
			if (intPtr == IntPtr.Zero)
			{
			}
			return num;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00023828 File Offset: 0x00021E28
		internal static NativeMethods.WndProc GetWindowLongWndProc(HandleRef hWnd)
		{
			NativeMethods.WndProc wndProc;
			int lastWin32Error;
			if (IntPtr.Size == 4)
			{
				wndProc = NativeMethodsSetLastError.GetWindowLongWndProc(hWnd, -4);
				lastWin32Error = Marshal.GetLastWin32Error();
			}
			else
			{
				wndProc = NativeMethodsSetLastError.GetWindowLongPtrWndProc(hWnd, -4);
				lastWin32Error = Marshal.GetLastWin32Error();
			}
			if (wndProc == null)
			{
				throw new Win32Exception(lastWin32Error);
			}
			return wndProc;
		}

		// Token: 0x06000114 RID: 276
		[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
		internal static extern bool PlaySound([In] string soundName, IntPtr hmod, SafeNativeMethods.PlaySoundFlags soundFlags);

		// Token: 0x06000115 RID: 277
		[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "InternetGetCookieExW", ExactSpelling = true, SetLastError = true)]
		internal static extern bool InternetGetCookieEx([In] string Url, [In] string cookieName, [Out] StringBuilder cookieData, [In] [Out] ref uint pchCookieData, uint flags, IntPtr reserved);

		// Token: 0x06000116 RID: 278
		[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "InternetSetCookieExW", ExactSpelling = true, SetLastError = true)]
		internal static extern uint InternetSetCookieEx([In] string Url, [In] string CookieName, [In] string cookieData, uint flags, [In] string p3pHeader);

		// Token: 0x06000117 RID: 279
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		internal static extern int GetLocaleInfoW(int locale, int type, string data, int dataSize);

		// Token: 0x06000118 RID: 280
		[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int FindNLSString(int locale, uint flags, [MarshalAs(UnmanagedType.LPWStr)] string sourceString, int sourceCount, [MarshalAs(UnmanagedType.LPWStr)] string findString, int findCount, out int found);

		// Token: 0x06000119 RID: 281
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, EntryPoint = "SetWindowText", SetLastError = true)]
		private static extern bool IntSetWindowText(HandleRef hWnd, string text);

		// Token: 0x0600011A RID: 282 RVA: 0x0002386C File Offset: 0x00021E6C
		internal static void SetWindowText(HandleRef hWnd, string text)
		{
			if (!UnsafeNativeMethods.IntSetWindowText(hWnd, text))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x0600011B RID: 283
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetIconInfo", SetLastError = true)]
		private static extern bool GetIconInfoImpl(HandleRef hIcon, [Out] UnsafeNativeMethods.ICONINFO_IMPL piconinfo);

		// Token: 0x0600011C RID: 284 RVA: 0x00023880 File Offset: 0x00021E80
		internal static void GetIconInfo(HandleRef hIcon, out NativeMethods.ICONINFO piconinfo)
		{
			bool flag = false;
			piconinfo = new NativeMethods.ICONINFO();
			UnsafeNativeMethods.ICONINFO_IMPL iconinfo_IMPL = new UnsafeNativeMethods.ICONINFO_IMPL();
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				flag = UnsafeNativeMethods.GetIconInfoImpl(hIcon, iconinfo_IMPL);
				Marshal.GetLastWin32Error();
				if (flag)
				{
					piconinfo.hbmMask = NativeMethods.BitmapHandle.CreateFromHandle(iconinfo_IMPL.hbmMask, true);
					piconinfo.hbmColor = NativeMethods.BitmapHandle.CreateFromHandle(iconinfo_IMPL.hbmColor, true);
					piconinfo.fIcon = iconinfo_IMPL.fIcon;
					piconinfo.xHotspot = iconinfo_IMPL.xHotspot;
					piconinfo.yHotspot = iconinfo_IMPL.yHotspot;
				}
			}
			if (!flag)
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x0600011D RID: 285
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowPlacement", ExactSpelling = true, SetLastError = true)]
		private static extern bool IntGetWindowPlacement(HandleRef hWnd, ref NativeMethods.WINDOWPLACEMENT placement);

		// Token: 0x0600011E RID: 286 RVA: 0x0002391C File Offset: 0x00021F1C
		internal static void GetWindowPlacement(HandleRef hWnd, ref NativeMethods.WINDOWPLACEMENT placement)
		{
			if (!UnsafeNativeMethods.IntGetWindowPlacement(hWnd, ref placement))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x0600011F RID: 287
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowPlacement", ExactSpelling = true, SetLastError = true)]
		private static extern bool IntSetWindowPlacement(HandleRef hWnd, [In] ref NativeMethods.WINDOWPLACEMENT placement);

		// Token: 0x06000120 RID: 288 RVA: 0x0002392D File Offset: 0x00021F2D
		internal static void SetWindowPlacement(HandleRef hWnd, [In] ref NativeMethods.WINDOWPLACEMENT placement)
		{
			if (!UnsafeNativeMethods.IntSetWindowPlacement(hWnd, ref placement))
			{
				throw new Win32Exception();
			}
		}

		// Token: 0x06000121 RID: 289
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto)]
		internal static extern bool SystemParametersInfo(int nAction, int nParam, [In] [Out] NativeMethods.ANIMATIONINFO anim, int nUpdate);

		// Token: 0x06000122 RID: 290
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, ThrowOnUnmappableChar = true)]
		internal static extern bool SystemParametersInfo(int nAction, int nParam, [In] [Out] NativeMethods.ICONMETRICS metrics, int nUpdate);

		// Token: 0x06000123 RID: 291
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
		public static extern bool BeginPanningFeedback(HandleRef hwnd);

		// Token: 0x06000124 RID: 292
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
		public static extern bool UpdatePanningFeedback(HandleRef hwnd, int lTotalOverpanOffsetX, int lTotalOverpanOffsetY, bool fInInertia);

		// Token: 0x06000125 RID: 293
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
		public static extern bool EndPanningFeedback(HandleRef hwnd, bool fAnimateBack);

		// Token: 0x06000126 RID: 294
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool SetEvent(IntPtr hEvent);

		// Token: 0x06000127 RID: 295
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern int SetEvent([In] SafeWaitHandle hHandle);

		// Token: 0x06000128 RID: 296
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern int WaitForSingleObject([In] SafeWaitHandle hHandle, [In] int dwMilliseconds);

		// Token: 0x06000129 RID: 297
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		internal static extern int GetMouseMovePointsEx(uint cbSize, [In] ref NativeMethods.MOUSEMOVEPOINT pointsIn, [Out] NativeMethods.MOUSEMOVEPOINT[] pointsBufferOut, int nBufPoints, uint resolution);

		// Token: 0x0600012A RID: 298
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool GetFileSizeEx(SafeFileHandle hFile, ref UnsafeNativeMethods.LARGE_INTEGER lpFileSize);

		// Token: 0x0600012B RID: 299
		[DllImport("advapi32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
		internal static extern bool ConvertStringSecurityDescriptorToSecurityDescriptor(string stringSecurityDescriptor, int stringSDRevision, ref IntPtr securityDescriptor, IntPtr securityDescriptorSize);

		// Token: 0x0600012C RID: 300
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
		internal static extern UnsafeNativeMethods.SafeFileMappingHandle OpenFileMapping(int dwDesiredAccess, bool bInheritHandle, string lpName);

		// Token: 0x0600012D RID: 301
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern IntPtr VirtualAlloc(IntPtr lpAddress, UIntPtr dwSize, int flAllocationType, int flProtect);

		// Token: 0x0600012E RID: 302
		[DllImport("ole32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern int OleIsCurrentClipboard(IDataObject pDataObj);

		// Token: 0x0600012F RID: 303
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		internal static extern int GetOEMCP();

		// Token: 0x06000130 RID: 304
		[DllImport("ntdll.dll")]
		internal static extern int RtlNtStatusToDosError(int Status);

		// Token: 0x06000131 RID: 305 RVA: 0x00022F7B File Offset: 0x0002157B
		internal static bool NtSuccess(int err)
		{
			return err >= 0;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0002393E File Offset: 0x00021F3E
		internal static void NtCheck(int err)
		{
			if (!UnsafeNativeMethods.NtSuccess(err))
			{
				throw new Win32Exception(UnsafeNativeMethods.RtlNtStatusToDosError(err));
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00023954 File Offset: 0x00021F54
		internal static int SafeReleaseComObject(object o)
		{
			int result = 0;
			if (o != null && Marshal.IsComObject(o))
			{
				result = Marshal.ReleaseComObject(o);
			}
			return result;
		}

		// Token: 0x06000134 RID: 308
		[DllImport("Wininet.dll", EntryPoint = "GetUrlCacheConfigInfoW", SetLastError = true)]
		internal static extern bool GetUrlCacheConfigInfo(ref NativeMethods.InternetCacheConfigInfo pInternetCacheConfigInfo, ref uint cbCacheConfigInfo, uint fieldControl);

		// Token: 0x06000135 RID: 309
		[DllImport("WtsApi32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool WTSRegisterSessionNotification(IntPtr hwnd, uint dwFlags);

		// Token: 0x06000136 RID: 310
		[DllImport("WtsApi32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool WTSUnRegisterSessionNotification(IntPtr hwnd);

		// Token: 0x06000137 RID: 311
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr GetCurrentProcess();

		// Token: 0x06000138 RID: 312
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool DuplicateHandle(IntPtr hSourceProcess, SafeWaitHandle hSourceHandle, IntPtr hTargetProcessHandle, out IntPtr hTargetHandle, uint dwDesiredAccess, bool fInheritHandle, uint dwOptions);

		// Token: 0x06000139 RID: 313
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool IsIconic(IntPtr hWnd);

		// Token: 0x0600013A RID: 314 RVA: 0x00023978 File Offset: 0x00021F78
		public static HandleRef SetWindowsHookEx(UnsafeNativeMethods.HookType idHook, UnsafeNativeMethods.HookProc lpfn, IntPtr hMod, int dwThreadId)
		{
			IntPtr intPtr = UnsafeNativeMethods.IntSetWindowsHookEx(idHook, lpfn, hMod, dwThreadId);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			return new HandleRef(lpfn, intPtr);
		}

		// Token: 0x0600013B RID: 315
		[DllImport("user32.dll", EntryPoint = "SetWindowsHookExW", SetLastError = true)]
		private static extern IntPtr IntSetWindowsHookEx(UnsafeNativeMethods.HookType idHook, UnsafeNativeMethods.HookProc lpfn, IntPtr hMod, int dwThreadId);

		// Token: 0x0600013C RID: 316
		[DllImport("user32.dll", SetLastError = true)]
		public static extern bool UnhookWindowsHookEx(HandleRef hhk);

		// Token: 0x0600013D RID: 317
		[DllImport("user32.dll", SetLastError = true)]
		public static extern IntPtr CallNextHookEx(HandleRef hhk, int nCode, IntPtr wParam, IntPtr lParam);

		// Token: 0x0600013E RID: 318
		[DllImport("msctf.dll")]
		internal static extern int TF_CreateThreadMgr(out UnsafeNativeMethods.ITfThreadMgr threadManager);

		// Token: 0x0600013F RID: 319
		[DllImport("msctf.dll")]
		public static extern int TF_CreateInputProcessorProfiles(out UnsafeNativeMethods.ITfInputProcessorProfiles profiles);

		// Token: 0x06000140 RID: 320
		[DllImport("msctf.dll")]
		public static extern int TF_CreateDisplayAttributeMgr(out UnsafeNativeMethods.ITfDisplayAttributeMgr dam);

		// Token: 0x06000141 RID: 321
		[DllImport("msctf.dll")]
		public static extern int TF_CreateCategoryMgr(out UnsafeNativeMethods.ITfCategoryMgr catmgr);

		// Token: 0x04000719 RID: 1817
		public const int MB_PRECOMPOSED = 1;

		// Token: 0x0400071A RID: 1818
		public const int MB_COMPOSITE = 2;

		// Token: 0x0400071B RID: 1819
		public const int MB_USEGLYPHCHARS = 4;

		// Token: 0x0400071C RID: 1820
		public const int MB_ERR_INVALID_CHARS = 8;

		// Token: 0x0400071D RID: 1821
		public const int WAIT_FAILED = -1;

		// Token: 0x0400071E RID: 1822
		internal const uint INTERNET_COOKIE_THIRD_PARTY = 16U;

		// Token: 0x0400071F RID: 1823
		internal const uint INTERNET_COOKIE_EVALUATE_P3P = 64U;

		// Token: 0x04000720 RID: 1824
		internal const uint INTERNET_COOKIE_IS_RESTRICTED = 512U;

		// Token: 0x04000721 RID: 1825
		internal const uint COOKIE_STATE_REJECT = 5U;

		// Token: 0x04000722 RID: 1826
		public const int PROCESS_VM_READ = 16;

		// Token: 0x04000723 RID: 1827
		public const int PROCESS_QUERY_INFORMATION = 1024;

		// Token: 0x04000724 RID: 1828
		internal static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);

		// Token: 0x04000725 RID: 1829
		internal const int PAGE_NOACCESS = 1;

		// Token: 0x04000726 RID: 1830
		internal const int PAGE_READONLY = 2;

		// Token: 0x04000727 RID: 1831
		internal const int PAGE_READWRITE = 4;

		// Token: 0x04000728 RID: 1832
		internal const int PAGE_WRITECOPY = 8;

		// Token: 0x04000729 RID: 1833
		internal const int PAGE_EXECUTE = 16;

		// Token: 0x0400072A RID: 1834
		internal const int PAGE_EXECUTE_READ = 32;

		// Token: 0x0400072B RID: 1835
		internal const int PAGE_EXECUTE_READWRITE = 64;

		// Token: 0x0400072C RID: 1836
		internal const int PAGE_EXECUTE_WRITECOPY = 128;

		// Token: 0x0400072D RID: 1837
		internal const int PAGE_GUARD = 256;

		// Token: 0x0400072E RID: 1838
		internal const int PAGE_NOCACHE = 512;

		// Token: 0x0400072F RID: 1839
		internal const int PAGE_WRITECOMBINE = 1024;

		// Token: 0x04000730 RID: 1840
		internal const int MEM_COMMIT = 4096;

		// Token: 0x04000731 RID: 1841
		internal const int MEM_RESERVE = 8192;

		// Token: 0x04000732 RID: 1842
		internal const int MEM_DECOMMIT = 16384;

		// Token: 0x04000733 RID: 1843
		internal const int MEM_RELEASE = 32768;

		// Token: 0x04000734 RID: 1844
		internal const int MEM_FREE = 65536;

		// Token: 0x04000735 RID: 1845
		internal const int MEM_PRIVATE = 131072;

		// Token: 0x04000736 RID: 1846
		internal const int MEM_MAPPED = 262144;

		// Token: 0x04000737 RID: 1847
		internal const int MEM_RESET = 524288;

		// Token: 0x04000738 RID: 1848
		internal const int MEM_TOP_DOWN = 1048576;

		// Token: 0x04000739 RID: 1849
		internal const int MEM_WRITE_WATCH = 2097152;

		// Token: 0x0400073A RID: 1850
		internal const int MEM_PHYSICAL = 4194304;

		// Token: 0x0400073B RID: 1851
		internal const int MEM_4MB_PAGES = -2147483648;

		// Token: 0x0400073C RID: 1852
		internal const int SEC_FILE = 8388608;

		// Token: 0x0400073D RID: 1853
		internal const int SEC_IMAGE = 16777216;

		// Token: 0x0400073E RID: 1854
		internal const int SEC_RESERVE = 67108864;

		// Token: 0x0400073F RID: 1855
		internal const int SEC_COMMIT = 134217728;

		// Token: 0x04000740 RID: 1856
		internal const int SEC_NOCACHE = 268435456;

		// Token: 0x04000741 RID: 1857
		internal const int MEM_IMAGE = 16777216;

		// Token: 0x04000742 RID: 1858
		internal const int WRITE_WATCH_FLAG_RESET = 1;

		// Token: 0x04000743 RID: 1859
		internal const int SECTION_ALL_ACCESS = 983071;

		// Token: 0x04000744 RID: 1860
		internal const int STANDARD_RIGHTS_REQUIRED = 983040;

		// Token: 0x04000745 RID: 1861
		internal const int SECTION_QUERY = 1;

		// Token: 0x04000746 RID: 1862
		internal const int SECTION_MAP_WRITE = 2;

		// Token: 0x04000747 RID: 1863
		internal const int SECTION_MAP_READ = 4;

		// Token: 0x04000748 RID: 1864
		internal const int SECTION_MAP_EXECUTE = 8;

		// Token: 0x04000749 RID: 1865
		internal const int SECTION_EXTEND_SIZE = 16;

		// Token: 0x0400074A RID: 1866
		internal const int FILE_MAP_COPY = 1;

		// Token: 0x0400074B RID: 1867
		internal const int FILE_MAP_WRITE = 2;

		// Token: 0x0400074C RID: 1868
		internal const int FILE_MAP_READ = 4;

		// Token: 0x0400074D RID: 1869
		internal const int FILE_MAP_ALL_ACCESS = 983071;

		// Token: 0x0400074E RID: 1870
		internal const int SDDL_REVISION_1 = 1;

		// Token: 0x0400074F RID: 1871
		internal const int SDDL_REVISION = 1;

		// Token: 0x04000750 RID: 1872
		public const int EventObjectUIFragmentCreate = 1879048191;

		// Token: 0x04000751 RID: 1873
		internal const int STATUS_SUCCESS = 0;

		// Token: 0x04000752 RID: 1874
		internal const int STATUS_TIMEOUT = 258;

		// Token: 0x04000753 RID: 1875
		internal const int STATUS_BUFFER_TOO_SMALL = -1073741789;

		// Token: 0x04000754 RID: 1876
		public const int DUPLICATE_CLOSE_SOURCE = 1;

		// Token: 0x04000755 RID: 1877
		public const int DUPLICATE_SAME_ACCESS = 2;

		// Token: 0x04000756 RID: 1878
		public const int TF_CLIENTID_NULL = 0;

		// Token: 0x04000757 RID: 1879
		public const char TS_CHAR_EMBEDDED = '￼';

		// Token: 0x04000758 RID: 1880
		public const char TS_CHAR_REGION = '\0';

		// Token: 0x04000759 RID: 1881
		public const char TS_CHAR_REPLACEMENT = '�';

		// Token: 0x0400075A RID: 1882
		public const int TS_DEFAULT_SELECTION = -1;

		// Token: 0x0400075B RID: 1883
		public const int TS_S_ASYNC = 262912;

		// Token: 0x0400075C RID: 1884
		public const int TS_E_NOSELECTION = -2147220987;

		// Token: 0x0400075D RID: 1885
		public const int TS_E_NOLAYOUT = -2147220986;

		// Token: 0x0400075E RID: 1886
		public const int TS_E_INVALIDPOINT = -2147220985;

		// Token: 0x0400075F RID: 1887
		public const int TS_E_SYNCHRONOUS = -2147220984;

		// Token: 0x04000760 RID: 1888
		public const int TS_E_READONLY = -2147220983;

		// Token: 0x04000761 RID: 1889
		public const int TS_E_FORMAT = -2147220982;

		// Token: 0x04000762 RID: 1890
		public const int TF_INVALID_COOKIE = -1;

		// Token: 0x04000763 RID: 1891
		public const int TF_DICTATION_ON = 1;

		// Token: 0x04000764 RID: 1892
		public const int TF_COMMANDING_ON = 8;

		// Token: 0x04000765 RID: 1893
		public static readonly Guid IID_ITextStoreACPSink = new Guid(584338580U, 42009, 17730, 162, 114, 174, 38, 9, 62, 206, 207);

		// Token: 0x04000766 RID: 1894
		public static readonly Guid IID_ITfThreadFocusSink = new Guid(3237075724U, 14880, 16476, 163, 3, 150, 182, 1, 10, 136, 95);

		// Token: 0x04000767 RID: 1895
		public static readonly Guid IID_ITfTextEditSink = new Guid(2166871049U, 52435, 18051, 150, 122, 180, 61, 91, 72, 43, 247);

		// Token: 0x04000768 RID: 1896
		public static readonly Guid IID_ITfLanguageProfileNotifySink = new Guid(1137311253U, 62612, 19479, 157, 226, 184, 164, 172, 53, 10, 168);

		// Token: 0x04000769 RID: 1897
		public static readonly Guid IID_ITfCompartmentEventSink = new Guid(1950006623U, 62061, 18655, 140, 197, 35, 132, 146, 65, 155, 100);

		// Token: 0x0400076A RID: 1898
		public static readonly Guid IID_ITfTransitoryExtensionSink = new Guid(2786396527U, 7255, 18451, 138, 21, 85, 238, 110, 90, 131, 156);

		// Token: 0x0400076B RID: 1899
		public static readonly Guid GUID_TFCAT_TIP_KEYBOARD = new Guid(880041059U, 45808, 18308, 139, 103, 94, 18, 200, 112, 26, 49);

		// Token: 0x0400076C RID: 1900
		public static readonly Guid GUID_PROP_ATTRIBUTE = new Guid(884233840, 29990, 4562, 161, 71, 0, 16, 90, 39, 153, 181);

		// Token: 0x0400076D RID: 1901
		public static readonly Guid GUID_PROP_LANGID = new Guid(847302176U, 32818, 4562, 182, 3, 0, 16, 90, 39, 153, 181);

		// Token: 0x0400076E RID: 1902
		public static readonly Guid GUID_PROP_READING = new Guid(1415837632U, 36401, 4562, 191, 70, 0, 16, 90, 39, 153, 181);

		// Token: 0x0400076F RID: 1903
		public static readonly Guid GUID_PROP_INPUTSCOPE = new Guid(387177818, 26855, 19035, 154, 246, 89, 42, 89, 92, 119, 141);

		// Token: 0x04000770 RID: 1904
		public static readonly Guid GUID_COMPARTMENT_KEYBOARD_DISABLED = new Guid(1906684499, 6481, 18027, 159, 188, 156, 136, 8, 250, 132, 242);

		// Token: 0x04000771 RID: 1905
		public static Guid GUID_COMPARTMENT_KEYBOARD_OPENCLOSE = new Guid(1478965933, 443, 16740, 149, 198, 117, 91, 160, 181, 22, 45);

		// Token: 0x04000772 RID: 1906
		public static readonly Guid GUID_COMPARTMENT_HANDWRITING_OPENCLOSE = new Guid(4188941419U, 6246, 17249, 175, 114, 122, 163, 9, 72, 137, 14);

		// Token: 0x04000773 RID: 1907
		public static readonly Guid GUID_COMPARTMENT_SPEECH_DISABLED = new Guid(1455801863, 1795, 20057, 142, 82, 203, 200, 78, 139, 190, 53);

		// Token: 0x04000774 RID: 1908
		public static readonly Guid GUID_COMPARTMENT_SPEECH_OPENCLOSE = new Guid(1414359651U, 58088, 18258, 187, 209, 0, 9, 96, 188, 160, 131);

		// Token: 0x04000775 RID: 1909
		public static readonly Guid GUID_COMPARTMENT_SPEECH_GLOBALSTATE = new Guid(710213262, 3336, 17932, 167, 93, 135, 3, 95, 244, 54, 197);

		// Token: 0x04000776 RID: 1910
		public static readonly Guid GUID_COMPARTMENT_KEYBOARD_INPUTMODE_CONVERSION = new Guid(3438304728U, 19079, 4567, 166, 226, 0, 6, 91, 132, 67, 92);

		// Token: 0x04000777 RID: 1911
		public static readonly Guid GUID_COMPARTMENT_KEYBOARD_INPUTMODE_SENTENCE = new Guid(3438304729U, 19079, 4567, 166, 226, 0, 6, 91, 132, 67, 92);

		// Token: 0x04000778 RID: 1912
		public static readonly Guid GUID_COMPARTMENT_TRANSITORYEXTENSION = new Guid(2346928117U, 51104, 4567, 180, 8, 0, 6, 91, 132, 67, 92);

		// Token: 0x04000779 RID: 1913
		public static readonly Guid GUID_COMPARTMENT_TRANSITORYEXTENSION_DOCUMENTMANAGER = new Guid(2346928119U, 51104, 4567, 180, 8, 0, 6, 91, 132, 67, 92);

		// Token: 0x0400077A RID: 1914
		public static readonly Guid GUID_COMPARTMENT_TRANSITORYEXTENSION_PARENT = new Guid(2346928120U, 51104, 4567, 180, 8, 0, 6, 91, 132, 67, 92);

		// Token: 0x0400077B RID: 1915
		public static readonly Guid Clsid_SpeechTip = new Guid(3703402408U, 815, 4563, 181, 177, 0, 192, 79, 195, 36, 161);

		// Token: 0x0400077C RID: 1916
		public static readonly Guid Guid_Null = new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

		// Token: 0x0400077D RID: 1917
		public static readonly Guid IID_ITfFnCustomSpeechCommand = new Guid(4238787401U, 41263, 17315, 141, 214, 90, 90, 66, 130, 87, 123);

		// Token: 0x0400077E RID: 1918
		public static readonly Guid IID_ITfFnReconversion = new Guid("4cea93c0-0a58-11d3-8df0-00105a2799b5");

		// Token: 0x0400077F RID: 1919
		public static readonly Guid IID_ITfFnConfigure = new Guid(2297784262U, 5975, 18936, 161, 178, 137, 35, 76, 30, 239, 249);

		// Token: 0x04000780 RID: 1920
		public static readonly Guid IID_ITfFnConfigureRegisterWord = new Guid(3147137162U, 28047, 19402, 132, 0, 83, 144, 181, 134, 174, 223);

		// Token: 0x04000781 RID: 1921
		public static readonly Guid TSATTRID_Font_FaceName = new Guid(3040259766U, 1339, 20152, 182, 90, 80, 218, 30, 129, 231, 46);

		// Token: 0x04000782 RID: 1922
		public static readonly Guid TSATTRID_Font_SizePts = new Guid(3360240386U, 42473, 17773, 175, 4, 128, 5, 228, 19, 15, 3);

		// Token: 0x04000783 RID: 1923
		public static readonly Guid TSATTRID_Font_Style_Height = new Guid(2123592823, 4838, 17803, 146, 106, 31, 164, 78, 232, 243, 145);

		// Token: 0x04000784 RID: 1924
		public static readonly Guid TSATTRID_Text_VerticalWriting = new Guid(1807384981, 1135, 20137, 179, 17, 151, 253, 102, 196, 39, 75);

		// Token: 0x04000785 RID: 1925
		public static readonly Guid TSATTRID_Text_Orientation = new Guid(1806397567U, 34693, 19513, 139, 82, 150, 248, 120, 48, 63, 251);

		// Token: 0x04000786 RID: 1926
		public static readonly Guid TSATTRID_Text_ReadOnly = new Guid(2239981079U, 56882, 19197, 165, 15, 162, 219, 17, 14, 110, 77);

		// Token: 0x04000787 RID: 1927
		public static readonly Guid GUID_SYSTEM_FUNCTIONPROVIDER = new Guid("9a698bb0-0f21-11d3-8df1-00105a2799b5");

		// Token: 0x0200021B RID: 539
		private struct POINTSTRUCT
		{
			// Token: 0x060011E1 RID: 4577 RVA: 0x0005F68A File Offset: 0x0005DC8A
			public POINTSTRUCT(int x, int y)
			{
				this.x = x;
				this.y = y;
			}

			// Token: 0x04001651 RID: 5713
			public int x;

			// Token: 0x04001652 RID: 5714
			public int y;
		}

		// Token: 0x0200021C RID: 540
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal class ShellExecuteInfo
		{
			// Token: 0x04001653 RID: 5715
			public int cbSize;

			// Token: 0x04001654 RID: 5716
			public UnsafeNativeMethods.ShellExecuteFlags fMask;

			// Token: 0x04001655 RID: 5717
			public IntPtr hwnd;

			// Token: 0x04001656 RID: 5718
			public string lpVerb;

			// Token: 0x04001657 RID: 5719
			public string lpFile;

			// Token: 0x04001658 RID: 5720
			public string lpParameters;

			// Token: 0x04001659 RID: 5721
			public string lpDirectory;

			// Token: 0x0400165A RID: 5722
			public int nShow;

			// Token: 0x0400165B RID: 5723
			public IntPtr hInstApp;

			// Token: 0x0400165C RID: 5724
			public IntPtr lpIDList;

			// Token: 0x0400165D RID: 5725
			public string lpClass;

			// Token: 0x0400165E RID: 5726
			public IntPtr hkeyClass;

			// Token: 0x0400165F RID: 5727
			public int dwHotKey;

			// Token: 0x04001660 RID: 5728
			public IntPtr hIcon;

			// Token: 0x04001661 RID: 5729
			public IntPtr hProcess;
		}

		// Token: 0x0200021D RID: 541
		[Flags]
		internal enum ShellExecuteFlags
		{
			// Token: 0x04001663 RID: 5731
			SEE_MASK_CLASSNAME = 1,
			// Token: 0x04001664 RID: 5732
			SEE_MASK_CLASSKEY = 3,
			// Token: 0x04001665 RID: 5733
			SEE_MASK_NOCLOSEPROCESS = 64,
			// Token: 0x04001666 RID: 5734
			SEE_MASK_FLAG_DDEWAIT = 256,
			// Token: 0x04001667 RID: 5735
			SEE_MASK_DOENVSUBST = 512,
			// Token: 0x04001668 RID: 5736
			SEE_MASK_FLAG_NO_UI = 1024,
			// Token: 0x04001669 RID: 5737
			SEE_MASK_UNICODE = 16384,
			// Token: 0x0400166A RID: 5738
			SEE_MASK_NO_CONSOLE = 32768,
			// Token: 0x0400166B RID: 5739
			SEE_MASK_ASYNCOK = 1048576,
			// Token: 0x0400166C RID: 5740
			SEE_MASK_HMONITOR = 2097152,
			// Token: 0x0400166D RID: 5741
			SEE_MASK_NOZONECHECKS = 8388608,
			// Token: 0x0400166E RID: 5742
			SEE_MASK_NOQUERYCLASSSTORE = 16777216,
			// Token: 0x0400166F RID: 5743
			SEE_MASK_WAITFORINPUTIDLE = 33554432
		}

		// Token: 0x0200021E RID: 542
		[Flags]
		internal enum LoadLibraryFlags : uint
		{
			// Token: 0x04001671 RID: 5745
			None = 0U,
			// Token: 0x04001672 RID: 5746
			DONT_RESOLVE_DLL_REFERENCES = 1U,
			// Token: 0x04001673 RID: 5747
			LOAD_IGNORE_CODE_AUTHZ_LEVEL = 16U,
			// Token: 0x04001674 RID: 5748
			LOAD_LIBRARY_AS_DATAFILE = 2U,
			// Token: 0x04001675 RID: 5749
			LOAD_LIBRARY_AS_DATAFILE_EXCLUSIVE = 64U,
			// Token: 0x04001676 RID: 5750
			LOAD_LIBRARY_AS_IMAGE_RESOURCE = 32U,
			// Token: 0x04001677 RID: 5751
			LOAD_LIBRARY_SEARCH_APPLICATION_DIR = 512U,
			// Token: 0x04001678 RID: 5752
			LOAD_LIBRARY_SEARCH_DEFAULT_DIRS = 4096U,
			// Token: 0x04001679 RID: 5753
			LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR = 256U,
			// Token: 0x0400167A RID: 5754
			LOAD_LIBRARY_SEARCH_SYSTEM32 = 2048U,
			// Token: 0x0400167B RID: 5755
			LOAD_LIBRARY_SEARCH_USER_DIRS = 1024U,
			// Token: 0x0400167C RID: 5756
			LOAD_WITH_ALTERED_SEARCH_PATH = 8U
		}

		// Token: 0x0200021F RID: 543
		[Flags]
		internal enum GetModuleHandleFlags : uint
		{
			// Token: 0x0400167E RID: 5758
			None = 0U,
			// Token: 0x0400167F RID: 5759
			GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS = 4U,
			// Token: 0x04001680 RID: 5760
			GET_MODULE_HANDLE_EX_FLAG_PIN = 1U,
			// Token: 0x04001681 RID: 5761
			GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT = 2U
		}

		// Token: 0x02000220 RID: 544
		// (Invoke) Token: 0x060011E4 RID: 4580
		public delegate bool EnumChildrenCallback(IntPtr hwnd, IntPtr lParam);

		// Token: 0x02000221 RID: 545
		public enum EXTENDED_NAME_FORMAT
		{
			// Token: 0x04001683 RID: 5763
			NameUnknown,
			// Token: 0x04001684 RID: 5764
			NameFullyQualifiedDN,
			// Token: 0x04001685 RID: 5765
			NameSamCompatible,
			// Token: 0x04001686 RID: 5766
			NameDisplay,
			// Token: 0x04001687 RID: 5767
			NameUniqueId = 6,
			// Token: 0x04001688 RID: 5768
			NameCanonical,
			// Token: 0x04001689 RID: 5769
			NameUserPrincipal,
			// Token: 0x0400168A RID: 5770
			NameCanonicalEx,
			// Token: 0x0400168B RID: 5771
			NameServicePrincipal
		}

		// Token: 0x02000222 RID: 546
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00000122-0000-0000-C000-000000000046")]
		[ComImport]
		public interface IOleDropTarget
		{
			// Token: 0x060011E7 RID: 4583
			[PreserveSig]
			int OleDragEnter([MarshalAs(UnmanagedType.Interface)] [In] object pDataObj, [MarshalAs(UnmanagedType.U4)] [In] int grfKeyState, [MarshalAs(UnmanagedType.U8)] [In] long pt, [In] [Out] ref int pdwEffect);

			// Token: 0x060011E8 RID: 4584
			[PreserveSig]
			int OleDragOver([MarshalAs(UnmanagedType.U4)] [In] int grfKeyState, [MarshalAs(UnmanagedType.U8)] [In] long pt, [In] [Out] ref int pdwEffect);

			// Token: 0x060011E9 RID: 4585
			[PreserveSig]
			int OleDragLeave();

			// Token: 0x060011EA RID: 4586
			[PreserveSig]
			int OleDrop([MarshalAs(UnmanagedType.Interface)] [In] object pDataObj, [MarshalAs(UnmanagedType.U4)] [In] int grfKeyState, [MarshalAs(UnmanagedType.U8)] [In] long pt, [In] [Out] ref int pdwEffect);
		}

		// Token: 0x02000223 RID: 547
		[Guid("00000121-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleDropSource
		{
			// Token: 0x060011EB RID: 4587
			[PreserveSig]
			int OleQueryContinueDrag(int fEscapePressed, [MarshalAs(UnmanagedType.U4)] [In] int grfKeyState);

			// Token: 0x060011EC RID: 4588
			[PreserveSig]
			int OleGiveFeedback([MarshalAs(UnmanagedType.U4)] [In] int dwEffect);
		}

		// Token: 0x02000224 RID: 548
		[Guid("B196B289-BAB4-101A-B69C-00AA00341D07")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleControlSite
		{
			// Token: 0x060011ED RID: 4589
			[PreserveSig]
			int OnControlInfoChanged();

			// Token: 0x060011EE RID: 4590
			[PreserveSig]
			int LockInPlaceActive(int fLock);

			// Token: 0x060011EF RID: 4591
			[PreserveSig]
			int GetExtendedControl([MarshalAs(UnmanagedType.IDispatch)] out object ppDisp);

			// Token: 0x060011F0 RID: 4592
			[PreserveSig]
			int TransformCoords([In] [Out] NativeMethods.POINT pPtlHimetric, [In] [Out] NativeMethods.POINTF pPtfContainer, [MarshalAs(UnmanagedType.U4)] [In] int dwFlags);

			// Token: 0x060011F1 RID: 4593
			[PreserveSig]
			int TranslateAccelerator([In] ref MSG pMsg, [MarshalAs(UnmanagedType.U4)] [In] int grfModifiers);

			// Token: 0x060011F2 RID: 4594
			[PreserveSig]
			int OnFocus(int fGotFocus);

			// Token: 0x060011F3 RID: 4595
			[PreserveSig]
			int ShowPropertyFrame();
		}

		// Token: 0x02000225 RID: 549
		[Guid("00000118-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleClientSite
		{
			// Token: 0x060011F4 RID: 4596
			[PreserveSig]
			int SaveObject();

			// Token: 0x060011F5 RID: 4597
			[PreserveSig]
			int GetMoniker([MarshalAs(UnmanagedType.U4)] [In] int dwAssign, [MarshalAs(UnmanagedType.U4)] [In] int dwWhichMoniker, [MarshalAs(UnmanagedType.Interface)] out object moniker);

			// Token: 0x060011F6 RID: 4598
			[PreserveSig]
			int GetContainer(out UnsafeNativeMethods.IOleContainer container);

			// Token: 0x060011F7 RID: 4599
			[PreserveSig]
			int ShowObject();

			// Token: 0x060011F8 RID: 4600
			[PreserveSig]
			int OnShowWindow(int fShow);

			// Token: 0x060011F9 RID: 4601
			[PreserveSig]
			int RequestNewObjectLayout();
		}

		// Token: 0x02000226 RID: 550
		[Guid("00000119-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleInPlaceSite
		{
			// Token: 0x060011FA RID: 4602
			IntPtr GetWindow();

			// Token: 0x060011FB RID: 4603
			[PreserveSig]
			int ContextSensitiveHelp(int fEnterMode);

			// Token: 0x060011FC RID: 4604
			[PreserveSig]
			int CanInPlaceActivate();

			// Token: 0x060011FD RID: 4605
			[PreserveSig]
			int OnInPlaceActivate();

			// Token: 0x060011FE RID: 4606
			[PreserveSig]
			int OnUIActivate();

			// Token: 0x060011FF RID: 4607
			[PreserveSig]
			int GetWindowContext([MarshalAs(UnmanagedType.Interface)] out UnsafeNativeMethods.IOleInPlaceFrame ppFrame, [MarshalAs(UnmanagedType.Interface)] out UnsafeNativeMethods.IOleInPlaceUIWindow ppDoc, [Out] NativeMethods.COMRECT lprcPosRect, [Out] NativeMethods.COMRECT lprcClipRect, [In] [Out] NativeMethods.OLEINPLACEFRAMEINFO lpFrameInfo);

			// Token: 0x06001200 RID: 4608
			[PreserveSig]
			int Scroll(NativeMethods.SIZE scrollExtant);

			// Token: 0x06001201 RID: 4609
			[PreserveSig]
			int OnUIDeactivate(int fUndoable);

			// Token: 0x06001202 RID: 4610
			[PreserveSig]
			int OnInPlaceDeactivate();

			// Token: 0x06001203 RID: 4611
			[PreserveSig]
			int DiscardUndoState();

			// Token: 0x06001204 RID: 4612
			[PreserveSig]
			int DeactivateAndUndo();

			// Token: 0x06001205 RID: 4613
			[PreserveSig]
			int OnPosRectChange([In] NativeMethods.COMRECT lprcPosRect);
		}

		// Token: 0x02000227 RID: 551
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("9BFBBC02-EFF1-101A-84ED-00AA00341D07")]
		[ComImport]
		public interface IPropertyNotifySink
		{
			// Token: 0x06001206 RID: 4614
			void OnChanged(int dispID);

			// Token: 0x06001207 RID: 4615
			[PreserveSig]
			int OnRequestEdit(int dispID);
		}

		// Token: 0x02000228 RID: 552
		[Guid("00000100-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IEnumUnknown
		{
			// Token: 0x06001208 RID: 4616
			[PreserveSig]
			int Next([MarshalAs(UnmanagedType.U4)] [In] int celt, [Out] IntPtr rgelt, IntPtr pceltFetched);

			// Token: 0x06001209 RID: 4617
			[PreserveSig]
			int Skip([MarshalAs(UnmanagedType.U4)] [In] int celt);

			// Token: 0x0600120A RID: 4618
			void Reset();

			// Token: 0x0600120B RID: 4619
			void Clone(out UnsafeNativeMethods.IEnumUnknown ppenum);
		}

		// Token: 0x02000229 RID: 553
		[Guid("0000011B-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleContainer
		{
			// Token: 0x0600120C RID: 4620
			[PreserveSig]
			int ParseDisplayName([MarshalAs(UnmanagedType.Interface)] [In] object pbc, [MarshalAs(UnmanagedType.BStr)] [In] string pszDisplayName, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pchEaten, [MarshalAs(UnmanagedType.LPArray)] [Out] object[] ppmkOut);

			// Token: 0x0600120D RID: 4621
			[PreserveSig]
			int EnumObjects([MarshalAs(UnmanagedType.U4)] [In] int grfFlags, out UnsafeNativeMethods.IEnumUnknown ppenum);

			// Token: 0x0600120E RID: 4622
			[PreserveSig]
			int LockContainer(bool fLock);
		}

		// Token: 0x0200022A RID: 554
		[Guid("00000116-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleInPlaceFrame
		{
			// Token: 0x0600120F RID: 4623
			IntPtr GetWindow();

			// Token: 0x06001210 RID: 4624
			[PreserveSig]
			int ContextSensitiveHelp(int fEnterMode);

			// Token: 0x06001211 RID: 4625
			[PreserveSig]
			int GetBorder([Out] NativeMethods.COMRECT lprectBorder);

			// Token: 0x06001212 RID: 4626
			[PreserveSig]
			int RequestBorderSpace([In] NativeMethods.COMRECT pborderwidths);

			// Token: 0x06001213 RID: 4627
			[PreserveSig]
			int SetBorderSpace([In] NativeMethods.COMRECT pborderwidths);

			// Token: 0x06001214 RID: 4628
			[PreserveSig]
			int SetActiveObject([MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IOleInPlaceActiveObject pActiveObject, [MarshalAs(UnmanagedType.LPWStr)] [In] string pszObjName);

			// Token: 0x06001215 RID: 4629
			[PreserveSig]
			int InsertMenus([In] IntPtr hmenuShared, [In] [Out] NativeMethods.tagOleMenuGroupWidths lpMenuWidths);

			// Token: 0x06001216 RID: 4630
			[PreserveSig]
			int SetMenu([In] IntPtr hmenuShared, [In] IntPtr holemenu, [In] IntPtr hwndActiveObject);

			// Token: 0x06001217 RID: 4631
			[PreserveSig]
			int RemoveMenus([In] IntPtr hmenuShared);

			// Token: 0x06001218 RID: 4632
			[PreserveSig]
			int SetStatusText([MarshalAs(UnmanagedType.LPWStr)] [In] string pszStatusText);

			// Token: 0x06001219 RID: 4633
			[PreserveSig]
			int EnableModeless(bool fEnable);

			// Token: 0x0600121A RID: 4634
			[PreserveSig]
			int TranslateAccelerator([In] ref MSG lpmsg, [MarshalAs(UnmanagedType.U2)] [In] short wID);
		}

		// Token: 0x0200022B RID: 555
		public enum OLECMDID
		{
			// Token: 0x0400168D RID: 5773
			OLECMDID_SAVE = 3,
			// Token: 0x0400168E RID: 5774
			OLECMDID_SAVEAS,
			// Token: 0x0400168F RID: 5775
			OLECMDID_PRINT = 6,
			// Token: 0x04001690 RID: 5776
			OLECMDID_PRINTPREVIEW,
			// Token: 0x04001691 RID: 5777
			OLECMDID_PAGESETUP,
			// Token: 0x04001692 RID: 5778
			OLECMDID_PROPERTIES = 10,
			// Token: 0x04001693 RID: 5779
			OLECMDID_CUT,
			// Token: 0x04001694 RID: 5780
			OLECMDID_COPY,
			// Token: 0x04001695 RID: 5781
			OLECMDID_PASTE,
			// Token: 0x04001696 RID: 5782
			OLECMDID_SELECTALL = 17,
			// Token: 0x04001697 RID: 5783
			OLECMDID_REFRESH = 22,
			// Token: 0x04001698 RID: 5784
			OLECMDID_STOP
		}

		// Token: 0x0200022C RID: 556
		public enum OLECMDEXECOPT
		{
			// Token: 0x0400169A RID: 5786
			OLECMDEXECOPT_DODEFAULT,
			// Token: 0x0400169B RID: 5787
			OLECMDEXECOPT_PROMPTUSER,
			// Token: 0x0400169C RID: 5788
			OLECMDEXECOPT_DONTPROMPTUSER,
			// Token: 0x0400169D RID: 5789
			OLECMDEXECOPT_SHOWHELP
		}

		// Token: 0x0200022D RID: 557
		public enum OLECMDF
		{
			// Token: 0x0400169F RID: 5791
			OLECMDF_SUPPORTED = 1,
			// Token: 0x040016A0 RID: 5792
			OLECMDF_ENABLED,
			// Token: 0x040016A1 RID: 5793
			OLECMDF_LATCHED = 4,
			// Token: 0x040016A2 RID: 5794
			OLECMDF_NINCHED = 8,
			// Token: 0x040016A3 RID: 5795
			OLECMDF_INVISIBLE = 16,
			// Token: 0x040016A4 RID: 5796
			OLECMDF_DEFHIDEONCTXTMENU = 32
		}

		// Token: 0x0200022E RID: 558
		[Guid("00000115-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleInPlaceUIWindow
		{
			// Token: 0x0600121B RID: 4635
			IntPtr GetWindow();

			// Token: 0x0600121C RID: 4636
			[PreserveSig]
			int ContextSensitiveHelp(int fEnterMode);

			// Token: 0x0600121D RID: 4637
			[PreserveSig]
			int GetBorder([Out] NativeMethods.RECT lprectBorder);

			// Token: 0x0600121E RID: 4638
			[PreserveSig]
			int RequestBorderSpace([In] NativeMethods.RECT pborderwidths);

			// Token: 0x0600121F RID: 4639
			[PreserveSig]
			int SetBorderSpace([In] NativeMethods.RECT pborderwidths);

			// Token: 0x06001220 RID: 4640
			void SetActiveObject([MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IOleInPlaceActiveObject pActiveObject, [MarshalAs(UnmanagedType.LPWStr)] [In] string pszObjName);
		}

		// Token: 0x0200022F RID: 559
		[Guid("00000117-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleInPlaceActiveObject
		{
			// Token: 0x06001221 RID: 4641
			[PreserveSig]
			int GetWindow(out IntPtr hwnd);

			// Token: 0x06001222 RID: 4642
			void ContextSensitiveHelp(int fEnterMode);

			// Token: 0x06001223 RID: 4643
			[PreserveSig]
			int TranslateAccelerator([In] ref MSG lpmsg);

			// Token: 0x06001224 RID: 4644
			void OnFrameWindowActivate(int fActivate);

			// Token: 0x06001225 RID: 4645
			void OnDocWindowActivate(int fActivate);

			// Token: 0x06001226 RID: 4646
			void ResizeBorder([In] NativeMethods.RECT prcBorder, [In] UnsafeNativeMethods.IOleInPlaceUIWindow pUIWindow, bool fFrameWindow);

			// Token: 0x06001227 RID: 4647
			void EnableModeless(int fEnable);
		}

		// Token: 0x02000230 RID: 560
		[Guid("00000114-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleWindow
		{
			// Token: 0x06001228 RID: 4648
			[PreserveSig]
			int GetWindow(out IntPtr hwnd);

			// Token: 0x06001229 RID: 4649
			void ContextSensitiveHelp(int fEnterMode);
		}

		// Token: 0x02000231 RID: 561
		[Guid("00000113-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleInPlaceObject
		{
			// Token: 0x0600122A RID: 4650
			[PreserveSig]
			int GetWindow(out IntPtr hwnd);

			// Token: 0x0600122B RID: 4651
			void ContextSensitiveHelp(int fEnterMode);

			// Token: 0x0600122C RID: 4652
			void InPlaceDeactivate();

			// Token: 0x0600122D RID: 4653
			[PreserveSig]
			int UIDeactivate();

			// Token: 0x0600122E RID: 4654
			void SetObjectRects([In] NativeMethods.COMRECT lprcPosRect, [In] NativeMethods.COMRECT lprcClipRect);

			// Token: 0x0600122F RID: 4655
			void ReactivateAndUndo();
		}

		// Token: 0x02000232 RID: 562
		[Guid("00000112-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleObject
		{
			// Token: 0x06001230 RID: 4656
			[PreserveSig]
			int SetClientSite([MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IOleClientSite pClientSite);

			// Token: 0x06001231 RID: 4657
			UnsafeNativeMethods.IOleClientSite GetClientSite();

			// Token: 0x06001232 RID: 4658
			[PreserveSig]
			int SetHostNames([MarshalAs(UnmanagedType.LPWStr)] [In] string szContainerApp, [MarshalAs(UnmanagedType.LPWStr)] [In] string szContainerObj);

			// Token: 0x06001233 RID: 4659
			[PreserveSig]
			int Close(int dwSaveOption);

			// Token: 0x06001234 RID: 4660
			[PreserveSig]
			int SetMoniker([MarshalAs(UnmanagedType.U4)] [In] int dwWhichMoniker, [MarshalAs(UnmanagedType.Interface)] [In] object pmk);

			// Token: 0x06001235 RID: 4661
			[PreserveSig]
			int GetMoniker([MarshalAs(UnmanagedType.U4)] [In] int dwAssign, [MarshalAs(UnmanagedType.U4)] [In] int dwWhichMoniker, [MarshalAs(UnmanagedType.Interface)] out object moniker);

			// Token: 0x06001236 RID: 4662
			[PreserveSig]
			int InitFromData([MarshalAs(UnmanagedType.Interface)] [In] IDataObject pDataObject, int fCreation, [MarshalAs(UnmanagedType.U4)] [In] int dwReserved);

			// Token: 0x06001237 RID: 4663
			[PreserveSig]
			int GetClipboardData([MarshalAs(UnmanagedType.U4)] [In] int dwReserved, out IDataObject data);

			// Token: 0x06001238 RID: 4664
			[PreserveSig]
			int DoVerb(int iVerb, [In] IntPtr lpmsg, [MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IOleClientSite pActiveSite, int lindex, IntPtr hwndParent, [In] NativeMethods.COMRECT lprcPosRect);

			// Token: 0x06001239 RID: 4665
			[PreserveSig]
			int EnumVerbs(out UnsafeNativeMethods.IEnumOLEVERB e);

			// Token: 0x0600123A RID: 4666
			[PreserveSig]
			int OleUpdate();

			// Token: 0x0600123B RID: 4667
			[PreserveSig]
			int IsUpToDate();

			// Token: 0x0600123C RID: 4668
			[PreserveSig]
			int GetUserClassID([In] [Out] ref Guid pClsid);

			// Token: 0x0600123D RID: 4669
			[PreserveSig]
			int GetUserType([MarshalAs(UnmanagedType.U4)] [In] int dwFormOfType, [MarshalAs(UnmanagedType.LPWStr)] out string userType);

			// Token: 0x0600123E RID: 4670
			[PreserveSig]
			int SetExtent([MarshalAs(UnmanagedType.U4)] [In] int dwDrawAspect, [In] NativeMethods.SIZE pSizel);

			// Token: 0x0600123F RID: 4671
			[PreserveSig]
			int GetExtent([MarshalAs(UnmanagedType.U4)] [In] int dwDrawAspect, [Out] NativeMethods.SIZE pSizel);

			// Token: 0x06001240 RID: 4672
			[PreserveSig]
			int Advise(IAdviseSink pAdvSink, out int cookie);

			// Token: 0x06001241 RID: 4673
			[PreserveSig]
			int Unadvise([MarshalAs(UnmanagedType.U4)] [In] int dwConnection);

			// Token: 0x06001242 RID: 4674
			[PreserveSig]
			int EnumAdvise(out IEnumSTATDATA e);

			// Token: 0x06001243 RID: 4675
			[PreserveSig]
			int GetMiscStatus([MarshalAs(UnmanagedType.U4)] [In] int dwAspect, out int misc);

			// Token: 0x06001244 RID: 4676
			[PreserveSig]
			int SetColorScheme([In] NativeMethods.tagLOGPALETTE pLogpal);
		}

		// Token: 0x02000233 RID: 563
		[Guid("1C2056CC-5EF4-101B-8BC8-00AA003E3B29")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleInPlaceObjectWindowless
		{
			// Token: 0x06001245 RID: 4677
			[PreserveSig]
			int SetClientSite([MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IOleClientSite pClientSite);

			// Token: 0x06001246 RID: 4678
			[PreserveSig]
			int GetClientSite(out UnsafeNativeMethods.IOleClientSite site);

			// Token: 0x06001247 RID: 4679
			[PreserveSig]
			int SetHostNames([MarshalAs(UnmanagedType.LPWStr)] [In] string szContainerApp, [MarshalAs(UnmanagedType.LPWStr)] [In] string szContainerObj);

			// Token: 0x06001248 RID: 4680
			[PreserveSig]
			int Close(int dwSaveOption);

			// Token: 0x06001249 RID: 4681
			[PreserveSig]
			int SetMoniker([MarshalAs(UnmanagedType.U4)] [In] int dwWhichMoniker, [MarshalAs(UnmanagedType.Interface)] [In] object pmk);

			// Token: 0x0600124A RID: 4682
			[PreserveSig]
			int GetMoniker([MarshalAs(UnmanagedType.U4)] [In] int dwAssign, [MarshalAs(UnmanagedType.U4)] [In] int dwWhichMoniker, [MarshalAs(UnmanagedType.Interface)] out object moniker);

			// Token: 0x0600124B RID: 4683
			[PreserveSig]
			int InitFromData([MarshalAs(UnmanagedType.Interface)] [In] IDataObject pDataObject, int fCreation, [MarshalAs(UnmanagedType.U4)] [In] int dwReserved);

			// Token: 0x0600124C RID: 4684
			[PreserveSig]
			int GetClipboardData([MarshalAs(UnmanagedType.U4)] [In] int dwReserved, out IDataObject data);

			// Token: 0x0600124D RID: 4685
			[PreserveSig]
			int DoVerb(int iVerb, [In] IntPtr lpmsg, [MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IOleClientSite pActiveSite, int lindex, IntPtr hwndParent, [In] NativeMethods.RECT lprcPosRect);

			// Token: 0x0600124E RID: 4686
			[PreserveSig]
			int EnumVerbs(out UnsafeNativeMethods.IEnumOLEVERB e);

			// Token: 0x0600124F RID: 4687
			[PreserveSig]
			int OleUpdate();

			// Token: 0x06001250 RID: 4688
			[PreserveSig]
			int IsUpToDate();

			// Token: 0x06001251 RID: 4689
			[PreserveSig]
			int GetUserClassID([In] [Out] ref Guid pClsid);

			// Token: 0x06001252 RID: 4690
			[PreserveSig]
			int GetUserType([MarshalAs(UnmanagedType.U4)] [In] int dwFormOfType, [MarshalAs(UnmanagedType.LPWStr)] out string userType);

			// Token: 0x06001253 RID: 4691
			[PreserveSig]
			int SetExtent([MarshalAs(UnmanagedType.U4)] [In] int dwDrawAspect, [In] NativeMethods.SIZE pSizel);

			// Token: 0x06001254 RID: 4692
			[PreserveSig]
			int GetExtent([MarshalAs(UnmanagedType.U4)] [In] int dwDrawAspect, [Out] NativeMethods.SIZE pSizel);

			// Token: 0x06001255 RID: 4693
			[PreserveSig]
			int Advise([MarshalAs(UnmanagedType.Interface)] [In] IAdviseSink pAdvSink, out int cookie);

			// Token: 0x06001256 RID: 4694
			[PreserveSig]
			int Unadvise([MarshalAs(UnmanagedType.U4)] [In] int dwConnection);

			// Token: 0x06001257 RID: 4695
			[PreserveSig]
			int EnumAdvise(out IEnumSTATDATA e);

			// Token: 0x06001258 RID: 4696
			[PreserveSig]
			int GetMiscStatus([MarshalAs(UnmanagedType.U4)] [In] int dwAspect, out int misc);

			// Token: 0x06001259 RID: 4697
			[PreserveSig]
			int SetColorScheme([In] NativeMethods.tagLOGPALETTE pLogpal);

			// Token: 0x0600125A RID: 4698
			[PreserveSig]
			int OnWindowMessage([MarshalAs(UnmanagedType.U4)] [In] int msg, [MarshalAs(UnmanagedType.U4)] [In] int wParam, [MarshalAs(UnmanagedType.U4)] [In] int lParam, [MarshalAs(UnmanagedType.U4)] [Out] int plResult);

			// Token: 0x0600125B RID: 4699
			[PreserveSig]
			int GetDropTarget([MarshalAs(UnmanagedType.Interface)] [Out] object ppDropTarget);
		}

		// Token: 0x02000234 RID: 564
		[Guid("B196B288-BAB4-101A-B69C-00AA00341D07")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IOleControl
		{
			// Token: 0x0600125C RID: 4700
			[PreserveSig]
			int GetControlInfo([Out] NativeMethods.tagCONTROLINFO pCI);

			// Token: 0x0600125D RID: 4701
			[PreserveSig]
			int OnMnemonic([In] ref MSG pMsg);

			// Token: 0x0600125E RID: 4702
			[PreserveSig]
			int OnAmbientPropertyChange(int dispID);

			// Token: 0x0600125F RID: 4703
			[PreserveSig]
			int FreezeEvents(int bFreeze);
		}

		// Token: 0x02000235 RID: 565
		[Guid("B196B286-BAB4-101A-B69C-00AA00341D07")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IConnectionPoint
		{
			// Token: 0x06001260 RID: 4704
			[PreserveSig]
			int GetConnectionInterface(out Guid iid);

			// Token: 0x06001261 RID: 4705
			[PreserveSig]
			int GetConnectionPointContainer([MarshalAs(UnmanagedType.Interface)] ref UnsafeNativeMethods.IConnectionPointContainer pContainer);

			// Token: 0x06001262 RID: 4706
			[PreserveSig]
			int Advise([MarshalAs(UnmanagedType.Interface)] [In] object pUnkSink, ref int cookie);

			// Token: 0x06001263 RID: 4707
			[PreserveSig]
			int Unadvise(int cookie);

			// Token: 0x06001264 RID: 4708
			[PreserveSig]
			int EnumConnections(out object pEnum);
		}

		// Token: 0x02000236 RID: 566
		[Guid("00020404-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IEnumVariant
		{
			// Token: 0x06001265 RID: 4709
			[PreserveSig]
			int Next([MarshalAs(UnmanagedType.U4)] [In] int celt, [In] [Out] IntPtr rgvar, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pceltFetched);

			// Token: 0x06001266 RID: 4710
			void Skip([MarshalAs(UnmanagedType.U4)] [In] int celt);

			// Token: 0x06001267 RID: 4711
			void Reset();

			// Token: 0x06001268 RID: 4712
			void Clone([MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.IEnumVariant[] ppenum);
		}

		// Token: 0x02000237 RID: 567
		[Guid("00000104-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IEnumOLEVERB
		{
			// Token: 0x06001269 RID: 4713
			[PreserveSig]
			int Next([MarshalAs(UnmanagedType.U4)] int celt, [Out] NativeMethods.tagOLEVERB rgelt, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pceltFetched);

			// Token: 0x0600126A RID: 4714
			[PreserveSig]
			int Skip([MarshalAs(UnmanagedType.U4)] [In] int celt);

			// Token: 0x0600126B RID: 4715
			void Reset();

			// Token: 0x0600126C RID: 4716
			void Clone(out UnsafeNativeMethods.IEnumOLEVERB ppenum);
		}

		// Token: 0x02000238 RID: 568
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("0000000C-0000-0000-C000-000000000046")]
		[ComImport]
		public interface IStream
		{
			// Token: 0x0600126D RID: 4717
			int Read(IntPtr buf, int len);

			// Token: 0x0600126E RID: 4718
			int Write(IntPtr buf, int len);

			// Token: 0x0600126F RID: 4719
			[return: MarshalAs(UnmanagedType.I8)]
			long Seek([MarshalAs(UnmanagedType.I8)] [In] long dlibMove, int dwOrigin);

			// Token: 0x06001270 RID: 4720
			void SetSize([MarshalAs(UnmanagedType.I8)] [In] long libNewSize);

			// Token: 0x06001271 RID: 4721
			[return: MarshalAs(UnmanagedType.I8)]
			long CopyTo([MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IStream pstm, [MarshalAs(UnmanagedType.I8)] [In] long cb, [MarshalAs(UnmanagedType.LPArray)] [Out] long[] pcbRead);

			// Token: 0x06001272 RID: 4722
			void Commit(int grfCommitFlags);

			// Token: 0x06001273 RID: 4723
			void Revert();

			// Token: 0x06001274 RID: 4724
			void LockRegion([MarshalAs(UnmanagedType.I8)] [In] long libOffset, [MarshalAs(UnmanagedType.I8)] [In] long cb, int dwLockType);

			// Token: 0x06001275 RID: 4725
			void UnlockRegion([MarshalAs(UnmanagedType.I8)] [In] long libOffset, [MarshalAs(UnmanagedType.I8)] [In] long cb, int dwLockType);

			// Token: 0x06001276 RID: 4726
			void Stat([Out] NativeMethods.STATSTG pStatstg, int grfStatFlag);

			// Token: 0x06001277 RID: 4727
			[return: MarshalAs(UnmanagedType.Interface)]
			UnsafeNativeMethods.IStream Clone();
		}

		// Token: 0x02000239 RID: 569
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("B196B284-BAB4-101A-B69C-00AA00341D07")]
		[ComImport]
		public interface IConnectionPointContainer
		{
			// Token: 0x06001278 RID: 4728
			[return: MarshalAs(UnmanagedType.Interface)]
			object EnumConnectionPoints();

			// Token: 0x06001279 RID: 4729
			[PreserveSig]
			int FindConnectionPoint([In] ref Guid guid, [MarshalAs(UnmanagedType.Interface)] out UnsafeNativeMethods.IConnectionPoint ppCP);
		}

		// Token: 0x0200023A RID: 570
		[Guid("B196B285-BAB4-101A-B69C-00AA00341D07")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IEnumConnectionPoints
		{
			// Token: 0x0600127A RID: 4730
			[PreserveSig]
			int Next(int cConnections, out UnsafeNativeMethods.IConnectionPoint pCp, out int pcFetched);

			// Token: 0x0600127B RID: 4731
			[PreserveSig]
			int Skip(int cSkip);

			// Token: 0x0600127C RID: 4732
			void Reset();

			// Token: 0x0600127D RID: 4733
			UnsafeNativeMethods.IEnumConnectionPoints Clone();
		}

		// Token: 0x0200023B RID: 571
		[Guid("00020400-0000-0000-C000-000000000046")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IDispatch
		{
			// Token: 0x0600127E RID: 4734
			int GetTypeInfoCount();

			// Token: 0x0600127F RID: 4735
			[return: MarshalAs(UnmanagedType.Interface)]
			ITypeInfo GetTypeInfo([MarshalAs(UnmanagedType.U4)] [In] int iTInfo, [MarshalAs(UnmanagedType.U4)] [In] int lcid);

			// Token: 0x06001280 RID: 4736
			[PreserveSig]
			MS.Internal.Interop.HRESULT GetIDsOfNames([In] ref Guid riid, [MarshalAs(UnmanagedType.LPArray)] [In] string[] rgszNames, [MarshalAs(UnmanagedType.U4)] [In] int cNames, [MarshalAs(UnmanagedType.U4)] [In] int lcid, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] rgDispId);

			// Token: 0x06001281 RID: 4737
			[PreserveSig]
			MS.Internal.Interop.HRESULT Invoke(int dispIdMember, [In] ref Guid riid, [MarshalAs(UnmanagedType.U4)] [In] int lcid, [MarshalAs(UnmanagedType.U4)] [In] int dwFlags, [In] [Out] NativeMethods.DISPPARAMS pDispParams, out object pVarResult, [In] [Out] NativeMethods.EXCEPINFO pExcepInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] IntPtr[] pArgErr);
		}

		// Token: 0x0200023C RID: 572
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("A6EF9860-C720-11D0-9337-00A0C90DCAA9")]
		[ComImport]
		public interface IDispatchEx : UnsafeNativeMethods.IDispatch
		{
			// Token: 0x06001282 RID: 4738
			int GetTypeInfoCount();

			// Token: 0x06001283 RID: 4739
			[return: MarshalAs(UnmanagedType.Interface)]
			ITypeInfo GetTypeInfo([MarshalAs(UnmanagedType.U4)] [In] int iTInfo, [MarshalAs(UnmanagedType.U4)] [In] int lcid);

			// Token: 0x06001284 RID: 4740
			[PreserveSig]
			MS.Internal.Interop.HRESULT GetIDsOfNames([In] ref Guid riid, [MarshalAs(UnmanagedType.LPArray)] [In] string[] rgszNames, [MarshalAs(UnmanagedType.U4)] [In] int cNames, [MarshalAs(UnmanagedType.U4)] [In] int lcid, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] rgDispId);

			// Token: 0x06001285 RID: 4741
			[PreserveSig]
			MS.Internal.Interop.HRESULT Invoke(int dispIdMember, [In] ref Guid riid, [MarshalAs(UnmanagedType.U4)] [In] int lcid, [MarshalAs(UnmanagedType.U4)] [In] int dwFlags, [In] [Out] NativeMethods.DISPPARAMS pDispParams, out object pVarResult, [In] [Out] NativeMethods.EXCEPINFO pExcepInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] IntPtr[] pArgErr);

			// Token: 0x06001286 RID: 4742
			[PreserveSig]
			MS.Internal.Interop.HRESULT GetDispID(string name, int nameProperties, out int dispId);

			// Token: 0x06001287 RID: 4743
			[PreserveSig]
			MS.Internal.Interop.HRESULT InvokeEx(int dispId, [MarshalAs(UnmanagedType.U4)] int lcid, [MarshalAs(UnmanagedType.U4)] int flags, [In] [Out] NativeMethods.DISPPARAMS dispParams, out object result, [In] [Out] NativeMethods.EXCEPINFO exceptionInfo, UnsafeNativeMethods.IServiceProvider serviceProvider);

			// Token: 0x06001288 RID: 4744
			void DeleteMemberByName(string name, int flags);

			// Token: 0x06001289 RID: 4745
			void DeleteMemberByDispID(int dispId);

			// Token: 0x0600128A RID: 4746
			int GetMemberProperties(int dispId, int propFlags);

			// Token: 0x0600128B RID: 4747
			string GetMemberName(int dispId);

			// Token: 0x0600128C RID: 4748
			int GetNextDispID(int enumFlags, int dispId);

			// Token: 0x0600128D RID: 4749
			[return: MarshalAs(UnmanagedType.IUnknown)]
			object GetNameSpaceParent();
		}

		// Token: 0x0200023D RID: 573
		[Guid("6D5140C1-7436-11CE-8034-00AA006009FA")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IServiceProvider
		{
			// Token: 0x0600128E RID: 4750
			[return: MarshalAs(UnmanagedType.IUnknown)]
			object QueryService(ref Guid service, ref Guid riid);
		}

		// Token: 0x0200023E RID: 574
		[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDual | TypeLibTypeFlags.FOleAutomation)]
		[Guid("D30C1661-CDAF-11d0-8A3E-00C04FC9E26E")]
		[ComImport]
		public interface IWebBrowser2
		{
			// Token: 0x0600128F RID: 4751
			[DispId(100)]
			void GoBack();

			// Token: 0x06001290 RID: 4752
			[DispId(101)]
			void GoForward();

			// Token: 0x06001291 RID: 4753
			[DispId(102)]
			void GoHome();

			// Token: 0x06001292 RID: 4754
			[DispId(103)]
			void GoSearch();

			// Token: 0x06001293 RID: 4755
			[DispId(104)]
			void Navigate([In] string Url, [In] ref object flags, [In] ref object targetFrameName, [In] ref object postData, [In] ref object headers);

			// Token: 0x06001294 RID: 4756
			[DispId(-550)]
			void Refresh();

			// Token: 0x06001295 RID: 4757
			[DispId(105)]
			void Refresh2([In] ref object level);

			// Token: 0x06001296 RID: 4758
			[DispId(106)]
			void Stop();

			// Token: 0x1700034F RID: 847
			// (get) Token: 0x06001297 RID: 4759
			[DispId(200)]
			object Application { [return: MarshalAs(UnmanagedType.IDispatch)] get; }

			// Token: 0x17000350 RID: 848
			// (get) Token: 0x06001298 RID: 4760
			[DispId(201)]
			object Parent { [return: MarshalAs(UnmanagedType.IDispatch)] get; }

			// Token: 0x17000351 RID: 849
			// (get) Token: 0x06001299 RID: 4761
			[DispId(202)]
			object Container { [return: MarshalAs(UnmanagedType.IDispatch)] get; }

			// Token: 0x17000352 RID: 850
			// (get) Token: 0x0600129A RID: 4762
			[DispId(203)]
			object Document { [return: MarshalAs(UnmanagedType.IDispatch)] get; }

			// Token: 0x17000353 RID: 851
			// (get) Token: 0x0600129B RID: 4763
			[DispId(204)]
			bool TopLevelContainer { get; }

			// Token: 0x17000354 RID: 852
			// (get) Token: 0x0600129C RID: 4764
			[DispId(205)]
			string Type { get; }

			// Token: 0x17000355 RID: 853
			// (get) Token: 0x0600129D RID: 4765
			// (set) Token: 0x0600129E RID: 4766
			[DispId(206)]
			int Left { get; set; }

			// Token: 0x17000356 RID: 854
			// (get) Token: 0x0600129F RID: 4767
			// (set) Token: 0x060012A0 RID: 4768
			[DispId(207)]
			int Top { get; set; }

			// Token: 0x17000357 RID: 855
			// (get) Token: 0x060012A1 RID: 4769
			// (set) Token: 0x060012A2 RID: 4770
			[DispId(208)]
			int Width { get; set; }

			// Token: 0x17000358 RID: 856
			// (get) Token: 0x060012A3 RID: 4771
			// (set) Token: 0x060012A4 RID: 4772
			[DispId(209)]
			int Height { get; set; }

			// Token: 0x17000359 RID: 857
			// (get) Token: 0x060012A5 RID: 4773
			[DispId(210)]
			string LocationName { get; }

			// Token: 0x1700035A RID: 858
			// (get) Token: 0x060012A6 RID: 4774
			[DispId(211)]
			string LocationURL { get; }

			// Token: 0x1700035B RID: 859
			// (get) Token: 0x060012A7 RID: 4775
			[DispId(212)]
			bool Busy { get; }

			// Token: 0x060012A8 RID: 4776
			[DispId(300)]
			void Quit();

			// Token: 0x060012A9 RID: 4777
			[DispId(301)]
			void ClientToWindow(out int pcx, out int pcy);

			// Token: 0x060012AA RID: 4778
			[DispId(302)]
			void PutProperty([In] string property, [In] object vtValue);

			// Token: 0x060012AB RID: 4779
			[DispId(303)]
			object GetProperty([In] string property);

			// Token: 0x1700035C RID: 860
			// (get) Token: 0x060012AC RID: 4780
			[DispId(0)]
			string Name { get; }

			// Token: 0x1700035D RID: 861
			// (get) Token: 0x060012AD RID: 4781
			[DispId(-515)]
			int HWND { get; }

			// Token: 0x1700035E RID: 862
			// (get) Token: 0x060012AE RID: 4782
			[DispId(400)]
			string FullName { get; }

			// Token: 0x1700035F RID: 863
			// (get) Token: 0x060012AF RID: 4783
			[DispId(401)]
			string Path { get; }

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x060012B0 RID: 4784
			// (set) Token: 0x060012B1 RID: 4785
			[DispId(402)]
			bool Visible { get; set; }

			// Token: 0x17000361 RID: 865
			// (get) Token: 0x060012B2 RID: 4786
			// (set) Token: 0x060012B3 RID: 4787
			[DispId(403)]
			bool StatusBar { get; set; }

			// Token: 0x17000362 RID: 866
			// (get) Token: 0x060012B4 RID: 4788
			// (set) Token: 0x060012B5 RID: 4789
			[DispId(404)]
			string StatusText { get; set; }

			// Token: 0x17000363 RID: 867
			// (get) Token: 0x060012B6 RID: 4790
			// (set) Token: 0x060012B7 RID: 4791
			[DispId(405)]
			int ToolBar { get; set; }

			// Token: 0x17000364 RID: 868
			// (get) Token: 0x060012B8 RID: 4792
			// (set) Token: 0x060012B9 RID: 4793
			[DispId(406)]
			bool MenuBar { get; set; }

			// Token: 0x17000365 RID: 869
			// (get) Token: 0x060012BA RID: 4794
			// (set) Token: 0x060012BB RID: 4795
			[DispId(407)]
			bool FullScreen { get; set; }

			// Token: 0x060012BC RID: 4796
			[DispId(500)]
			void Navigate2([In] ref object URL, [In] ref object flags, [In] ref object targetFrameName, [In] ref object postData, [In] ref object headers);

			// Token: 0x060012BD RID: 4797
			[DispId(501)]
			UnsafeNativeMethods.OLECMDF QueryStatusWB([In] UnsafeNativeMethods.OLECMDID cmdID);

			// Token: 0x060012BE RID: 4798
			[DispId(502)]
			void ExecWB([In] UnsafeNativeMethods.OLECMDID cmdID, [In] UnsafeNativeMethods.OLECMDEXECOPT cmdexecopt, ref object pvaIn, IntPtr pvaOut);

			// Token: 0x060012BF RID: 4799
			[DispId(503)]
			void ShowBrowserBar([In] ref object pvaClsid, [In] ref object pvarShow, [In] ref object pvarSize);

			// Token: 0x17000366 RID: 870
			// (get) Token: 0x060012C0 RID: 4800
			[DispId(-525)]
			NativeMethods.WebBrowserReadyState ReadyState { get; }

			// Token: 0x17000367 RID: 871
			// (get) Token: 0x060012C1 RID: 4801
			// (set) Token: 0x060012C2 RID: 4802
			[DispId(550)]
			bool Offline { get; set; }

			// Token: 0x17000368 RID: 872
			// (get) Token: 0x060012C3 RID: 4803
			// (set) Token: 0x060012C4 RID: 4804
			[DispId(551)]
			bool Silent { get; set; }

			// Token: 0x17000369 RID: 873
			// (get) Token: 0x060012C5 RID: 4805
			// (set) Token: 0x060012C6 RID: 4806
			[DispId(552)]
			bool RegisterAsBrowser { get; set; }

			// Token: 0x1700036A RID: 874
			// (get) Token: 0x060012C7 RID: 4807
			// (set) Token: 0x060012C8 RID: 4808
			[DispId(553)]
			bool RegisterAsDropTarget { get; set; }

			// Token: 0x1700036B RID: 875
			// (get) Token: 0x060012C9 RID: 4809
			// (set) Token: 0x060012CA RID: 4810
			[DispId(554)]
			bool TheaterMode { get; set; }

			// Token: 0x1700036C RID: 876
			// (get) Token: 0x060012CB RID: 4811
			// (set) Token: 0x060012CC RID: 4812
			[DispId(555)]
			bool AddressBar { get; set; }

			// Token: 0x1700036D RID: 877
			// (get) Token: 0x060012CD RID: 4813
			// (set) Token: 0x060012CE RID: 4814
			[DispId(556)]
			bool Resizable { get; set; }
		}

		// Token: 0x0200023F RID: 575
		[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
		[Guid("34A715A0-6587-11D0-924A-0020AFC7AC4D")]
		[TypeLibType(TypeLibTypeFlags.FHidden)]
		[ComImport]
		public interface DWebBrowserEvents2
		{
			// Token: 0x060012CF RID: 4815
			[DispId(102)]
			void StatusTextChange([In] string text);

			// Token: 0x060012D0 RID: 4816
			[DispId(108)]
			void ProgressChange([In] int progress, [In] int progressMax);

			// Token: 0x060012D1 RID: 4817
			[DispId(105)]
			void CommandStateChange([In] long command, [In] bool enable);

			// Token: 0x060012D2 RID: 4818
			[DispId(106)]
			void DownloadBegin();

			// Token: 0x060012D3 RID: 4819
			[DispId(104)]
			void DownloadComplete();

			// Token: 0x060012D4 RID: 4820
			[DispId(113)]
			void TitleChange([In] string text);

			// Token: 0x060012D5 RID: 4821
			[DispId(112)]
			void PropertyChange([In] string szProperty);

			// Token: 0x060012D6 RID: 4822
			[DispId(225)]
			void PrintTemplateInstantiation([MarshalAs(UnmanagedType.IDispatch)] [In] object pDisp);

			// Token: 0x060012D7 RID: 4823
			[DispId(226)]
			void PrintTemplateTeardown([MarshalAs(UnmanagedType.IDispatch)] [In] object pDisp);

			// Token: 0x060012D8 RID: 4824
			[DispId(227)]
			void UpdatePageStatus([MarshalAs(UnmanagedType.IDispatch)] [In] object pDisp, [In] ref object nPage, [In] ref object fDone);

			// Token: 0x060012D9 RID: 4825
			[DispId(250)]
			void BeforeNavigate2([MarshalAs(UnmanagedType.IDispatch)] [In] object pDisp, [In] ref object URL, [In] ref object flags, [In] ref object targetFrameName, [In] ref object postData, [In] ref object headers, [In] [Out] ref bool cancel);

			// Token: 0x060012DA RID: 4826
			[DispId(251)]
			void NewWindow2([MarshalAs(UnmanagedType.IDispatch)] [In] [Out] ref object pDisp, [In] [Out] ref bool cancel);

			// Token: 0x060012DB RID: 4827
			[DispId(252)]
			void NavigateComplete2([MarshalAs(UnmanagedType.IDispatch)] [In] object pDisp, [In] ref object URL);

			// Token: 0x060012DC RID: 4828
			[DispId(259)]
			void DocumentComplete([MarshalAs(UnmanagedType.IDispatch)] [In] object pDisp, [In] ref object URL);

			// Token: 0x060012DD RID: 4829
			[DispId(253)]
			void OnQuit();

			// Token: 0x060012DE RID: 4830
			[DispId(254)]
			void OnVisible([In] bool visible);

			// Token: 0x060012DF RID: 4831
			[DispId(255)]
			void OnToolBar([In] bool toolBar);

			// Token: 0x060012E0 RID: 4832
			[DispId(256)]
			void OnMenuBar([In] bool menuBar);

			// Token: 0x060012E1 RID: 4833
			[DispId(257)]
			void OnStatusBar([In] bool statusBar);

			// Token: 0x060012E2 RID: 4834
			[DispId(258)]
			void OnFullScreen([In] bool fullScreen);

			// Token: 0x060012E3 RID: 4835
			[DispId(260)]
			void OnTheaterMode([In] bool theaterMode);

			// Token: 0x060012E4 RID: 4836
			[DispId(262)]
			void WindowSetResizable([In] bool resizable);

			// Token: 0x060012E5 RID: 4837
			[DispId(264)]
			void WindowSetLeft([In] int left);

			// Token: 0x060012E6 RID: 4838
			[DispId(265)]
			void WindowSetTop([In] int top);

			// Token: 0x060012E7 RID: 4839
			[DispId(266)]
			void WindowSetWidth([In] int width);

			// Token: 0x060012E8 RID: 4840
			[DispId(267)]
			void WindowSetHeight([In] int height);

			// Token: 0x060012E9 RID: 4841
			[DispId(263)]
			void WindowClosing([In] bool isChildWindow, [In] [Out] ref bool cancel);

			// Token: 0x060012EA RID: 4842
			[DispId(268)]
			void ClientToHostWindow([In] [Out] ref long cx, [In] [Out] ref long cy);

			// Token: 0x060012EB RID: 4843
			[DispId(269)]
			void SetSecureLockIcon([In] int secureLockIcon);

			// Token: 0x060012EC RID: 4844
			[DispId(270)]
			void FileDownload([In] [Out] ref bool ActiveDocument, [In] [Out] ref bool cancel);

			// Token: 0x060012ED RID: 4845
			[DispId(271)]
			void NavigateError([MarshalAs(UnmanagedType.IDispatch)] [In] object pDisp, [In] ref object URL, [In] ref object frame, [In] ref object statusCode, [In] [Out] ref bool cancel);

			// Token: 0x060012EE RID: 4846
			[DispId(272)]
			void PrivacyImpactedStateChange([In] bool bImpacted);

			// Token: 0x060012EF RID: 4847
			[DispId(282)]
			void SetPhishingFilterStatus(uint phishingFilterStatus);

			// Token: 0x060012F0 RID: 4848
			[DispId(283)]
			void WindowStateChanged(uint dwFlags, uint dwValidFlagsMask);
		}

		// Token: 0x02000240 RID: 576
		[Guid("BD3F23C0-D43E-11CF-893B-00AA00BDCE1A")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface IDocHostUIHandler
		{
			// Token: 0x060012F1 RID: 4849
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int ShowContextMenu([MarshalAs(UnmanagedType.U4)] [In] int dwID, [In] NativeMethods.POINT pt, [MarshalAs(UnmanagedType.Interface)] [In] object pcmdtReserved, [MarshalAs(UnmanagedType.Interface)] [In] object pdispReserved);

			// Token: 0x060012F2 RID: 4850
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int GetHostInfo([In] [Out] NativeMethods.DOCHOSTUIINFO info);

			// Token: 0x060012F3 RID: 4851
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int ShowUI([MarshalAs(UnmanagedType.I4)] [In] int dwID, [In] UnsafeNativeMethods.IOleInPlaceActiveObject activeObject, [In] NativeMethods.IOleCommandTarget commandTarget, [In] UnsafeNativeMethods.IOleInPlaceFrame frame, [In] UnsafeNativeMethods.IOleInPlaceUIWindow doc);

			// Token: 0x060012F4 RID: 4852
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int HideUI();

			// Token: 0x060012F5 RID: 4853
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int UpdateUI();

			// Token: 0x060012F6 RID: 4854
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int EnableModeless([MarshalAs(UnmanagedType.Bool)] [In] bool fEnable);

			// Token: 0x060012F7 RID: 4855
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int OnDocWindowActivate([MarshalAs(UnmanagedType.Bool)] [In] bool fActivate);

			// Token: 0x060012F8 RID: 4856
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int OnFrameWindowActivate([MarshalAs(UnmanagedType.Bool)] [In] bool fActivate);

			// Token: 0x060012F9 RID: 4857
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int ResizeBorder([In] NativeMethods.COMRECT rect, [In] UnsafeNativeMethods.IOleInPlaceUIWindow doc, bool fFrameWindow);

			// Token: 0x060012FA RID: 4858
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int TranslateAccelerator([In] ref MSG msg, [In] ref Guid group, [MarshalAs(UnmanagedType.I4)] [In] int nCmdID);

			// Token: 0x060012FB RID: 4859
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int GetOptionKeyPath([MarshalAs(UnmanagedType.LPArray)] [Out] string[] pbstrKey, [MarshalAs(UnmanagedType.U4)] [In] int dw);

			// Token: 0x060012FC RID: 4860
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int GetDropTarget([MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IOleDropTarget pDropTarget, [MarshalAs(UnmanagedType.Interface)] out UnsafeNativeMethods.IOleDropTarget ppDropTarget);

			// Token: 0x060012FD RID: 4861
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int GetExternal([MarshalAs(UnmanagedType.IDispatch)] out object ppDispatch);

			// Token: 0x060012FE RID: 4862
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int TranslateUrl([MarshalAs(UnmanagedType.U4)] [In] int dwTranslate, [MarshalAs(UnmanagedType.LPWStr)] [In] string strURLIn, [MarshalAs(UnmanagedType.LPWStr)] out string pstrURLOut);

			// Token: 0x060012FF RID: 4863
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int FilterDataObject(IDataObject pDO, out IDataObject ppDORet);
		}

		// Token: 0x02000241 RID: 577
		[Guid("3050F21F-98B5-11CF-BB82-00AA00BDCE0B")]
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[ComImport]
		internal interface IHTMLElementCollection
		{
			// Token: 0x06001300 RID: 4864
			string toString();

			// Token: 0x06001301 RID: 4865
			void SetLength(int p);

			// Token: 0x06001302 RID: 4866
			int GetLength();

			// Token: 0x06001303 RID: 4867
			[return: MarshalAs(UnmanagedType.Interface)]
			object Get_newEnum();

			// Token: 0x06001304 RID: 4868
			[return: MarshalAs(UnmanagedType.IDispatch)]
			object Item(object idOrName, object index);

			// Token: 0x06001305 RID: 4869
			[return: MarshalAs(UnmanagedType.Interface)]
			object Tags(object tagName);
		}

		// Token: 0x02000242 RID: 578
		[Guid("626FC520-A41E-11CF-A731-00A0C9082637")]
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[ComImport]
		internal interface IHTMLDocument
		{
			// Token: 0x06001306 RID: 4870
			[return: MarshalAs(UnmanagedType.IDispatch)]
			object GetScript();
		}

		// Token: 0x02000243 RID: 579
		[Guid("332C4425-26CB-11D0-B483-00C04FD90119")]
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[ComImport]
		internal interface IHTMLDocument2 : UnsafeNativeMethods.IHTMLDocument
		{
			// Token: 0x06001307 RID: 4871
			[return: MarshalAs(UnmanagedType.Interface)]
			object GetScript();

			// Token: 0x06001308 RID: 4872
			UnsafeNativeMethods.IHTMLElementCollection GetAll();

			// Token: 0x06001309 RID: 4873
			[return: MarshalAs(UnmanagedType.Interface)]
			object GetBody();

			// Token: 0x0600130A RID: 4874
			[return: MarshalAs(UnmanagedType.Interface)]
			object GetActiveElement();

			// Token: 0x0600130B RID: 4875
			UnsafeNativeMethods.IHTMLElementCollection GetImages();

			// Token: 0x0600130C RID: 4876
			UnsafeNativeMethods.IHTMLElementCollection GetApplets();

			// Token: 0x0600130D RID: 4877
			UnsafeNativeMethods.IHTMLElementCollection GetLinks();

			// Token: 0x0600130E RID: 4878
			UnsafeNativeMethods.IHTMLElementCollection GetForms();

			// Token: 0x0600130F RID: 4879
			UnsafeNativeMethods.IHTMLElementCollection GetAnchors();

			// Token: 0x06001310 RID: 4880
			void SetTitle(string p);

			// Token: 0x06001311 RID: 4881
			string GetTitle();

			// Token: 0x06001312 RID: 4882
			UnsafeNativeMethods.IHTMLElementCollection GetScripts();

			// Token: 0x06001313 RID: 4883
			void SetDesignMode(string p);

			// Token: 0x06001314 RID: 4884
			string GetDesignMode();

			// Token: 0x06001315 RID: 4885
			[return: MarshalAs(UnmanagedType.Interface)]
			object GetSelection();

			// Token: 0x06001316 RID: 4886
			string GetReadyState();

			// Token: 0x06001317 RID: 4887
			[return: MarshalAs(UnmanagedType.Interface)]
			object GetFrames();

			// Token: 0x06001318 RID: 4888
			UnsafeNativeMethods.IHTMLElementCollection GetEmbeds();

			// Token: 0x06001319 RID: 4889
			UnsafeNativeMethods.IHTMLElementCollection GetPlugins();

			// Token: 0x0600131A RID: 4890
			void SetAlinkColor(object c);

			// Token: 0x0600131B RID: 4891
			object GetAlinkColor();

			// Token: 0x0600131C RID: 4892
			void SetBgColor(object c);

			// Token: 0x0600131D RID: 4893
			object GetBgColor();

			// Token: 0x0600131E RID: 4894
			void SetFgColor(object c);

			// Token: 0x0600131F RID: 4895
			object GetFgColor();

			// Token: 0x06001320 RID: 4896
			void SetLinkColor(object c);

			// Token: 0x06001321 RID: 4897
			object GetLinkColor();

			// Token: 0x06001322 RID: 4898
			void SetVlinkColor(object c);

			// Token: 0x06001323 RID: 4899
			object GetVlinkColor();

			// Token: 0x06001324 RID: 4900
			string GetReferrer();

			// Token: 0x06001325 RID: 4901
			UnsafeNativeMethods.IHTMLLocation GetLocation();

			// Token: 0x06001326 RID: 4902
			string GetLastModified();

			// Token: 0x06001327 RID: 4903
			void SetUrl(string p);

			// Token: 0x06001328 RID: 4904
			string GetUrl();

			// Token: 0x06001329 RID: 4905
			void SetDomain(string p);

			// Token: 0x0600132A RID: 4906
			string GetDomain();

			// Token: 0x0600132B RID: 4907
			void SetCookie(string p);

			// Token: 0x0600132C RID: 4908
			string GetCookie();

			// Token: 0x0600132D RID: 4909
			void SetExpando(bool p);

			// Token: 0x0600132E RID: 4910
			bool GetExpando();

			// Token: 0x0600132F RID: 4911
			void SetCharset(string p);

			// Token: 0x06001330 RID: 4912
			string GetCharset();

			// Token: 0x06001331 RID: 4913
			void SetDefaultCharset(string p);

			// Token: 0x06001332 RID: 4914
			string GetDefaultCharset();

			// Token: 0x06001333 RID: 4915
			string GetMimeType();

			// Token: 0x06001334 RID: 4916
			string GetFileSize();

			// Token: 0x06001335 RID: 4917
			string GetFileCreatedDate();

			// Token: 0x06001336 RID: 4918
			string GetFileModifiedDate();

			// Token: 0x06001337 RID: 4919
			string GetFileUpdatedDate();

			// Token: 0x06001338 RID: 4920
			string GetSecurity();

			// Token: 0x06001339 RID: 4921
			string GetProtocol();

			// Token: 0x0600133A RID: 4922
			string GetNameProp();

			// Token: 0x0600133B RID: 4923
			int Write([MarshalAs(UnmanagedType.SafeArray)] [In] object[] psarray);

			// Token: 0x0600133C RID: 4924
			int WriteLine([MarshalAs(UnmanagedType.SafeArray)] [In] object[] psarray);

			// Token: 0x0600133D RID: 4925
			[return: MarshalAs(UnmanagedType.Interface)]
			object Open(string mimeExtension, object name, object features, object replace);

			// Token: 0x0600133E RID: 4926
			void Close();

			// Token: 0x0600133F RID: 4927
			void Clear();

			// Token: 0x06001340 RID: 4928
			bool QueryCommandSupported(string cmdID);

			// Token: 0x06001341 RID: 4929
			bool QueryCommandEnabled(string cmdID);

			// Token: 0x06001342 RID: 4930
			bool QueryCommandState(string cmdID);

			// Token: 0x06001343 RID: 4931
			bool QueryCommandIndeterm(string cmdID);

			// Token: 0x06001344 RID: 4932
			string QueryCommandText(string cmdID);

			// Token: 0x06001345 RID: 4933
			object QueryCommandValue(string cmdID);

			// Token: 0x06001346 RID: 4934
			bool ExecCommand(string cmdID, bool showUI, object value);

			// Token: 0x06001347 RID: 4935
			bool ExecCommandShowHelp(string cmdID);

			// Token: 0x06001348 RID: 4936
			[return: MarshalAs(UnmanagedType.Interface)]
			object CreateElement(string eTag);

			// Token: 0x06001349 RID: 4937
			void SetOnhelp(object p);

			// Token: 0x0600134A RID: 4938
			object GetOnhelp();

			// Token: 0x0600134B RID: 4939
			void SetOnclick(object p);

			// Token: 0x0600134C RID: 4940
			object GetOnclick();

			// Token: 0x0600134D RID: 4941
			void SetOndblclick(object p);

			// Token: 0x0600134E RID: 4942
			object GetOndblclick();

			// Token: 0x0600134F RID: 4943
			void SetOnkeyup(object p);

			// Token: 0x06001350 RID: 4944
			object GetOnkeyup();

			// Token: 0x06001351 RID: 4945
			void SetOnkeydown(object p);

			// Token: 0x06001352 RID: 4946
			object GetOnkeydown();

			// Token: 0x06001353 RID: 4947
			void SetOnkeypress(object p);

			// Token: 0x06001354 RID: 4948
			object GetOnkeypress();

			// Token: 0x06001355 RID: 4949
			void SetOnmouseup(object p);

			// Token: 0x06001356 RID: 4950
			object GetOnmouseup();

			// Token: 0x06001357 RID: 4951
			void SetOnmousedown(object p);

			// Token: 0x06001358 RID: 4952
			object GetOnmousedown();

			// Token: 0x06001359 RID: 4953
			void SetOnmousemove(object p);

			// Token: 0x0600135A RID: 4954
			object GetOnmousemove();

			// Token: 0x0600135B RID: 4955
			void SetOnmouseout(object p);

			// Token: 0x0600135C RID: 4956
			object GetOnmouseout();

			// Token: 0x0600135D RID: 4957
			void SetOnmouseover(object p);

			// Token: 0x0600135E RID: 4958
			object GetOnmouseover();

			// Token: 0x0600135F RID: 4959
			void SetOnreadystatechange(object p);

			// Token: 0x06001360 RID: 4960
			object GetOnreadystatechange();

			// Token: 0x06001361 RID: 4961
			void SetOnafterupdate(object p);

			// Token: 0x06001362 RID: 4962
			object GetOnafterupdate();

			// Token: 0x06001363 RID: 4963
			void SetOnrowexit(object p);

			// Token: 0x06001364 RID: 4964
			object GetOnrowexit();

			// Token: 0x06001365 RID: 4965
			void SetOnrowenter(object p);

			// Token: 0x06001366 RID: 4966
			object GetOnrowenter();

			// Token: 0x06001367 RID: 4967
			void SetOndragstart(object p);

			// Token: 0x06001368 RID: 4968
			object GetOndragstart();

			// Token: 0x06001369 RID: 4969
			void SetOnselectstart(object p);

			// Token: 0x0600136A RID: 4970
			object GetOnselectstart();

			// Token: 0x0600136B RID: 4971
			[return: MarshalAs(UnmanagedType.Interface)]
			object ElementFromPoint(int x, int y);

			// Token: 0x0600136C RID: 4972
			[return: MarshalAs(UnmanagedType.Interface)]
			object GetParentWindow();

			// Token: 0x0600136D RID: 4973
			[return: MarshalAs(UnmanagedType.Interface)]
			object GetStyleSheets();

			// Token: 0x0600136E RID: 4974
			void SetOnbeforeupdate(object p);

			// Token: 0x0600136F RID: 4975
			object GetOnbeforeupdate();

			// Token: 0x06001370 RID: 4976
			void SetOnerrorupdate(object p);

			// Token: 0x06001371 RID: 4977
			object GetOnerrorupdate();

			// Token: 0x06001372 RID: 4978
			string toString();

			// Token: 0x06001373 RID: 4979
			[return: MarshalAs(UnmanagedType.Interface)]
			object CreateStyleSheet(string bstrHref, int lIndex);
		}

		// Token: 0x02000244 RID: 580
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[Guid("163BB1E0-6E00-11CF-837A-48DC04C10000")]
		[ComImport]
		internal interface IHTMLLocation
		{
			// Token: 0x06001374 RID: 4980
			void SetHref(string p);

			// Token: 0x06001375 RID: 4981
			string GetHref();

			// Token: 0x06001376 RID: 4982
			void SetProtocol(string p);

			// Token: 0x06001377 RID: 4983
			string GetProtocol();

			// Token: 0x06001378 RID: 4984
			void SetHost(string p);

			// Token: 0x06001379 RID: 4985
			string GetHost();

			// Token: 0x0600137A RID: 4986
			void SetHostname(string p);

			// Token: 0x0600137B RID: 4987
			string GetHostname();

			// Token: 0x0600137C RID: 4988
			void SetPort(string p);

			// Token: 0x0600137D RID: 4989
			string GetPort();

			// Token: 0x0600137E RID: 4990
			void SetPathname(string p);

			// Token: 0x0600137F RID: 4991
			string GetPathname();

			// Token: 0x06001380 RID: 4992
			void SetSearch(string p);

			// Token: 0x06001381 RID: 4993
			string GetSearch();

			// Token: 0x06001382 RID: 4994
			void SetHash(string p);

			// Token: 0x06001383 RID: 4995
			string GetHash();

			// Token: 0x06001384 RID: 4996
			void Reload(bool flag);

			// Token: 0x06001385 RID: 4997
			void Replace(string bstr);

			// Token: 0x06001386 RID: 4998
			void Assign(string bstr);
		}

		// Token: 0x02000245 RID: 581
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[Guid("3050f6cf-98b5-11cf-bb82-00aa00bdce0b")]
		[ComImport]
		internal interface IHTMLWindow4
		{
			// Token: 0x06001387 RID: 4999
			[return: MarshalAs(UnmanagedType.IDispatch)]
			object CreatePopup([In] ref object reserved);

			// Token: 0x06001388 RID: 5000
			[return: MarshalAs(UnmanagedType.Interface)]
			object frameElement();
		}

		// Token: 0x02000246 RID: 582
		internal static class ArrayToVARIANTHelper
		{
			// Token: 0x0600138A RID: 5002 RVA: 0x0005F6BC File Offset: 0x0005DCBC
			public unsafe static IntPtr ArrayToVARIANTVector(object[] args)
			{
				IntPtr intPtr = IntPtr.Zero;
				int i = 0;
				checked
				{
					try
					{
						int num = args.Length;
						intPtr = Marshal.AllocCoTaskMem(num * UnsafeNativeMethods.ArrayToVARIANTHelper.VariantSize);
						byte* ptr = (byte*)((void*)intPtr);
						for (i = 0; i < num; i++)
						{
							Marshal.GetNativeVariantForObject(args[i], (IntPtr)((void*)(ptr + UnsafeNativeMethods.ArrayToVARIANTHelper.VariantSize * i)));
						}
					}
					catch
					{
						if (intPtr != IntPtr.Zero)
						{
							UnsafeNativeMethods.ArrayToVARIANTHelper.FreeVARIANTVector(intPtr, i);
						}
						throw;
					}
					return intPtr;
				}
			}

			// Token: 0x0600138B RID: 5003 RVA: 0x0005F738 File Offset: 0x0005DD38
			public unsafe static void FreeVARIANTVector(IntPtr mem, int len)
			{
				int num = 0;
				byte* ptr = (byte*)((void*)mem);
				for (int i = 0; i < len; i++)
				{
					int num2 = UnsafeNativeMethods.VariantClear((IntPtr)((void*)(checked(ptr + UnsafeNativeMethods.ArrayToVARIANTHelper.VariantSize * i))));
					if (NativeMethods.Succeeded(num) && NativeMethods.Failed(num2))
					{
						num = num2;
					}
				}
				Marshal.FreeCoTaskMem(mem);
				if (NativeMethods.Failed(num))
				{
					Marshal.ThrowExceptionForHR(num);
				}
			}

			// Token: 0x040016A5 RID: 5797
			private static readonly int VariantSize = (int)Marshal.OffsetOf(typeof(UnsafeNativeMethods.ArrayToVARIANTHelper.FindSizeOfVariant), "b");

			// Token: 0x02000333 RID: 819
			[StructLayout(LayoutKind.Sequential, Pack = 1)]
			private struct FindSizeOfVariant
			{
				// Token: 0x04001A7C RID: 6780
				[MarshalAs(UnmanagedType.Struct)]
				public object var;

				// Token: 0x04001A7D RID: 6781
				public byte b;
			}
		}

		// Token: 0x02000247 RID: 583
		[Guid("7FD52380-4E07-101B-AE2D-08002B2EC713")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface IPersistStreamInit
		{
			// Token: 0x0600138C RID: 5004
			void GetClassID(out Guid pClassID);

			// Token: 0x0600138D RID: 5005
			[PreserveSig]
			int IsDirty();

			// Token: 0x0600138E RID: 5006
			void Load([MarshalAs(UnmanagedType.Interface)] [In] System.Runtime.InteropServices.ComTypes.IStream pstm);

			// Token: 0x0600138F RID: 5007
			void Save([MarshalAs(UnmanagedType.Interface)] [In] UnsafeNativeMethods.IStream pstm, [MarshalAs(UnmanagedType.Bool)] [In] bool fClearDirty);

			// Token: 0x06001390 RID: 5008
			void GetSizeMax([MarshalAs(UnmanagedType.LPArray)] [Out] long pcbSize);

			// Token: 0x06001391 RID: 5009
			void InitNew();
		}

		// Token: 0x02000248 RID: 584
		[Flags]
		internal enum BrowserNavConstants : uint
		{
			// Token: 0x040016A7 RID: 5799
			OpenInNewWindow = 1U,
			// Token: 0x040016A8 RID: 5800
			NoHistory = 2U,
			// Token: 0x040016A9 RID: 5801
			NoReadFromCache = 4U,
			// Token: 0x040016AA RID: 5802
			NoWriteToCache = 8U,
			// Token: 0x040016AB RID: 5803
			AllowAutosearch = 16U,
			// Token: 0x040016AC RID: 5804
			BrowserBar = 32U,
			// Token: 0x040016AD RID: 5805
			Hyperlink = 64U,
			// Token: 0x040016AE RID: 5806
			EnforceRestricted = 128U,
			// Token: 0x040016AF RID: 5807
			NewWindowsManaged = 256U,
			// Token: 0x040016B0 RID: 5808
			UntrustedForDownload = 512U,
			// Token: 0x040016B1 RID: 5809
			TrustedForActiveX = 1024U,
			// Token: 0x040016B2 RID: 5810
			OpenInNewTab = 2048U,
			// Token: 0x040016B3 RID: 5811
			OpenInBackgroundTab = 4096U,
			// Token: 0x040016B4 RID: 5812
			KeepWordWheelText = 8192U
		}

		// Token: 0x02000249 RID: 585
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("79eac9ee-baf9-11ce-8c82-00aa004ba90b")]
		[ComVisible(false)]
		[ComImport]
		internal interface IInternetSecurityManager
		{
			// Token: 0x06001392 RID: 5010
			void SetSecuritySite(NativeMethods.IInternetSecurityMgrSite pSite);

			// Token: 0x06001393 RID: 5011
			unsafe void GetSecuritySite(void** ppSite);

			// Token: 0x06001394 RID: 5012
			void MapUrlToZone([MarshalAs(UnmanagedType.BStr)] [In] string pwszUrl, out int pdwZone, [In] int dwFlags);

			// Token: 0x06001395 RID: 5013
			unsafe void GetSecurityId(string pwszUrl, byte* pbSecurityId, int* pcbSecurityId, int dwReserved);

			// Token: 0x06001396 RID: 5014
			unsafe void ProcessUrlAction(string pwszUrl, int dwAction, byte* pPolicy, int cbPolicy, byte* pContext, int cbContext, int dwFlags, int dwReserved);

			// Token: 0x06001397 RID: 5015
			unsafe void QueryCustomPolicy(string pwszUrl, void* guidKey, byte** ppPolicy, int* pcbPolicy, byte* pContext, int cbContext, int dwReserved);

			// Token: 0x06001398 RID: 5016
			void SetZoneMapping(int dwZone, string lpszPattern, int dwFlags);

			// Token: 0x06001399 RID: 5017
			unsafe void GetZoneMappings(int dwZone, void** ppenumString, int dwFlags);
		}

		// Token: 0x0200024A RID: 586
		internal sealed class SafeFileMappingHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x0600139A RID: 5018 RVA: 0x0005F797 File Offset: 0x0005DD97
			internal SafeFileMappingHandle(IntPtr handle) : base(false)
			{
				base.SetHandle(handle);
			}

			// Token: 0x0600139B RID: 5019 RVA: 0x0005F511 File Offset: 0x0005DB11
			internal SafeFileMappingHandle() : base(true)
			{
			}

			// Token: 0x1700036E RID: 878
			// (get) Token: 0x0600139C RID: 5020 RVA: 0x0005F7A7 File Offset: 0x0005DDA7
			public override bool IsInvalid
			{
				get
				{
					return this.handle == IntPtr.Zero;
				}
			}

			// Token: 0x0600139D RID: 5021 RVA: 0x0005F7B9 File Offset: 0x0005DDB9
			protected override bool ReleaseHandle()
			{
				return UnsafeNativeMethods.CloseHandleNoThrow(new HandleRef(null, this.handle));
			}
		}

		// Token: 0x0200024B RID: 587
		internal sealed class SafeViewOfFileHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x0600139E RID: 5022 RVA: 0x0005F511 File Offset: 0x0005DB11
			internal SafeViewOfFileHandle() : base(true)
			{
			}

			// Token: 0x1700036F RID: 879
			// (get) Token: 0x0600139F RID: 5023 RVA: 0x0005F7CC File Offset: 0x0005DDCC
			internal unsafe void* Memory
			{
				get
				{
					return (void*)this.handle;
				}
			}

			// Token: 0x060013A0 RID: 5024 RVA: 0x0005F7D9 File Offset: 0x0005DDD9
			protected override bool ReleaseHandle()
			{
				return UnsafeNativeMethods.UnmapViewOfFileNoThrow(new HandleRef(null, this.handle));
			}
		}

		// Token: 0x0200024C RID: 588
		[StructLayout(LayoutKind.Sequential)]
		internal class ICONINFO_IMPL
		{
			// Token: 0x040016B5 RID: 5813
			public bool fIcon;

			// Token: 0x040016B6 RID: 5814
			public int xHotspot;

			// Token: 0x040016B7 RID: 5815
			public int yHotspot;

			// Token: 0x040016B8 RID: 5816
			public IntPtr hbmMask = IntPtr.Zero;

			// Token: 0x040016B9 RID: 5817
			public IntPtr hbmColor = IntPtr.Zero;
		}

		// Token: 0x0200024D RID: 589
		[StructLayout(LayoutKind.Explicit)]
		internal struct ULARGE_INTEGER
		{
			// Token: 0x040016BA RID: 5818
			[FieldOffset(0)]
			internal uint LowPart;

			// Token: 0x040016BB RID: 5819
			[FieldOffset(4)]
			internal uint HighPart;

			// Token: 0x040016BC RID: 5820
			[FieldOffset(0)]
			internal ulong QuadPart;
		}

		// Token: 0x0200024E RID: 590
		[StructLayout(LayoutKind.Explicit)]
		internal struct LARGE_INTEGER
		{
			// Token: 0x040016BD RID: 5821
			[FieldOffset(0)]
			internal int LowPart;

			// Token: 0x040016BE RID: 5822
			[FieldOffset(4)]
			internal int HighPart;

			// Token: 0x040016BF RID: 5823
			[FieldOffset(0)]
			internal long QuadPart;
		}

		// Token: 0x0200024F RID: 591
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		internal struct MOUSEQUERY
		{
			// Token: 0x040016C0 RID: 5824
			internal uint uMsg;

			// Token: 0x040016C1 RID: 5825
			internal IntPtr wParam;

			// Token: 0x040016C2 RID: 5826
			internal IntPtr lParam;

			// Token: 0x040016C3 RID: 5827
			internal int ptX;

			// Token: 0x040016C4 RID: 5828
			internal int ptY;

			// Token: 0x040016C5 RID: 5829
			internal IntPtr hwnd;
		}

		// Token: 0x02000250 RID: 592
		public struct PROFILEHEADER
		{
			// Token: 0x040016C6 RID: 5830
			public uint phSize;

			// Token: 0x040016C7 RID: 5831
			public uint phCMMType;

			// Token: 0x040016C8 RID: 5832
			public uint phVersion;

			// Token: 0x040016C9 RID: 5833
			public uint phClass;

			// Token: 0x040016CA RID: 5834
			public NativeMethods.ColorSpace phDataColorSpace;

			// Token: 0x040016CB RID: 5835
			public uint phConnectionSpace;

			// Token: 0x040016CC RID: 5836
			public uint phDateTime_0;

			// Token: 0x040016CD RID: 5837
			public uint phDateTime_1;

			// Token: 0x040016CE RID: 5838
			public uint phDateTime_2;

			// Token: 0x040016CF RID: 5839
			public uint phSignature;

			// Token: 0x040016D0 RID: 5840
			public uint phPlatform;

			// Token: 0x040016D1 RID: 5841
			public uint phProfileFlags;

			// Token: 0x040016D2 RID: 5842
			public uint phManufacturer;

			// Token: 0x040016D3 RID: 5843
			public uint phModel;

			// Token: 0x040016D4 RID: 5844
			public uint phAttributes_0;

			// Token: 0x040016D5 RID: 5845
			public uint phAttributes_1;

			// Token: 0x040016D6 RID: 5846
			public uint phRenderingIntent;

			// Token: 0x040016D7 RID: 5847
			public uint phIlluminant_0;

			// Token: 0x040016D8 RID: 5848
			public uint phIlluminant_1;

			// Token: 0x040016D9 RID: 5849
			public uint phIlluminant_2;

			// Token: 0x040016DA RID: 5850
			public uint phCreator;

			// Token: 0x040016DB RID: 5851
			[FixedBuffer(typeof(byte), 44)]
			public UnsafeNativeMethods.PROFILEHEADER.<phReserved>e__FixedBuffer phReserved;

			// Token: 0x02000334 RID: 820
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 44)]
			public struct <phReserved>e__FixedBuffer
			{
				// Token: 0x04001A7E RID: 6782
				public byte FixedElementField;
			}
		}

		// Token: 0x02000251 RID: 593
		public struct PROFILE
		{
			// Token: 0x040016DC RID: 5852
			public NativeMethods.ProfileType dwType;

			// Token: 0x040016DD RID: 5853
			public unsafe void* pProfileData;

			// Token: 0x040016DE RID: 5854
			public uint cbDataSize;
		}

		// Token: 0x02000252 RID: 594
		public enum HookType
		{
			// Token: 0x040016E0 RID: 5856
			WH_JOURNALRECORD,
			// Token: 0x040016E1 RID: 5857
			WH_JOURNALPLAYBACK,
			// Token: 0x040016E2 RID: 5858
			WH_KEYBOARD,
			// Token: 0x040016E3 RID: 5859
			WH_GETMESSAGE,
			// Token: 0x040016E4 RID: 5860
			WH_CALLWNDPROC,
			// Token: 0x040016E5 RID: 5861
			WH_CBT,
			// Token: 0x040016E6 RID: 5862
			WH_SYSMSGFILTER,
			// Token: 0x040016E7 RID: 5863
			WH_MOUSE,
			// Token: 0x040016E8 RID: 5864
			WH_HARDWARE,
			// Token: 0x040016E9 RID: 5865
			WH_DEBUG,
			// Token: 0x040016EA RID: 5866
			WH_SHELL,
			// Token: 0x040016EB RID: 5867
			WH_FOREGROUNDIDLE,
			// Token: 0x040016EC RID: 5868
			WH_CALLWNDPROCRET,
			// Token: 0x040016ED RID: 5869
			WH_KEYBOARD_LL,
			// Token: 0x040016EE RID: 5870
			WH_MOUSE_LL
		}

		// Token: 0x02000253 RID: 595
		public struct MOUSEHOOKSTRUCT
		{
			// Token: 0x040016EF RID: 5871
			public NativeMethods.POINT pt;

			// Token: 0x040016F0 RID: 5872
			public IntPtr hwnd;

			// Token: 0x040016F1 RID: 5873
			public uint wHitTestCode;

			// Token: 0x040016F2 RID: 5874
			public IntPtr dwExtraInfo;
		}

		// Token: 0x02000254 RID: 596
		// (Invoke) Token: 0x060013A3 RID: 5027
		public delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);

		// Token: 0x02000255 RID: 597
		[Flags]
		public enum PopFlags
		{
			// Token: 0x040016F4 RID: 5876
			TF_POPF_ALL = 1
		}

		// Token: 0x02000256 RID: 598
		[Flags]
		public enum CreateContextFlags
		{

		}

		// Token: 0x02000257 RID: 599
		public enum TsGravity
		{
			// Token: 0x040016F7 RID: 5879
			TS_GR_BACKWARD,
			// Token: 0x040016F8 RID: 5880
			TS_GR_FORWARD
		}

		// Token: 0x02000258 RID: 600
		public enum TsShiftDir
		{
			// Token: 0x040016FA RID: 5882
			TS_SD_BACKWARD,
			// Token: 0x040016FB RID: 5883
			TS_SD_FORWARD
		}

		// Token: 0x02000259 RID: 601
		[Flags]
		public enum SetTextFlags
		{
			// Token: 0x040016FD RID: 5885
			TS_ST_CORRECTION = 1
		}

		// Token: 0x0200025A RID: 602
		[Flags]
		public enum InsertEmbeddedFlags
		{
			// Token: 0x040016FF RID: 5887
			TS_IE_CORRECTION = 1
		}

		// Token: 0x0200025B RID: 603
		[Flags]
		public enum InsertAtSelectionFlags
		{
			// Token: 0x04001701 RID: 5889
			TS_IAS_NOQUERY = 1,
			// Token: 0x04001702 RID: 5890
			TS_IAS_QUERYONLY = 2
		}

		// Token: 0x0200025C RID: 604
		[Flags]
		public enum AdviseFlags
		{
			// Token: 0x04001704 RID: 5892
			TS_AS_TEXT_CHANGE = 1,
			// Token: 0x04001705 RID: 5893
			TS_AS_SEL_CHANGE = 2,
			// Token: 0x04001706 RID: 5894
			TS_AS_LAYOUT_CHANGE = 4,
			// Token: 0x04001707 RID: 5895
			TS_AS_ATTR_CHANGE = 8,
			// Token: 0x04001708 RID: 5896
			TS_AS_STATUS_CHANGE = 16
		}

		// Token: 0x0200025D RID: 605
		[Flags]
		public enum LockFlags
		{
			// Token: 0x0400170A RID: 5898
			TS_LF_SYNC = 1,
			// Token: 0x0400170B RID: 5899
			TS_LF_READ = 2,
			// Token: 0x0400170C RID: 5900
			TS_LF_WRITE = 4,
			// Token: 0x0400170D RID: 5901
			TS_LF_READWRITE = 6
		}

		// Token: 0x0200025E RID: 606
		[Flags]
		public enum DynamicStatusFlags
		{
			// Token: 0x0400170F RID: 5903
			TS_SD_READONLY = 1,
			// Token: 0x04001710 RID: 5904
			TS_SD_LOADING = 2
		}

		// Token: 0x0200025F RID: 607
		[Flags]
		public enum StaticStatusFlags
		{
			// Token: 0x04001712 RID: 5906
			TS_SS_DISJOINTSEL = 1,
			// Token: 0x04001713 RID: 5907
			TS_SS_REGIONS = 2,
			// Token: 0x04001714 RID: 5908
			TS_SS_TRANSITORY = 4,
			// Token: 0x04001715 RID: 5909
			TS_SS_NOHIDDENTEXT = 8
		}

		// Token: 0x02000260 RID: 608
		[Flags]
		public enum AttributeFlags
		{
			// Token: 0x04001717 RID: 5911
			TS_ATTR_FIND_BACKWARDS = 1,
			// Token: 0x04001718 RID: 5912
			TS_ATTR_FIND_WANT_OFFSET = 2,
			// Token: 0x04001719 RID: 5913
			TS_ATTR_FIND_UPDATESTART = 4,
			// Token: 0x0400171A RID: 5914
			TS_ATTR_FIND_WANT_VALUE = 8,
			// Token: 0x0400171B RID: 5915
			TS_ATTR_FIND_WANT_END = 16,
			// Token: 0x0400171C RID: 5916
			TS_ATTR_FIND_HIDDEN = 32
		}

		// Token: 0x02000261 RID: 609
		[Flags]
		public enum GetPositionFromPointFlags
		{
			// Token: 0x0400171E RID: 5918
			GXFPF_ROUND_NEAREST = 1,
			// Token: 0x0400171F RID: 5919
			GXFPF_NEAREST = 2
		}

		// Token: 0x02000262 RID: 610
		public enum TsActiveSelEnd
		{
			// Token: 0x04001721 RID: 5921
			TS_AE_NONE,
			// Token: 0x04001722 RID: 5922
			TS_AE_START,
			// Token: 0x04001723 RID: 5923
			TS_AE_END
		}

		// Token: 0x02000263 RID: 611
		public enum TsRunType
		{
			// Token: 0x04001725 RID: 5925
			TS_RT_PLAIN,
			// Token: 0x04001726 RID: 5926
			TS_RT_HIDDEN,
			// Token: 0x04001727 RID: 5927
			TS_RT_OPAQUE
		}

		// Token: 0x02000264 RID: 612
		[Flags]
		public enum OnTextChangeFlags
		{
			// Token: 0x04001729 RID: 5929
			TS_TC_CORRECTION = 1
		}

		// Token: 0x02000265 RID: 613
		public enum TsLayoutCode
		{
			// Token: 0x0400172B RID: 5931
			TS_LC_CREATE,
			// Token: 0x0400172C RID: 5932
			TS_LC_CHANGE,
			// Token: 0x0400172D RID: 5933
			TS_LC_DESTROY
		}

		// Token: 0x02000266 RID: 614
		public enum TfGravity
		{
			// Token: 0x0400172F RID: 5935
			TF_GR_BACKWARD,
			// Token: 0x04001730 RID: 5936
			TF_GR_FORWARD
		}

		// Token: 0x02000267 RID: 615
		public enum TfShiftDir
		{
			// Token: 0x04001732 RID: 5938
			TF_SD_BACKWARD,
			// Token: 0x04001733 RID: 5939
			TF_SD_FORWARD
		}

		// Token: 0x02000268 RID: 616
		public enum TfAnchor
		{
			// Token: 0x04001735 RID: 5941
			TF_ANCHOR_START,
			// Token: 0x04001736 RID: 5942
			TF_ANCHOR_END
		}

		// Token: 0x02000269 RID: 617
		public enum TF_DA_COLORTYPE
		{
			// Token: 0x04001738 RID: 5944
			TF_CT_NONE,
			// Token: 0x04001739 RID: 5945
			TF_CT_SYSCOLOR,
			// Token: 0x0400173A RID: 5946
			TF_CT_COLORREF
		}

		// Token: 0x0200026A RID: 618
		public enum TF_DA_LINESTYLE
		{
			// Token: 0x0400173C RID: 5948
			TF_LS_NONE,
			// Token: 0x0400173D RID: 5949
			TF_LS_SOLID,
			// Token: 0x0400173E RID: 5950
			TF_LS_DOT,
			// Token: 0x0400173F RID: 5951
			TF_LS_DASH,
			// Token: 0x04001740 RID: 5952
			TF_LS_SQUIGGLE
		}

		// Token: 0x0200026B RID: 619
		public enum TF_DA_ATTR_INFO
		{
			// Token: 0x04001742 RID: 5954
			TF_ATTR_INPUT,
			// Token: 0x04001743 RID: 5955
			TF_ATTR_TARGET_CONVERTED,
			// Token: 0x04001744 RID: 5956
			TF_ATTR_CONVERTED,
			// Token: 0x04001745 RID: 5957
			TF_ATTR_TARGET_NOTCONVERTED,
			// Token: 0x04001746 RID: 5958
			TF_ATTR_INPUT_ERROR,
			// Token: 0x04001747 RID: 5959
			TF_ATTR_FIXEDCONVERTED,
			// Token: 0x04001748 RID: 5960
			TF_ATTR_OTHER = -1
		}

		// Token: 0x0200026C RID: 620
		[Flags]
		public enum GetRenderingMarkupFlags
		{
			// Token: 0x0400174A RID: 5962
			TF_GRM_INCLUDE_PROPERTY = 1
		}

		// Token: 0x0200026D RID: 621
		[Flags]
		public enum FindRenderingMarkupFlags
		{
			// Token: 0x0400174C RID: 5964
			TF_FRM_INCLUDE_PROPERTY = 1,
			// Token: 0x0400174D RID: 5965
			TF_FRM_BACKWARD = 2,
			// Token: 0x0400174E RID: 5966
			TF_FRM_NO_CONTAINED = 4,
			// Token: 0x0400174F RID: 5967
			TF_FRM_NO_RANGE = 8
		}

		// Token: 0x0200026E RID: 622
		[Flags]
		public enum ConversionModeFlags
		{
			// Token: 0x04001751 RID: 5969
			TF_CONVERSIONMODE_ALPHANUMERIC = 0,
			// Token: 0x04001752 RID: 5970
			TF_CONVERSIONMODE_NATIVE = 1,
			// Token: 0x04001753 RID: 5971
			TF_CONVERSIONMODE_KATAKANA = 2,
			// Token: 0x04001754 RID: 5972
			TF_CONVERSIONMODE_FULLSHAPE = 8,
			// Token: 0x04001755 RID: 5973
			TF_CONVERSIONMODE_ROMAN = 16,
			// Token: 0x04001756 RID: 5974
			TF_CONVERSIONMODE_CHARCODE = 32,
			// Token: 0x04001757 RID: 5975
			TF_CONVERSIONMODE_NOCONVERSION = 256,
			// Token: 0x04001758 RID: 5976
			TF_CONVERSIONMODE_EUDC = 512,
			// Token: 0x04001759 RID: 5977
			TF_CONVERSIONMODE_SYMBOL = 1024,
			// Token: 0x0400175A RID: 5978
			TF_CONVERSIONMODE_FIXED = 2048
		}

		// Token: 0x0200026F RID: 623
		[Flags]
		public enum SentenceModeFlags
		{
			// Token: 0x0400175C RID: 5980
			TF_SENTENCEMODE_NONE = 0,
			// Token: 0x0400175D RID: 5981
			TF_SENTENCEMODE_PLAURALCLAUSE = 1,
			// Token: 0x0400175E RID: 5982
			TF_SENTENCEMODE_SINGLECONVERT = 2,
			// Token: 0x0400175F RID: 5983
			TF_SENTENCEMODE_AUTOMATIC = 4,
			// Token: 0x04001760 RID: 5984
			TF_SENTENCEMODE_PHRASEPREDICT = 8,
			// Token: 0x04001761 RID: 5985
			TF_SENTENCEMODE_CONVERSATION = 16
		}

		// Token: 0x02000270 RID: 624
		public enum TfCandidateResult
		{
			// Token: 0x04001763 RID: 5987
			CAND_FINALIZED,
			// Token: 0x04001764 RID: 5988
			CAND_SELECTED,
			// Token: 0x04001765 RID: 5989
			CAND_CANCELED
		}

		// Token: 0x02000271 RID: 625
		public struct POINT
		{
			// Token: 0x04001766 RID: 5990
			public int x;

			// Token: 0x04001767 RID: 5991
			public int y;
		}

		// Token: 0x02000272 RID: 626
		public struct RECT
		{
			// Token: 0x04001768 RID: 5992
			public int left;

			// Token: 0x04001769 RID: 5993
			public int top;

			// Token: 0x0400176A RID: 5994
			public int right;

			// Token: 0x0400176B RID: 5995
			public int bottom;
		}

		// Token: 0x02000273 RID: 627
		public struct TS_STATUS
		{
			// Token: 0x0400176C RID: 5996
			public UnsafeNativeMethods.DynamicStatusFlags dynamicFlags;

			// Token: 0x0400176D RID: 5997
			public UnsafeNativeMethods.StaticStatusFlags staticFlags;
		}

		// Token: 0x02000274 RID: 628
		public struct TS_SELECTIONSTYLE
		{
			// Token: 0x0400176E RID: 5998
			public UnsafeNativeMethods.TsActiveSelEnd ase;

			// Token: 0x0400176F RID: 5999
			[MarshalAs(UnmanagedType.Bool)]
			public bool interimChar;
		}

		// Token: 0x02000275 RID: 629
		public struct TS_SELECTION_ACP
		{
			// Token: 0x04001770 RID: 6000
			public int start;

			// Token: 0x04001771 RID: 6001
			public int end;

			// Token: 0x04001772 RID: 6002
			public UnsafeNativeMethods.TS_SELECTIONSTYLE style;
		}

		// Token: 0x02000276 RID: 630
		public struct TS_RUNINFO
		{
			// Token: 0x04001773 RID: 6003
			public int count;

			// Token: 0x04001774 RID: 6004
			public UnsafeNativeMethods.TsRunType type;
		}

		// Token: 0x02000277 RID: 631
		public struct TS_TEXTCHANGE
		{
			// Token: 0x04001775 RID: 6005
			public int start;

			// Token: 0x04001776 RID: 6006
			public int oldEnd;

			// Token: 0x04001777 RID: 6007
			public int newEnd;
		}

		// Token: 0x02000278 RID: 632
		public struct TS_ATTRVAL
		{
			// Token: 0x04001778 RID: 6008
			public Guid attributeId;

			// Token: 0x04001779 RID: 6009
			public int overlappedId;

			// Token: 0x0400177A RID: 6010
			public int reserved;

			// Token: 0x0400177B RID: 6011
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethods.VARIANT val;
		}

		// Token: 0x02000279 RID: 633
		public struct TF_PRESERVEDKEY
		{
			// Token: 0x0400177C RID: 6012
			public int vKey;

			// Token: 0x0400177D RID: 6013
			public int modifiers;
		}

		// Token: 0x0200027A RID: 634
		public struct TF_DA_COLOR
		{
			// Token: 0x0400177E RID: 6014
			public UnsafeNativeMethods.TF_DA_COLORTYPE type;

			// Token: 0x0400177F RID: 6015
			public int indexOrColorRef;
		}

		// Token: 0x0200027B RID: 635
		public struct TF_DISPLAYATTRIBUTE
		{
			// Token: 0x04001780 RID: 6016
			public UnsafeNativeMethods.TF_DA_COLOR crText;

			// Token: 0x04001781 RID: 6017
			public UnsafeNativeMethods.TF_DA_COLOR crBk;

			// Token: 0x04001782 RID: 6018
			public UnsafeNativeMethods.TF_DA_LINESTYLE lsStyle;

			// Token: 0x04001783 RID: 6019
			[MarshalAs(UnmanagedType.Bool)]
			public bool fBoldLine;

			// Token: 0x04001784 RID: 6020
			public UnsafeNativeMethods.TF_DA_COLOR crLine;

			// Token: 0x04001785 RID: 6021
			public UnsafeNativeMethods.TF_DA_ATTR_INFO bAttr;
		}

		// Token: 0x0200027C RID: 636
		public struct TF_RENDERINGMARKUP
		{
			// Token: 0x04001786 RID: 6022
			public UnsafeNativeMethods.ITfRange range;

			// Token: 0x04001787 RID: 6023
			public UnsafeNativeMethods.TF_DISPLAYATTRIBUTE tfDisplayAttr;
		}

		// Token: 0x0200027D RID: 637
		internal struct TF_LANGUAGEPROFILE
		{
			// Token: 0x04001788 RID: 6024
			internal Guid clsid;

			// Token: 0x04001789 RID: 6025
			internal short langid;

			// Token: 0x0400178A RID: 6026
			internal Guid catid;

			// Token: 0x0400178B RID: 6027
			[MarshalAs(UnmanagedType.Bool)]
			internal bool fActive;

			// Token: 0x0400178C RID: 6028
			internal Guid guidProfile;
		}

		// Token: 0x0200027E RID: 638
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("8f1b8ad8-0b6b-4874-90c5-bd76011e8f7c")]
		[ComImport]
		internal interface ITfMessagePump
		{
			// Token: 0x060013A6 RID: 5030
			void PeekMessageA(ref MSG msg, IntPtr hwnd, int msgFilterMin, int msgFilterMax, int removeMsg, out int result);

			// Token: 0x060013A7 RID: 5031
			void GetMessageA(ref MSG msg, IntPtr hwnd, int msgFilterMin, int msgFilterMax, out int result);

			// Token: 0x060013A8 RID: 5032
			void PeekMessageW(ref MSG msg, IntPtr hwnd, int msgFilterMin, int msgFilterMax, int removeMsg, out int result);

			// Token: 0x060013A9 RID: 5033
			void GetMessageW(ref MSG msg, IntPtr hwnd, int msgFilterMin, int msgFilterMax, out int result);
		}

		// Token: 0x0200027F RID: 639
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("e2449660-9542-11d2-bf46-00105a2799b5")]
		[ComImport]
		public interface ITfProperty
		{
			// Token: 0x060013AA RID: 5034
			void GetType(out Guid type);

			// Token: 0x060013AB RID: 5035
			[PreserveSig]
			int EnumRanges(int editcookie, out UnsafeNativeMethods.IEnumTfRanges ranges, UnsafeNativeMethods.ITfRange targetRange);

			// Token: 0x060013AC RID: 5036
			void GetValue(int editCookie, UnsafeNativeMethods.ITfRange range, out object value);

			// Token: 0x060013AD RID: 5037
			void GetContext(out UnsafeNativeMethods.ITfContext context);

			// Token: 0x060013AE RID: 5038
			void FindRange(int editCookie, UnsafeNativeMethods.ITfRange inRange, out UnsafeNativeMethods.ITfRange outRange, UnsafeNativeMethods.TfAnchor position);

			// Token: 0x060013AF RID: 5039
			void stub_SetValueStore();

			// Token: 0x060013B0 RID: 5040
			void SetValue(int editCookie, UnsafeNativeMethods.ITfRange range, object value);

			// Token: 0x060013B1 RID: 5041
			void Clear(int editCookie, UnsafeNativeMethods.ITfRange range);
		}

		// Token: 0x02000280 RID: 640
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("aa80e7fd-2021-11d2-93e0-0060b067b86e")]
		[ComImport]
		public interface ITfContext
		{
			// Token: 0x060013B2 RID: 5042
			int stub_RequestEditSession();

			// Token: 0x060013B3 RID: 5043
			void InWriteSession(int clientId, [MarshalAs(UnmanagedType.Bool)] out bool inWriteSession);

			// Token: 0x060013B4 RID: 5044
			void stub_GetSelection();

			// Token: 0x060013B5 RID: 5045
			void stub_SetSelection();

			// Token: 0x060013B6 RID: 5046
			void GetStart(int ec, out UnsafeNativeMethods.ITfRange range);

			// Token: 0x060013B7 RID: 5047
			void stub_GetEnd();

			// Token: 0x060013B8 RID: 5048
			void stub_GetActiveView();

			// Token: 0x060013B9 RID: 5049
			void stub_EnumViews();

			// Token: 0x060013BA RID: 5050
			void stub_GetStatus();

			// Token: 0x060013BB RID: 5051
			void GetProperty(ref Guid guid, out UnsafeNativeMethods.ITfProperty property);

			// Token: 0x060013BC RID: 5052
			void stub_GetAppProperty();

			// Token: 0x060013BD RID: 5053
			void stub_TrackProperties();

			// Token: 0x060013BE RID: 5054
			void stub_EnumProperties();

			// Token: 0x060013BF RID: 5055
			void stub_GetDocumentMgr();

			// Token: 0x060013C0 RID: 5056
			void stub_CreateRangeBackup();
		}

		// Token: 0x02000281 RID: 641
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("aa80e7f4-2021-11d2-93e0-0060b067b86e")]
		[ComImport]
		public interface ITfDocumentMgr
		{
			// Token: 0x060013C1 RID: 5057
			void CreateContext(int clientId, UnsafeNativeMethods.CreateContextFlags flags, [MarshalAs(UnmanagedType.Interface)] object obj, out UnsafeNativeMethods.ITfContext context, out int editCookie);

			// Token: 0x060013C2 RID: 5058
			void Push(UnsafeNativeMethods.ITfContext context);

			// Token: 0x060013C3 RID: 5059
			void Pop(UnsafeNativeMethods.PopFlags flags);

			// Token: 0x060013C4 RID: 5060
			void GetTop(out UnsafeNativeMethods.ITfContext context);

			// Token: 0x060013C5 RID: 5061
			void GetBase(out UnsafeNativeMethods.ITfContext context);

			// Token: 0x060013C6 RID: 5062
			void EnumContexts([MarshalAs(UnmanagedType.Interface)] out object enumContexts);
		}

		// Token: 0x02000282 RID: 642
		[Guid("aa80e808-2021-11d2-93e0-0060b067b86e")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IEnumTfDocumentMgrs
		{
		}

		// Token: 0x02000283 RID: 643
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("101d6610-0990-11d3-8df0-00105a2799b5")]
		[ComImport]
		public interface ITfFunctionProvider
		{
			// Token: 0x060013C7 RID: 5063
			void GetType(out Guid guid);

			// Token: 0x060013C8 RID: 5064
			void GetDescription([MarshalAs(UnmanagedType.BStr)] out string desc);

			// Token: 0x060013C9 RID: 5065
			[PreserveSig]
			int GetFunction(ref Guid guid, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object obj);
		}

		// Token: 0x02000284 RID: 644
		[Guid("db593490-098f-11d3-8df0-00105a2799b5")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfFunction
		{
			// Token: 0x060013CA RID: 5066
			void GetDisplayName([MarshalAs(UnmanagedType.BStr)] out string funcName);
		}

		// Token: 0x02000285 RID: 645
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("581f317e-fd9d-443f-b972-ed00467c5d40")]
		[ComImport]
		public interface ITfCandidateString
		{
			// Token: 0x060013CB RID: 5067
			void GetString([MarshalAs(UnmanagedType.BStr)] out string funcName);

			// Token: 0x060013CC RID: 5068
			void GetIndex(out int nIndex);
		}

		// Token: 0x02000286 RID: 646
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("a3ad50fb-9bdb-49e3-a843-6c76520fbf5d")]
		[ComImport]
		public interface ITfCandidateList
		{
			// Token: 0x060013CD RID: 5069
			void EnumCandidates(out object enumCand);

			// Token: 0x060013CE RID: 5070
			void GetCandidate(int nIndex, out UnsafeNativeMethods.ITfCandidateString candstring);

			// Token: 0x060013CF RID: 5071
			void GetCandidateNum(out int nCount);

			// Token: 0x060013D0 RID: 5072
			void SetResult(int nIndex, UnsafeNativeMethods.TfCandidateResult result);
		}

		// Token: 0x02000287 RID: 647
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("4cea93c0-0a58-11d3-8df0-00105a2799b5")]
		[ComImport]
		public interface ITfFnReconversion
		{
			// Token: 0x060013D1 RID: 5073
			void GetDisplayName([MarshalAs(UnmanagedType.BStr)] out string funcName);

			// Token: 0x060013D2 RID: 5074
			[PreserveSig]
			int QueryRange(UnsafeNativeMethods.ITfRange range, out UnsafeNativeMethods.ITfRange newRange, [MarshalAs(UnmanagedType.Bool)] out bool isConvertable);

			// Token: 0x060013D3 RID: 5075
			[PreserveSig]
			int GetReconversion(UnsafeNativeMethods.ITfRange range, out UnsafeNativeMethods.ITfCandidateList candList);

			// Token: 0x060013D4 RID: 5076
			[PreserveSig]
			int Reconvert(UnsafeNativeMethods.ITfRange range);
		}

		// Token: 0x02000288 RID: 648
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("88f567c6-1757-49f8-a1b2-89234c1eeff9")]
		[ComImport]
		public interface ITfFnConfigure
		{
			// Token: 0x060013D5 RID: 5077
			void GetDisplayName([MarshalAs(UnmanagedType.BStr)] out string funcName);

			// Token: 0x060013D6 RID: 5078
			[PreserveSig]
			int Show(IntPtr hwndParent, short langid, ref Guid guidProfile);
		}

		// Token: 0x02000289 RID: 649
		[Guid("bb95808a-6d8f-4bca-8400-5390b586aedf")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfFnConfigureRegisterWord
		{
			// Token: 0x060013D7 RID: 5079
			void GetDisplayName([MarshalAs(UnmanagedType.BStr)] out string funcName);

			// Token: 0x060013D8 RID: 5080
			[PreserveSig]
			int Show(IntPtr hwndParent, short langid, ref Guid guidProfile, [MarshalAs(UnmanagedType.BStr)] string bstrRegistered);
		}

		// Token: 0x0200028A RID: 650
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("e4b24db0-0990-11d3-8df0-00105a2799b5")]
		[ComImport]
		public interface IEnumTfFunctionProviders
		{
		}

		// Token: 0x0200028B RID: 651
		[Guid("bb08f7a9-607a-4384-8623-056892b64371")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfCompartment
		{
			// Token: 0x060013D9 RID: 5081
			[PreserveSig]
			int SetValue(int tid, ref object varValue);

			// Token: 0x060013DA RID: 5082
			void GetValue(out object varValue);
		}

		// Token: 0x0200028C RID: 652
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("743abd5f-f26d-48df-8cc5-238492419b64")]
		[ComImport]
		public interface ITfCompartmentEventSink
		{
			// Token: 0x060013DB RID: 5083
			void OnChange(ref Guid rguid);
		}

		// Token: 0x0200028D RID: 653
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("7dcf57ac-18ad-438b-824d-979bffb74b7c")]
		[ComImport]
		public interface ITfCompartmentMgr
		{
			// Token: 0x060013DC RID: 5084
			void GetCompartment(ref Guid guid, out UnsafeNativeMethods.ITfCompartment comp);

			// Token: 0x060013DD RID: 5085
			void ClearCompartment(int tid, Guid guid);

			// Token: 0x060013DE RID: 5086
			void EnumCompartments(out object enumGuid);
		}

		// Token: 0x0200028E RID: 654
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("aa80e801-2021-11d2-93e0-0060b067b86e")]
		[ComImport]
		internal interface ITfThreadMgr
		{
			// Token: 0x060013DF RID: 5087
			void Activate(out int clientId);

			// Token: 0x060013E0 RID: 5088
			void Deactivate();

			// Token: 0x060013E1 RID: 5089
			void CreateDocumentMgr(out UnsafeNativeMethods.ITfDocumentMgr docMgr);

			// Token: 0x060013E2 RID: 5090
			void EnumDocumentMgrs(out UnsafeNativeMethods.IEnumTfDocumentMgrs enumDocMgrs);

			// Token: 0x060013E3 RID: 5091
			void GetFocus(out UnsafeNativeMethods.ITfDocumentMgr docMgr);

			// Token: 0x060013E4 RID: 5092
			void SetFocus(UnsafeNativeMethods.ITfDocumentMgr docMgr);

			// Token: 0x060013E5 RID: 5093
			void AssociateFocus(IntPtr hwnd, UnsafeNativeMethods.ITfDocumentMgr newDocMgr, out UnsafeNativeMethods.ITfDocumentMgr prevDocMgr);

			// Token: 0x060013E6 RID: 5094
			void IsThreadFocus([MarshalAs(UnmanagedType.Bool)] out bool isFocus);

			// Token: 0x060013E7 RID: 5095
			[PreserveSig]
			int GetFunctionProvider(ref Guid classId, out UnsafeNativeMethods.ITfFunctionProvider funcProvider);

			// Token: 0x060013E8 RID: 5096
			void EnumFunctionProviders(out UnsafeNativeMethods.IEnumTfFunctionProviders enumProviders);

			// Token: 0x060013E9 RID: 5097
			void GetGlobalCompartment(out UnsafeNativeMethods.ITfCompartmentMgr compartmentMgr);
		}

		// Token: 0x0200028F RID: 655
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("28888fe3-c2a0-483a-a3ea-8cb1ce51ff3d")]
		[ComImport]
		public interface ITextStoreACP
		{
			// Token: 0x060013EA RID: 5098
			void AdviseSink(ref Guid riid, [MarshalAs(UnmanagedType.Interface)] object obj, UnsafeNativeMethods.AdviseFlags flags);

			// Token: 0x060013EB RID: 5099
			void UnadviseSink([MarshalAs(UnmanagedType.Interface)] object obj);

			// Token: 0x060013EC RID: 5100
			void RequestLock(UnsafeNativeMethods.LockFlags flags, out int hrSession);

			// Token: 0x060013ED RID: 5101
			void GetStatus(out UnsafeNativeMethods.TS_STATUS status);

			// Token: 0x060013EE RID: 5102
			void QueryInsert(int start, int end, int cch, out int startResult, out int endResult);

			// Token: 0x060013EF RID: 5103
			void GetSelection(int index, int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] UnsafeNativeMethods.TS_SELECTION_ACP[] selection, out int fetched);

			// Token: 0x060013F0 RID: 5104
			void SetSelection(int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [In] UnsafeNativeMethods.TS_SELECTION_ACP[] selection);

			// Token: 0x060013F1 RID: 5105
			void GetText(int start, int end, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [Out] char[] text, int cchReq, out int charsCopied, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 6)] [Out] UnsafeNativeMethods.TS_RUNINFO[] runInfo, int cRunInfoReq, out int cRunInfoRcv, out int nextCp);

			// Token: 0x060013F2 RID: 5106
			void SetText(UnsafeNativeMethods.SetTextFlags flags, int start, int end, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] [In] char[] text, int cch, out UnsafeNativeMethods.TS_TEXTCHANGE change);

			// Token: 0x060013F3 RID: 5107
			void GetFormattedText(int start, int end, [MarshalAs(UnmanagedType.Interface)] out object obj);

			// Token: 0x060013F4 RID: 5108
			void GetEmbedded(int position, ref Guid guidService, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object obj);

			// Token: 0x060013F5 RID: 5109
			void QueryInsertEmbedded(ref Guid guidService, int formatEtc, [MarshalAs(UnmanagedType.Bool)] out bool insertable);

			// Token: 0x060013F6 RID: 5110
			void InsertEmbedded(UnsafeNativeMethods.InsertEmbeddedFlags flags, int start, int end, [MarshalAs(UnmanagedType.Interface)] object obj, out UnsafeNativeMethods.TS_TEXTCHANGE change);

			// Token: 0x060013F7 RID: 5111
			void InsertTextAtSelection(UnsafeNativeMethods.InsertAtSelectionFlags flags, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] char[] text, int cch, out int start, out int end, out UnsafeNativeMethods.TS_TEXTCHANGE change);

			// Token: 0x060013F8 RID: 5112
			void InsertEmbeddedAtSelection(UnsafeNativeMethods.InsertAtSelectionFlags flags, [MarshalAs(UnmanagedType.Interface)] object obj, out int start, out int end, out UnsafeNativeMethods.TS_TEXTCHANGE change);

			// Token: 0x060013F9 RID: 5113
			[PreserveSig]
			int RequestSupportedAttrs(UnsafeNativeMethods.AttributeFlags flags, int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] Guid[] filterAttributes);

			// Token: 0x060013FA RID: 5114
			[PreserveSig]
			int RequestAttrsAtPosition(int position, int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] Guid[] filterAttributes, UnsafeNativeMethods.AttributeFlags flags);

			// Token: 0x060013FB RID: 5115
			void RequestAttrsTransitioningAtPosition(int position, int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] Guid[] filterAttributes, UnsafeNativeMethods.AttributeFlags flags);

			// Token: 0x060013FC RID: 5116
			void FindNextAttrTransition(int start, int halt, int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] Guid[] filterAttributes, UnsafeNativeMethods.AttributeFlags flags, out int acpNext, [MarshalAs(UnmanagedType.Bool)] out bool found, out int foundOffset);

			// Token: 0x060013FD RID: 5117
			void RetrieveRequestedAttrs(int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] UnsafeNativeMethods.TS_ATTRVAL[] attributeVals, out int countFetched);

			// Token: 0x060013FE RID: 5118
			void GetEnd(out int end);

			// Token: 0x060013FF RID: 5119
			void GetActiveView(out int viewCookie);

			// Token: 0x06001400 RID: 5120
			void GetACPFromPoint(int viewCookie, ref UnsafeNativeMethods.POINT point, UnsafeNativeMethods.GetPositionFromPointFlags flags, out int position);

			// Token: 0x06001401 RID: 5121
			void GetTextExt(int viewCookie, int start, int end, out UnsafeNativeMethods.RECT rect, [MarshalAs(UnmanagedType.Bool)] out bool clipped);

			// Token: 0x06001402 RID: 5122
			void GetScreenExt(int viewCookie, out UnsafeNativeMethods.RECT rect);

			// Token: 0x06001403 RID: 5123
			void GetWnd(int viewCookie, out IntPtr hwnd);
		}

		// Token: 0x02000290 RID: 656
		[Guid("22d44c94-a419-4542-a272-ae26093ececf")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITextStoreACPSink
		{
			// Token: 0x06001404 RID: 5124
			void OnTextChange(UnsafeNativeMethods.OnTextChangeFlags flags, ref UnsafeNativeMethods.TS_TEXTCHANGE change);

			// Token: 0x06001405 RID: 5125
			void OnSelectionChange();

			// Token: 0x06001406 RID: 5126
			void OnLayoutChange(UnsafeNativeMethods.TsLayoutCode lcode, int viewCookie);

			// Token: 0x06001407 RID: 5127
			void OnStatusChange(UnsafeNativeMethods.DynamicStatusFlags flags);

			// Token: 0x06001408 RID: 5128
			void OnAttrsChange(int start, int end, int count, Guid[] attributes);

			// Token: 0x06001409 RID: 5129
			[PreserveSig]
			int OnLockGranted(UnsafeNativeMethods.LockFlags flags);

			// Token: 0x0600140A RID: 5130
			void OnStartEditTransaction();

			// Token: 0x0600140B RID: 5131
			void OnEndEditTransaction();
		}

		// Token: 0x02000291 RID: 657
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("c0f1db0c-3a20-405c-a303-96b6010a885f")]
		[ComImport]
		public interface ITfThreadFocusSink
		{
			// Token: 0x0600140C RID: 5132
			void OnSetThreadFocus();

			// Token: 0x0600140D RID: 5133
			void OnKillThreadFocus();
		}

		// Token: 0x02000292 RID: 658
		[Guid("4ea48a35-60ae-446f-8fd6-e6a8d82459f7")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfSource
		{
			// Token: 0x0600140E RID: 5134
			void AdviseSink(ref Guid riid, [MarshalAs(UnmanagedType.Interface)] object obj, out int cookie);

			// Token: 0x0600140F RID: 5135
			void UnadviseSink(int cookie);
		}

		// Token: 0x02000293 RID: 659
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("aa80e7f0-2021-11d2-93e0-0060b067b86e")]
		[ComImport]
		public interface ITfKeystrokeMgr
		{
			// Token: 0x06001410 RID: 5136
			void AdviseKeyEventSink(int clientId, [MarshalAs(UnmanagedType.Interface)] object obj, [MarshalAs(UnmanagedType.Bool)] bool fForeground);

			// Token: 0x06001411 RID: 5137
			void UnadviseKeyEventSink(int clientId);

			// Token: 0x06001412 RID: 5138
			void GetForeground(out Guid clsid);

			// Token: 0x06001413 RID: 5139
			void TestKeyDown(int wParam, int lParam, [MarshalAs(UnmanagedType.Bool)] out bool eaten);

			// Token: 0x06001414 RID: 5140
			void TestKeyUp(int wParam, int lParam, [MarshalAs(UnmanagedType.Bool)] out bool eaten);

			// Token: 0x06001415 RID: 5141
			void KeyDown(int wParam, int lParam, [MarshalAs(UnmanagedType.Bool)] out bool eaten);

			// Token: 0x06001416 RID: 5142
			void KeyUp(int wParam, int lParam, [MarshalAs(UnmanagedType.Bool)] out bool eaten);

			// Token: 0x06001417 RID: 5143
			void GetPreservedKey(UnsafeNativeMethods.ITfContext context, ref UnsafeNativeMethods.TF_PRESERVEDKEY key, out Guid guid);

			// Token: 0x06001418 RID: 5144
			void IsPreservedKey(ref Guid guid, ref UnsafeNativeMethods.TF_PRESERVEDKEY key, [MarshalAs(UnmanagedType.Bool)] out bool registered);

			// Token: 0x06001419 RID: 5145
			void PreserveKey(int clientId, ref Guid guid, ref UnsafeNativeMethods.TF_PRESERVEDKEY key, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] [In] char[] desc, int descCount);

			// Token: 0x0600141A RID: 5146
			void UnpreserveKey(ref Guid guid, ref UnsafeNativeMethods.TF_PRESERVEDKEY key);

			// Token: 0x0600141B RID: 5147
			void SetPreservedKeyDescription(ref Guid guid, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] char[] desc, int descCount);

			// Token: 0x0600141C RID: 5148
			void GetPreservedKeyDescription(ref Guid guid, [MarshalAs(UnmanagedType.BStr)] out string desc);

			// Token: 0x0600141D RID: 5149
			void SimulatePreservedKey(UnsafeNativeMethods.ITfContext context, ref Guid guid, [MarshalAs(UnmanagedType.Bool)] out bool eaten);
		}

		// Token: 0x02000294 RID: 660
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("aa80e7ff-2021-11d2-93e0-0060b067b86e")]
		[ComImport]
		public interface ITfRange
		{
			// Token: 0x0600141E RID: 5150
			void GetText(int ec, int flags, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [Out] char[] text, int countMax, out int count);

			// Token: 0x0600141F RID: 5151
			void SetText(int ec, int flags, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [In] char[] text, int count);

			// Token: 0x06001420 RID: 5152
			void GetFormattedText(int ec, [MarshalAs(UnmanagedType.Interface)] out object data);

			// Token: 0x06001421 RID: 5153
			void GetEmbedded(int ec, ref Guid guidService, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object obj);

			// Token: 0x06001422 RID: 5154
			void InsertEmbedded(int ec, int flags, [MarshalAs(UnmanagedType.Interface)] object data);

			// Token: 0x06001423 RID: 5155
			void ShiftStart(int ec, int count, out int result, int ZeroForNow);

			// Token: 0x06001424 RID: 5156
			void ShiftEnd(int ec, int count, out int result, int ZeroForNow);

			// Token: 0x06001425 RID: 5157
			void ShiftStartToRange(int ec, UnsafeNativeMethods.ITfRange range, UnsafeNativeMethods.TfAnchor position);

			// Token: 0x06001426 RID: 5158
			void ShiftEndToRange(int ec, UnsafeNativeMethods.ITfRange range, UnsafeNativeMethods.TfAnchor position);

			// Token: 0x06001427 RID: 5159
			void ShiftStartRegion(int ec, UnsafeNativeMethods.TfShiftDir dir, [MarshalAs(UnmanagedType.Bool)] out bool noRegion);

			// Token: 0x06001428 RID: 5160
			void ShiftEndRegion(int ec, UnsafeNativeMethods.TfShiftDir dir, [MarshalAs(UnmanagedType.Bool)] out bool noRegion);

			// Token: 0x06001429 RID: 5161
			void IsEmpty(int ec, [MarshalAs(UnmanagedType.Bool)] out bool empty);

			// Token: 0x0600142A RID: 5162
			void Collapse(int ec, UnsafeNativeMethods.TfAnchor position);

			// Token: 0x0600142B RID: 5163
			void IsEqualStart(int ec, UnsafeNativeMethods.ITfRange with, UnsafeNativeMethods.TfAnchor position, [MarshalAs(UnmanagedType.Bool)] out bool equal);

			// Token: 0x0600142C RID: 5164
			void IsEqualEnd(int ec, UnsafeNativeMethods.ITfRange with, UnsafeNativeMethods.TfAnchor position, [MarshalAs(UnmanagedType.Bool)] out bool equal);

			// Token: 0x0600142D RID: 5165
			void CompareStart(int ec, UnsafeNativeMethods.ITfRange with, UnsafeNativeMethods.TfAnchor position, out int result);

			// Token: 0x0600142E RID: 5166
			void CompareEnd(int ec, UnsafeNativeMethods.ITfRange with, UnsafeNativeMethods.TfAnchor position, out int result);

			// Token: 0x0600142F RID: 5167
			void AdjustForInsert(int ec, int count, [MarshalAs(UnmanagedType.Bool)] out bool insertOk);

			// Token: 0x06001430 RID: 5168
			void GetGravity(out UnsafeNativeMethods.TfGravity start, out UnsafeNativeMethods.TfGravity end);

			// Token: 0x06001431 RID: 5169
			void SetGravity(int ec, UnsafeNativeMethods.TfGravity start, UnsafeNativeMethods.TfGravity end);

			// Token: 0x06001432 RID: 5170
			void Clone(out UnsafeNativeMethods.ITfRange clone);

			// Token: 0x06001433 RID: 5171
			void GetContext(out UnsafeNativeMethods.ITfContext context);
		}

		// Token: 0x02000295 RID: 661
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("057a6296-029b-4154-b79a-0d461d4ea94c")]
		[ComImport]
		public interface ITfRangeACP
		{
			// Token: 0x06001434 RID: 5172
			void GetText(int ec, int flags, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [Out] char[] text, int countMax, out int count);

			// Token: 0x06001435 RID: 5173
			void SetText(int ec, int flags, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] [In] char[] text, int count);

			// Token: 0x06001436 RID: 5174
			void GetFormattedText(int ec, [MarshalAs(UnmanagedType.Interface)] out object data);

			// Token: 0x06001437 RID: 5175
			void GetEmbedded(int ec, ref Guid guidService, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object obj);

			// Token: 0x06001438 RID: 5176
			void InsertEmbedded(int ec, int flags, [MarshalAs(UnmanagedType.Interface)] object data);

			// Token: 0x06001439 RID: 5177
			void ShiftStart(int ec, int count, out int result, int ZeroForNow);

			// Token: 0x0600143A RID: 5178
			void ShiftEnd(int ec, int count, out int result, int ZeroForNow);

			// Token: 0x0600143B RID: 5179
			void ShiftStartToRange(int ec, UnsafeNativeMethods.ITfRange range, UnsafeNativeMethods.TfAnchor position);

			// Token: 0x0600143C RID: 5180
			void ShiftEndToRange(int ec, UnsafeNativeMethods.ITfRange range, UnsafeNativeMethods.TfAnchor position);

			// Token: 0x0600143D RID: 5181
			void ShiftStartRegion(int ec, UnsafeNativeMethods.TfShiftDir dir, [MarshalAs(UnmanagedType.Bool)] out bool noRegion);

			// Token: 0x0600143E RID: 5182
			void ShiftEndRegion(int ec, UnsafeNativeMethods.TfShiftDir dir, [MarshalAs(UnmanagedType.Bool)] out bool noRegion);

			// Token: 0x0600143F RID: 5183
			void IsEmpty(int ec, [MarshalAs(UnmanagedType.Bool)] out bool empty);

			// Token: 0x06001440 RID: 5184
			void Collapse(int ec, UnsafeNativeMethods.TfAnchor position);

			// Token: 0x06001441 RID: 5185
			void IsEqualStart(int ec, UnsafeNativeMethods.ITfRange with, UnsafeNativeMethods.TfAnchor position, [MarshalAs(UnmanagedType.Bool)] out bool equal);

			// Token: 0x06001442 RID: 5186
			void IsEqualEnd(int ec, UnsafeNativeMethods.ITfRange with, UnsafeNativeMethods.TfAnchor position, [MarshalAs(UnmanagedType.Bool)] out bool equal);

			// Token: 0x06001443 RID: 5187
			void CompareStart(int ec, UnsafeNativeMethods.ITfRange with, UnsafeNativeMethods.TfAnchor position, out int result);

			// Token: 0x06001444 RID: 5188
			void CompareEnd(int ec, UnsafeNativeMethods.ITfRange with, UnsafeNativeMethods.TfAnchor position, out int result);

			// Token: 0x06001445 RID: 5189
			void AdjustForInsert(int ec, int count, [MarshalAs(UnmanagedType.Bool)] out bool insertOk);

			// Token: 0x06001446 RID: 5190
			void GetGravity(out UnsafeNativeMethods.TfGravity start, out UnsafeNativeMethods.TfGravity end);

			// Token: 0x06001447 RID: 5191
			void SetGravity(int ec, UnsafeNativeMethods.TfGravity start, UnsafeNativeMethods.TfGravity end);

			// Token: 0x06001448 RID: 5192
			void Clone(out UnsafeNativeMethods.ITfRange clone);

			// Token: 0x06001449 RID: 5193
			void GetContext(out UnsafeNativeMethods.ITfContext context);

			// Token: 0x0600144A RID: 5194
			void GetExtent(out int start, out int count);

			// Token: 0x0600144B RID: 5195
			void SetExtent(int start, int count);
		}

		// Token: 0x02000296 RID: 662
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("D7540241-F9A1-4364-BEFC-DBCD2C4395B7")]
		[ComImport]
		public interface ITfCompositionView
		{
			// Token: 0x0600144C RID: 5196
			void GetOwnerClsid(out Guid clsid);

			// Token: 0x0600144D RID: 5197
			void GetRange(out UnsafeNativeMethods.ITfRange range);
		}

		// Token: 0x02000297 RID: 663
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("5F20AA40-B57A-4F34-96AB-3576F377CC79")]
		[ComImport]
		public interface ITfContextOwnerCompositionSink
		{
			// Token: 0x0600144E RID: 5198
			void OnStartComposition(UnsafeNativeMethods.ITfCompositionView view, [MarshalAs(UnmanagedType.Bool)] out bool ok);

			// Token: 0x0600144F RID: 5199
			void OnUpdateComposition(UnsafeNativeMethods.ITfCompositionView view, UnsafeNativeMethods.ITfRange rangeNew);

			// Token: 0x06001450 RID: 5200
			void OnEndComposition(UnsafeNativeMethods.ITfCompositionView view);
		}

		// Token: 0x02000298 RID: 664
		[Guid("D40C8AAE-AC92-4FC7-9A11-0EE0E23AA39B")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfContextComposition
		{
			// Token: 0x06001451 RID: 5201
			void StartComposition(int ecWrite, UnsafeNativeMethods.ITfRange range, [MarshalAs(UnmanagedType.Interface)] object sink, [MarshalAs(UnmanagedType.Interface)] out object composition);

			// Token: 0x06001452 RID: 5202
			void EnumCompositions([MarshalAs(UnmanagedType.Interface)] out UnsafeNativeMethods.IEnumITfCompositionView enumView);

			// Token: 0x06001453 RID: 5203
			void FindComposition(int ecRead, UnsafeNativeMethods.ITfRange testRange, [MarshalAs(UnmanagedType.Interface)] out object enumView);

			// Token: 0x06001454 RID: 5204
			void TakeOwnership(int ecWrite, UnsafeNativeMethods.ITfCompositionView view, [MarshalAs(UnmanagedType.Interface)] object sink, [MarshalAs(UnmanagedType.Interface)] out object composition);
		}

		// Token: 0x02000299 RID: 665
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("86462810-593B-4916-9764-19C08E9CE110")]
		[ComImport]
		public interface ITfContextOwnerCompositionServices
		{
			// Token: 0x06001455 RID: 5205
			void StartComposition(int ecWrite, UnsafeNativeMethods.ITfRange range, [MarshalAs(UnmanagedType.Interface)] object sink, [MarshalAs(UnmanagedType.Interface)] out object composition);

			// Token: 0x06001456 RID: 5206
			void EnumCompositions([MarshalAs(UnmanagedType.Interface)] out object enumView);

			// Token: 0x06001457 RID: 5207
			void FindComposition(int ecRead, UnsafeNativeMethods.ITfRange testRange, [MarshalAs(UnmanagedType.Interface)] out object enumView);

			// Token: 0x06001458 RID: 5208
			void TakeOwnership(int ecWrite, UnsafeNativeMethods.ITfCompositionView view, [MarshalAs(UnmanagedType.Interface)] object sink, [MarshalAs(UnmanagedType.Interface)] out object composition);

			// Token: 0x06001459 RID: 5209
			[PreserveSig]
			int TerminateComposition(UnsafeNativeMethods.ITfCompositionView view);
		}

		// Token: 0x0200029A RID: 666
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("5EFD22BA-7838-46CB-88E2-CADB14124F8F")]
		[ComImport]
		internal interface IEnumITfCompositionView
		{
			// Token: 0x0600145A RID: 5210
			void Clone(out UnsafeNativeMethods.IEnumTfRanges ranges);

			// Token: 0x0600145B RID: 5211
			[PreserveSig]
			int Next(int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] UnsafeNativeMethods.ITfCompositionView[] compositionview, out int fetched);

			// Token: 0x0600145C RID: 5212
			void Reset();

			// Token: 0x0600145D RID: 5213
			[PreserveSig]
			int Skip(int count);
		}

		// Token: 0x0200029B RID: 667
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("f99d3f40-8e32-11d2-bf46-00105a2799b5")]
		[ComImport]
		public interface IEnumTfRanges
		{
			// Token: 0x0600145E RID: 5214
			void Clone(out UnsafeNativeMethods.IEnumTfRanges ranges);

			// Token: 0x0600145F RID: 5215
			[PreserveSig]
			int Next(int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] UnsafeNativeMethods.ITfRange[] ranges, out int fetched);

			// Token: 0x06001460 RID: 5216
			void Reset();

			// Token: 0x06001461 RID: 5217
			[PreserveSig]
			int Skip(int count);
		}

		// Token: 0x0200029C RID: 668
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("42d4d099-7c1a-4a89-b836-6c6f22160df0")]
		[ComImport]
		public interface ITfEditRecord
		{
			// Token: 0x06001462 RID: 5218
			void GetSelectionStatus([MarshalAs(UnmanagedType.Bool)] out bool selectionChanged);

			// Token: 0x06001463 RID: 5219
			void GetTextAndPropertyUpdates(int flags, ref IntPtr properties, int count, out UnsafeNativeMethods.IEnumTfRanges ranges);
		}

		// Token: 0x0200029D RID: 669
		[Guid("8127d409-ccd3-4683-967a-b43d5b482bf7")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfTextEditSink
		{
			// Token: 0x06001464 RID: 5220
			void OnEndEdit(UnsafeNativeMethods.ITfContext context, int ecReadOnly, UnsafeNativeMethods.ITfEditRecord editRecord);
		}

		// Token: 0x0200029E RID: 670
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("8c03d21b-95a7-4ba0-ae1b-7fce12a72930")]
		[ComImport]
		public interface IEnumTfRenderingMarkup
		{
			// Token: 0x06001465 RID: 5221
			void Clone(out UnsafeNativeMethods.IEnumTfRenderingMarkup clone);

			// Token: 0x06001466 RID: 5222
			[PreserveSig]
			int Next(int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] UnsafeNativeMethods.TF_RENDERINGMARKUP[] markup, out int fetched);

			// Token: 0x06001467 RID: 5223
			void Reset();

			// Token: 0x06001468 RID: 5224
			[PreserveSig]
			int Skip(int count);
		}

		// Token: 0x0200029F RID: 671
		[Guid("a305b1c0-c776-4523-bda0-7c5a2e0fef10")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfContextRenderingMarkup
		{
			// Token: 0x06001469 RID: 5225
			void GetRenderingMarkup(int editCookie, UnsafeNativeMethods.GetRenderingMarkupFlags flags, UnsafeNativeMethods.ITfRange range, out UnsafeNativeMethods.IEnumTfRenderingMarkup enumMarkup);

			// Token: 0x0600146A RID: 5226
			void FindNextRenderingMarkup(int editCookie, UnsafeNativeMethods.FindRenderingMarkupFlags flags, UnsafeNativeMethods.ITfRange queryRange, UnsafeNativeMethods.TfAnchor queryAnchor, out UnsafeNativeMethods.ITfRange foundRange, out UnsafeNativeMethods.TF_RENDERINGMARKUP foundMarkup);
		}

		// Token: 0x020002A0 RID: 672
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("1F02B6C5-7842-4EE6-8A0B-9A24183A95CA")]
		[ComImport]
		public interface ITfInputProcessorProfiles
		{
			// Token: 0x0600146B RID: 5227
			void stub_Register();

			// Token: 0x0600146C RID: 5228
			void stub_Unregister();

			// Token: 0x0600146D RID: 5229
			void stub_AddLanguageProfile();

			// Token: 0x0600146E RID: 5230
			void stub_RemoveLanguageProfile();

			// Token: 0x0600146F RID: 5231
			void stub_EnumInputProcessorInfo();

			// Token: 0x06001470 RID: 5232
			void stub_GetDefaultLanguageProfile();

			// Token: 0x06001471 RID: 5233
			void stub_SetDefaultLanguageProfile();

			// Token: 0x06001472 RID: 5234
			void ActivateLanguageProfile(ref Guid clsid, short langid, ref Guid guidProfile);

			// Token: 0x06001473 RID: 5235
			[PreserveSig]
			int GetActiveLanguageProfile(ref Guid clsid, out short langid, out Guid profile);

			// Token: 0x06001474 RID: 5236
			void stub_GetLanguageProfileDescription();

			// Token: 0x06001475 RID: 5237
			void GetCurrentLanguage(out short langid);

			// Token: 0x06001476 RID: 5238
			[PreserveSig]
			int ChangeCurrentLanguage(short langid);

			// Token: 0x06001477 RID: 5239
			[PreserveSig]
			int GetLanguageList(out IntPtr langids, out int count);

			// Token: 0x06001478 RID: 5240
			void EnumLanguageProfiles(short langid, out UnsafeNativeMethods.IEnumTfLanguageProfiles enumIPP);

			// Token: 0x06001479 RID: 5241
			void stub_EnableLanguageProfile();

			// Token: 0x0600147A RID: 5242
			void stub_IsEnabledLanguageProfile();

			// Token: 0x0600147B RID: 5243
			void stub_EnableLanguageProfileByDefault();

			// Token: 0x0600147C RID: 5244
			void stub_SubstituteKeyboardLayout();
		}

		// Token: 0x020002A1 RID: 673
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("3d61bf11-ac5f-42c8-a4cb-931bcc28c744")]
		[ComImport]
		internal interface IEnumTfLanguageProfiles
		{
			// Token: 0x0600147D RID: 5245
			void Clone(out UnsafeNativeMethods.IEnumTfLanguageProfiles enumIPP);

			// Token: 0x0600147E RID: 5246
			[PreserveSig]
			int Next(int count, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] UnsafeNativeMethods.TF_LANGUAGEPROFILE[] profiles, out int fetched);

			// Token: 0x0600147F RID: 5247
			void Reset();

			// Token: 0x06001480 RID: 5248
			void Skip(int count);
		}

		// Token: 0x020002A2 RID: 674
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("43c9fe15-f494-4c17-9de2-b8a4ac350aa8")]
		[ComImport]
		public interface ITfLanguageProfileNotifySink
		{
			// Token: 0x06001481 RID: 5249
			void OnLanguageChange(short langid, [MarshalAs(UnmanagedType.Bool)] out bool bAccept);

			// Token: 0x06001482 RID: 5250
			void OnLanguageChanged();
		}

		// Token: 0x020002A3 RID: 675
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("8ded7393-5db1-475c-9e71-a39111b0ff67")]
		[ComImport]
		public interface ITfDisplayAttributeMgr
		{
			// Token: 0x06001483 RID: 5251
			void OnUpdateInfo();

			// Token: 0x06001484 RID: 5252
			void stub_EnumDisplayAttributeInfo();

			// Token: 0x06001485 RID: 5253
			void GetDisplayAttributeInfo(ref Guid guid, out UnsafeNativeMethods.ITfDisplayAttributeInfo info, out Guid clsid);
		}

		// Token: 0x020002A4 RID: 676
		[Guid("70528852-2f26-4aea-8c96-215150578932")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfDisplayAttributeInfo
		{
			// Token: 0x06001486 RID: 5254
			void stub_GetGUID();

			// Token: 0x06001487 RID: 5255
			void stub_GetDescription();

			// Token: 0x06001488 RID: 5256
			void GetAttributeInfo(out UnsafeNativeMethods.TF_DISPLAYATTRIBUTE attr);

			// Token: 0x06001489 RID: 5257
			void stub_SetAttributeInfo();

			// Token: 0x0600148A RID: 5258
			void stub_Reset();
		}

		// Token: 0x020002A5 RID: 677
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("c3acefb5-f69d-4905-938f-fcadcf4be830")]
		[ComImport]
		public interface ITfCategoryMgr
		{
			// Token: 0x0600148B RID: 5259
			void stub_RegisterCategory();

			// Token: 0x0600148C RID: 5260
			void stub_UnregisterCategory();

			// Token: 0x0600148D RID: 5261
			void stub_EnumCategoriesInItem();

			// Token: 0x0600148E RID: 5262
			void stub_EnumItemsInCategory();

			// Token: 0x0600148F RID: 5263
			void stub_FindClosestCategory();

			// Token: 0x06001490 RID: 5264
			void stub_RegisterGUIDDescription();

			// Token: 0x06001491 RID: 5265
			void stub_UnregisterGUIDDescription();

			// Token: 0x06001492 RID: 5266
			void stub_GetGUIDDescription();

			// Token: 0x06001493 RID: 5267
			void stub_RegisterGUIDDWORD();

			// Token: 0x06001494 RID: 5268
			void stub_UnregisterGUIDDWORD();

			// Token: 0x06001495 RID: 5269
			void stub_GetGUIDDWORD();

			// Token: 0x06001496 RID: 5270
			void stub_RegisterGUID();

			// Token: 0x06001497 RID: 5271
			[PreserveSig]
			int GetGUID(int guidatom, out Guid guid);

			// Token: 0x06001498 RID: 5272
			void stub_IsEqualTfGuidAtom();
		}

		// Token: 0x020002A6 RID: 678
		[Guid("aa80e80c-2021-11d2-93e0-0060b067b86e")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfContextOwner
		{
			// Token: 0x06001499 RID: 5273
			void GetACPFromPoint(ref UnsafeNativeMethods.POINT point, UnsafeNativeMethods.GetPositionFromPointFlags flags, out int position);

			// Token: 0x0600149A RID: 5274
			void GetTextExt(int start, int end, out UnsafeNativeMethods.RECT rect, [MarshalAs(UnmanagedType.Bool)] out bool clipped);

			// Token: 0x0600149B RID: 5275
			void GetScreenExt(out UnsafeNativeMethods.RECT rect);

			// Token: 0x0600149C RID: 5276
			void GetStatus(out UnsafeNativeMethods.TS_STATUS status);

			// Token: 0x0600149D RID: 5277
			void GetWnd(out IntPtr hwnd);

			// Token: 0x0600149E RID: 5278
			void GetValue(ref Guid guidAttribute, out object varValue);
		}

		// Token: 0x020002A7 RID: 679
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("b23eb630-3e1c-11d3-a745-0050040ab407")]
		[ComImport]
		public interface ITfContextOwnerServices
		{
			// Token: 0x0600149F RID: 5279
			void stub_OnLayoutChange();

			// Token: 0x060014A0 RID: 5280
			void stub_OnStatusChange();

			// Token: 0x060014A1 RID: 5281
			void stub_OnAttributeChange();

			// Token: 0x060014A2 RID: 5282
			void stub_Serialize();

			// Token: 0x060014A3 RID: 5283
			void stub_Unserialize();

			// Token: 0x060014A4 RID: 5284
			void stub_ForceLoadProperty();

			// Token: 0x060014A5 RID: 5285
			void CreateRange(int acpStart, int acpEnd, out UnsafeNativeMethods.ITfRangeACP range);
		}

		// Token: 0x020002A8 RID: 680
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("a615096f-1c57-4813-8a15-55ee6e5a839c")]
		[ComImport]
		public interface ITfTransitoryExtensionSink
		{
			// Token: 0x060014A6 RID: 5286
			void OnTransitoryExtensionUpdated(UnsafeNativeMethods.ITfContext context, int ecReadOnly, UnsafeNativeMethods.ITfRange rangeResult, UnsafeNativeMethods.ITfRange rangeComposition, [MarshalAs(UnmanagedType.Bool)] out bool fDeleteResultRange);
		}

		// Token: 0x020002A9 RID: 681
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("fde1eaee-6924-4cdf-91e7-da38cff5559d")]
		[ComImport]
		public interface ITfInputScope
		{
			// Token: 0x060014A7 RID: 5287
			void GetInputScopes(out IntPtr ppinputscopes, out int count);

			// Token: 0x060014A8 RID: 5288
			[PreserveSig]
			int GetPhrase(out IntPtr ppbstrPhrases, out int count);

			// Token: 0x060014A9 RID: 5289
			[PreserveSig]
			int GetRegularExpression([MarshalAs(UnmanagedType.BStr)] out string desc);

			// Token: 0x060014AA RID: 5290
			[PreserveSig]
			int GetSRGC([MarshalAs(UnmanagedType.BStr)] out string desc);

			// Token: 0x060014AB RID: 5291
			[PreserveSig]
			int GetXML([MarshalAs(UnmanagedType.BStr)] out string desc);
		}

		// Token: 0x020002AA RID: 682
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("3bdd78e2-c16e-47fd-b883-ce6facc1a208")]
		[ComImport]
		public interface ITfMouseTrackerACP
		{
			// Token: 0x060014AC RID: 5292
			[PreserveSig]
			int AdviceMouseSink(UnsafeNativeMethods.ITfRangeACP range, UnsafeNativeMethods.ITfMouseSink sink, out int dwCookie);

			// Token: 0x060014AD RID: 5293
			[PreserveSig]
			int UnadviceMouseSink(int dwCookie);
		}

		// Token: 0x020002AB RID: 683
		[Guid("a1adaaa2-3a24-449d-ac96-5183e7f5c217")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ITfMouseSink
		{
			// Token: 0x060014AE RID: 5294
			[PreserveSig]
			int OnMouseEvent(int edge, int quadrant, int btnStatus, [MarshalAs(UnmanagedType.Bool)] out bool eaten);
		}

		// Token: 0x020002AC RID: 684
		internal class WIC
		{
			// Token: 0x060014AF RID: 5295
			[DllImport("WindowsCodecs.dll", EntryPoint = "WICCreateImagingFactory_Proxy")]
			internal static extern int CreateImagingFactory(uint SDKVersion, out IntPtr ppICodecFactory);

			// Token: 0x060014B0 RID: 5296
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateStream_Proxy")]
			internal static extern int CreateStream(IntPtr pICodecFactory, out IntPtr ppIStream);

			// Token: 0x060014B1 RID: 5297
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICStream_InitializeFromMemory_Proxy")]
			internal static extern int InitializeStreamFromMemory(IntPtr pIWICStream, IntPtr pbBuffer, uint cbSize);

			// Token: 0x060014B2 RID: 5298
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateDecoderFromStream_Proxy")]
			internal static extern int CreateDecoderFromStream(IntPtr pICodecFactory, IntPtr pIStream, ref Guid guidVendor, uint metadataFlags, out IntPtr ppIDecode);

			// Token: 0x060014B3 RID: 5299
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapDecoder_GetFrame_Proxy")]
			internal static extern int GetFrame(IntPtr THIS_PTR, uint index, out IntPtr ppIFrameDecode);

			// Token: 0x060014B4 RID: 5300
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateFormatConverter_Proxy")]
			internal static extern int CreateFormatConverter(IntPtr pICodecFactory, out IntPtr ppFormatConverter);

			// Token: 0x060014B5 RID: 5301
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICFormatConverter_Initialize_Proxy")]
			internal static extern int InitializeFormatConverter(IntPtr THIS_PTR, IntPtr source, ref Guid dstFormat, int dither, IntPtr bitmapPalette, double alphaThreshold, UnsafeNativeMethods.WIC.WICPaletteType paletteTranslate);

			// Token: 0x060014B6 RID: 5302
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICImagingFactory_CreateBitmapFlipRotator_Proxy")]
			internal static extern int CreateBitmapFlipRotator(IntPtr pICodecFactory, out IntPtr ppBitmapFlipRotator);

			// Token: 0x060014B7 RID: 5303
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapFlipRotator_Initialize_Proxy")]
			internal static extern int InitializeBitmapFlipRotator(IntPtr THIS_PTR, IntPtr source, UnsafeNativeMethods.WIC.WICBitmapTransformOptions options);

			// Token: 0x060014B8 RID: 5304
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapSource_GetSize_Proxy")]
			internal static extern int GetBitmapSize(IntPtr THIS_PTR, out int puiWidth, out int puiHeight);

			// Token: 0x060014B9 RID: 5305
			[DllImport("WindowsCodecs.dll", EntryPoint = "IWICBitmapSource_CopyPixels_Proxy")]
			internal static extern int CopyPixels(IntPtr THIS_PTR, ref Int32Rect prc, int cbStride, int cbBufferSize, IntPtr pvPixels);

			// Token: 0x0400178D RID: 6029
			internal const int WINCODEC_SDK_VERSION = 566;

			// Token: 0x0400178E RID: 6030
			internal static readonly Guid WICPixelFormat32bppPBGRA = new Guid(1876804388, 19971, 19454, 177, 133, 61, 119, 118, 141, 201, 16);

			// Token: 0x02000335 RID: 821
			internal enum WICBitmapTransformOptions
			{
				// Token: 0x04001A80 RID: 6784
				WICBitmapTransformRotate0,
				// Token: 0x04001A81 RID: 6785
				WICBitmapTransformRotate90,
				// Token: 0x04001A82 RID: 6786
				WICBitmapTransformRotate180,
				// Token: 0x04001A83 RID: 6787
				WICBitmapTransformRotate270,
				// Token: 0x04001A84 RID: 6788
				WICBitmapTransformFlipHorizontal = 8,
				// Token: 0x04001A85 RID: 6789
				WICBitmapTransformFlipVertical = 16
			}

			// Token: 0x02000336 RID: 822
			internal enum WICPaletteType
			{
				// Token: 0x04001A87 RID: 6791
				WICPaletteTypeCustom,
				// Token: 0x04001A88 RID: 6792
				WICPaletteTypeOptimal,
				// Token: 0x04001A89 RID: 6793
				WICPaletteTypeFixedBW,
				// Token: 0x04001A8A RID: 6794
				WICPaletteTypeFixedHalftone8,
				// Token: 0x04001A8B RID: 6795
				WICPaletteTypeFixedHalftone27,
				// Token: 0x04001A8C RID: 6796
				WICPaletteTypeFixedHalftone64,
				// Token: 0x04001A8D RID: 6797
				WICPaletteTypeFixedHalftone125,
				// Token: 0x04001A8E RID: 6798
				WICPaletteTypeFixedHalftone216,
				// Token: 0x04001A8F RID: 6799
				WICPaletteTypeFixedWebPalette = 7,
				// Token: 0x04001A90 RID: 6800
				WICPaletteTypeFixedHalftone252,
				// Token: 0x04001A91 RID: 6801
				WICPaletteTypeFixedHalftone256,
				// Token: 0x04001A92 RID: 6802
				WICPaletteTypeFixedGray4,
				// Token: 0x04001A93 RID: 6803
				WICPaletteTypeFixedGray16,
				// Token: 0x04001A94 RID: 6804
				WICPaletteTypeFixedGray256
			}
		}

		// Token: 0x020002AD RID: 685
		internal class HRESULT
		{
			// Token: 0x060014BC RID: 5308 RVA: 0x0005F84E File Offset: 0x0005DE4E
			public static void Check(int hr)
			{
				if (hr >= 0)
				{
					return;
				}
				Marshal.ThrowExceptionForHR(hr, (IntPtr)(-1));
			}
		}
	}
}
