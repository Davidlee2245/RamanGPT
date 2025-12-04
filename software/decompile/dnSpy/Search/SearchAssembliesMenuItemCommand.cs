using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x02000214 RID: 532
	[ExportMenuItem(OwnerGuid = "BC6AE088-F941-4F4B-B976-42A09866C94A", Header = "res:SearchAssembliesCommand", InputGestureText = "res:ShortCutKeyCtrlShiftK", Icon = "img:dnSpy.Images,Search", Group = "1000,240D24B1-1A37-41B8-8A9A-94CD72C08145", Order = 10.0)]
	internal sealed class SearchAssembliesMenuItemCommand : MenuItemCommand
	{
		// Token: 0x060011A5 RID: 4517 RVA: 0x0004E109 File Offset: 0x0004C309
		public SearchAssembliesMenuItemCommand() : base(SearchCommandLoader.SearchRoutedCommand)
		{
		}
	}
}
