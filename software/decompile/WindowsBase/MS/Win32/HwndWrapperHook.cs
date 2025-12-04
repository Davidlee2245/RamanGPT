using System;
using MS.Internal.WindowsBase;

namespace MS.Win32
{
	// Token: 0x0200000D RID: 13
	// (Invoke) Token: 0x060001A8 RID: 424
	[FriendAccessAllowed]
	internal delegate IntPtr HwndWrapperHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled);
}
