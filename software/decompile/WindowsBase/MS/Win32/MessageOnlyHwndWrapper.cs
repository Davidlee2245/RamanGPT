using System;

namespace MS.Win32
{
	// Token: 0x0200000F RID: 15
	internal class MessageOnlyHwndWrapper : HwndWrapper
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x00025280 File Offset: 0x00023880
		public MessageOnlyHwndWrapper() : base(0, 0, 0, 0, 0, 0, 0, "", NativeMethods.HWND_MESSAGE, null)
		{
		}
	}
}
