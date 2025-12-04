using System;
using System.Windows.Input;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200056C RID: 1388
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Header = "res:OpenCommand", InputGestureText = "res:OpenKey", Icon = "img:dnSpy.Images,OpenFolder", Group = "1000,636D9C45-00A9-461F-8947-E01755929A5B", Order = 0.0)]
	internal sealed class MenuFileOpenCommand : MenuItemCommand
	{
		// Token: 0x06002C4A RID: 11338 RVA: 0x000B48E1 File Offset: 0x000B2AE1
		public MenuFileOpenCommand() : base(ApplicationCommands.Open)
		{
		}
	}
}
