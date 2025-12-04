using System;
using System.Windows;

namespace dnSpy.Controls
{
	// Token: 0x020006CA RID: 1738
	internal sealed class WindowDpiChangedEventArgs : EventArgs
	{
		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06003491 RID: 13457 RVA: 0x000D294B File Offset: 0x000D0B4B
		public Window Window { get; }

		// Token: 0x06003492 RID: 13458 RVA: 0x000D2953 File Offset: 0x000D0B53
		public WindowDpiChangedEventArgs(Window window)
		{
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			this.Window = window;
		}
	}
}
