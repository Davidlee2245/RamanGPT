using System;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Controls;

namespace dnSpy.Controls
{
	// Token: 0x020006BC RID: 1724
	[Export(typeof(IDpiService))]
	internal sealed class DpiService : IDpiService
	{
		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x0600342C RID: 13356 RVA: 0x000D0B40 File Offset: 0x000CED40
		// (set) Token: 0x0600342D RID: 13357 RVA: 0x000D0B48 File Offset: 0x000CED48
		public Size MainWindowDpi { get; private set; }

		// Token: 0x140000E1 RID: 225
		// (add) Token: 0x0600342E RID: 13358 RVA: 0x000D0B54 File Offset: 0x000CED54
		// (remove) Token: 0x0600342F RID: 13359 RVA: 0x000D0B8C File Offset: 0x000CED8C
		public event EventHandler<WindowDpiChangedEventArgs> DpiChanged;

		// Token: 0x06003430 RID: 13360 RVA: 0x000D0BC1 File Offset: 0x000CEDC1
		private DpiService()
		{
			MetroWindow.MetroWindowCreated += this.MetroWindow_MetroWindowCreated;
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x000D0BDA File Offset: 0x000CEDDA
		private void MetroWindow_MetroWindowCreated(object sender, MetroWindowCreatedEventArgs e)
		{
			e.MetroWindow.WindowDpiChanged += this.MetroWindow_WindowDpiChanged;
			e.MetroWindow.Closed += this.MetroWindow_Closed;
			this.UpdateMainWindowDpi(e.MetroWindow);
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x000D0C16 File Offset: 0x000CEE16
		private void UpdateMainWindowDpi(MetroWindow window)
		{
			if (window == Application.Current.MainWindow)
			{
				this.MainWindowDpi = window.WindowDpi;
			}
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x000D0C34 File Offset: 0x000CEE34
		private void MetroWindow_WindowDpiChanged(object sender, EventArgs e)
		{
			MetroWindow window = (MetroWindow)sender;
			this.UpdateMainWindowDpi(window);
			EventHandler<WindowDpiChangedEventArgs> dpiChanged = this.DpiChanged;
			if (dpiChanged == null)
			{
				return;
			}
			dpiChanged(this, new WindowDpiChangedEventArgs(window));
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x000D0C66 File Offset: 0x000CEE66
		private void MetroWindow_Closed(object sender, EventArgs e)
		{
			MetroWindow metroWindow = (MetroWindow)sender;
			metroWindow.WindowDpiChanged -= this.MetroWindow_WindowDpiChanged;
			metroWindow.Closed -= this.MetroWindow_Closed;
		}
	}
}
