using System;
using System.Windows;

namespace dnSpy.Controls
{
	// Token: 0x020006BB RID: 1723
	internal interface IDpiService
	{
		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06003429 RID: 13353
		Size MainWindowDpi { get; }

		// Token: 0x140000E0 RID: 224
		// (add) Token: 0x0600342A RID: 13354
		// (remove) Token: 0x0600342B RID: 13355
		event EventHandler<WindowDpiChangedEventArgs> DpiChanged;
	}
}
