using System;
using System.ComponentModel.Composition;
using System.Windows.Data;
using dnSpy.Contracts.ToolBars;

namespace dnSpy.MainApp
{
	// Token: 0x020002BC RID: 700
	[ExportToolBarButton(OwnerGuid = "DCDABF16-B5AF-484F-92FD-E852918BF367", Icon = "img:dnSpy.Images,AutoSizeOptimize", Header = "res:FullScreenToolBarCommand", IsToggleButton = true, Group = "1000000,F32C7B0E-B9A6-4435-9C75-3FE653ED02AC", Order = 0.0)]
	internal sealed class FullScreenToolbarCommand : ToolBarButtonBase, IToolBarToggleButton
	{
		// Token: 0x0600182C RID: 6188 RVA: 0x00060582 File Offset: 0x0005E782
		public Binding GetBinding(IToolBarItemContext context)
		{
			return new Binding("IsFullScreen")
			{
				Source = this.appWindow.MainWindow
			};
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x0006059F File Offset: 0x0005E79F
		public override void Execute(IToolBarItemContext context)
		{
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x000605A1 File Offset: 0x0005E7A1
		public override bool IsVisible(IToolBarItemContext context)
		{
			if (!this.initd)
			{
				this.appWindow.MainWindow.IsFullScreenChanged += delegate(object s, EventArgs e)
				{
					this.appWindow.RefreshToolBar();
				};
				this.initd = true;
			}
			return this.appWindow.MainWindow.IsFullScreen;
		}

		// Token: 0x04000921 RID: 2337
		[Import]
		private AppWindow appWindow;

		// Token: 0x04000922 RID: 2338
		private bool initd;
	}
}
