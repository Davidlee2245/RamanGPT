using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Output
{
	// Token: 0x02000252 RID: 594
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:Window_Output2", InputGestureText = "res:ShortCutKeyAlt2", Icon = "img:dnSpy.Images,Output", Group = "1000,599D070A-521E-4A1B-80DB-62C9B0AB48FA", Order = 20.0)]
	internal sealed class ShowCSharpInteractiveCommand : MenuItemCommand
	{
		// Token: 0x06001622 RID: 5666 RVA: 0x00058BDB File Offset: 0x00056DDB
		private ShowCSharpInteractiveCommand() : base(ShowOutputWindowCommandLoader.ShowOutputWindowRoutedCommand)
		{
		}
	}
}
