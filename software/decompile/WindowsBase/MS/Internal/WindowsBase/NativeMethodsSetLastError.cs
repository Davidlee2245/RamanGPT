using System;
using System.Runtime.InteropServices;
using System.Text;
using MS.Win32;

namespace MS.Internal.WindowsBase
{
	// Token: 0x020000FB RID: 251
	internal static class NativeMethodsSetLastError
	{
		// Token: 0x0600080E RID: 2062
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "EnableWindowWrapper", ExactSpelling = true, SetLastError = true)]
		public static extern bool EnableWindow(HandleRef hWnd, bool enable);

		// Token: 0x0600080F RID: 2063
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetAncestorWrapper")]
		public static extern IntPtr GetAncestor(IntPtr hwnd, int gaFlags);

		// Token: 0x06000810 RID: 2064
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetKeyboardLayoutListWrapper", ExactSpelling = true, SetLastError = true)]
		public static extern int GetKeyboardLayoutList(int size, [MarshalAs(UnmanagedType.LPArray)] [Out] IntPtr[] hkls);

		// Token: 0x06000811 RID: 2065
		[DllImport("PresentationNative_cor3.dll", EntryPoint = "GetParentWrapper", SetLastError = true)]
		public static extern IntPtr GetParent(HandleRef hWnd);

		// Token: 0x06000812 RID: 2066
		[DllImport("PresentationNative_cor3.dll", EntryPoint = "GetWindowWrapper", ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr GetWindow(IntPtr hWnd, int uCmd);

		// Token: 0x06000813 RID: 2067
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowLongWrapper", SetLastError = true)]
		public static extern int GetWindowLong(HandleRef hWnd, int nIndex);

		// Token: 0x06000814 RID: 2068
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowLongWrapper", SetLastError = true)]
		public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

		// Token: 0x06000815 RID: 2069
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowLongWrapper", SetLastError = true)]
		public static extern NativeMethods.WndProc GetWindowLongWndProc(HandleRef hWnd, int nIndex);

		// Token: 0x06000816 RID: 2070
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowLongPtrWrapper", SetLastError = true)]
		public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

		// Token: 0x06000817 RID: 2071
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowLongPtrWrapper", SetLastError = true)]
		public static extern IntPtr GetWindowLongPtr(HandleRef hWnd, int nIndex);

		// Token: 0x06000818 RID: 2072
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowLongPtrWrapper", SetLastError = true)]
		public static extern NativeMethods.WndProc GetWindowLongPtrWndProc(HandleRef hWnd, int nIndex);

		// Token: 0x06000819 RID: 2073
		[DllImport("PresentationNative_cor3.dll", BestFitMapping = false, CharSet = CharSet.Auto, EntryPoint = "GetWindowTextWrapper", SetLastError = true)]
		public static extern int GetWindowText(HandleRef hWnd, [Out] StringBuilder lpString, int nMaxCount);

		// Token: 0x0600081A RID: 2074
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowTextLengthWrapper", SetLastError = true)]
		public static extern int GetWindowTextLength(HandleRef hWnd);

		// Token: 0x0600081B RID: 2075
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "MapWindowPointsWrapper", ExactSpelling = true, SetLastError = true)]
		public static extern int MapWindowPoints(HandleRef hWndFrom, HandleRef hWndTo, [In] [Out] ref NativeMethods.RECT rect, int cPoints);

		// Token: 0x0600081C RID: 2076
		[DllImport("PresentationNative_cor3.dll", EntryPoint = "SetFocusWrapper", SetLastError = true)]
		public static extern IntPtr SetFocus(HandleRef hWnd);

		// Token: 0x0600081D RID: 2077
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowLongWrapper")]
		public static extern int SetWindowLong(HandleRef hWnd, int nIndex, int dwNewLong);

		// Token: 0x0600081E RID: 2078
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowLongWrapper")]
		public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

		// Token: 0x0600081F RID: 2079
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowLongWrapper", SetLastError = true)]
		public static extern int SetWindowLongWndProc(HandleRef hWnd, int nIndex, NativeMethods.WndProc dwNewLong);

		// Token: 0x06000820 RID: 2080
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowLongPtrWrapper")]
		public static extern IntPtr SetWindowLongPtr(HandleRef hWnd, int nIndex, IntPtr dwNewLong);

		// Token: 0x06000821 RID: 2081
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowLongPtrWrapper")]
		public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

		// Token: 0x06000822 RID: 2082
		[DllImport("PresentationNative_cor3.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowLongPtrWrapper", SetLastError = true)]
		public static extern IntPtr SetWindowLongPtrWndProc(HandleRef hWnd, int nIndex, NativeMethods.WndProc dwNewLong);

		// Token: 0x04000D9F RID: 3487
		private const string PresentationNativeDll = "PresentationNative_cor3.dll";
	}
}
