using System;

namespace System.Windows.Interop
{
	// Token: 0x0200059C RID: 1436
	// (Invoke) Token: 0x0600393C RID: 14652
	public delegate IntPtr HwndSourceHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled);
}
