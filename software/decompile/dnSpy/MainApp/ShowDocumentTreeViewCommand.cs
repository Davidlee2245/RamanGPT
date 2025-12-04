using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x02000289 RID: 649
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:AssemblyExplorerCommand", InputGestureText = "res:AssemblyExplorerKey", Icon = "img:dnSpy.Images,Assembly", Group = "1000,599D070A-521E-4A1B-80DB-62C9B0AB48FA", Order = 10.0)]
	internal sealed class ShowDocumentTreeViewCommand : MenuItemCommand
	{
		// Token: 0x0600173E RID: 5950 RVA: 0x0005D592 File Offset: 0x0005B792
		private ShowDocumentTreeViewCommand() : base(ShowDocumentTreeViewCommandLoader.ShowDocumentTreeViewRoutedCommand)
		{
		}
	}
}
