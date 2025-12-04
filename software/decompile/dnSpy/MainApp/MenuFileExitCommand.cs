using System;
using System.Windows.Input;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x020002BF RID: 703
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Header = "res:ExitAppCommand", Icon = "img:dnSpy.Images,CloseSolution", InputGestureText = "res:ExitAppKey", Group = "1000000,6EBA065B-5A1E-4DD4-B91A-339F2D2ED66E", Order = 1000000.0)]
	internal sealed class MenuFileExitCommand : MenuItemCommand
	{
		// Token: 0x06001836 RID: 6198 RVA: 0x0006070A File Offset: 0x0005E90A
		public MenuFileExitCommand() : base(ApplicationCommands.Close)
		{
		}
	}
}
