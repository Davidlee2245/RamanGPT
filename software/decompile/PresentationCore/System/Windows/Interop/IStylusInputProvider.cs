using System;
using System.Windows.Input;
using MS.Internal.Interop;

namespace System.Windows.Interop
{
	// Token: 0x02000595 RID: 1429
	internal interface IStylusInputProvider : IInputProvider, IDisposable
	{
		// Token: 0x06003924 RID: 14628
		IntPtr FilterMessage(IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam, ref bool handled);
	}
}
