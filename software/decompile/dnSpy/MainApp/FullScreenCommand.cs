using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x020002BE RID: 702
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:FullScreenCommand", InputGestureText = "res:FullScreenKey", Icon = "img:dnSpy.Images,AutoSizeOptimize", Group = "0,FCBA133F-F62B-4DB2-BEC9-5AE11C95873B", Order = 20.0)]
	internal sealed class FullScreenCommand : MenuItemCommand
	{
		// Token: 0x06001833 RID: 6195 RVA: 0x000606C4 File Offset: 0x0005E8C4
		[ImportingConstructor]
		public FullScreenCommand(IAppWindow appWindow) : base(MetroWindow.FullScreenCommand)
		{
			this.window = (MetroWindow)appWindow.MainWindow;
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x000606E2 File Offset: 0x0005E8E2
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.window.IsFullScreen;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x000606EF File Offset: 0x0005E8EF
		public void FullScreen()
		{
			this.window.IsFullScreen = !this.window.IsFullScreen;
		}

		// Token: 0x04000924 RID: 2340
		private readonly MetroWindow window;
	}
}
