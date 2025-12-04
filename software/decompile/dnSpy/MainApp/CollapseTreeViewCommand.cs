using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;

namespace dnSpy.MainApp
{
	// Token: 0x020002C0 RID: 704
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:CollapseTreeViewNodesCommand", InputGestureText = "res:ShortCutKeyCtrlShiftP", Icon = "img:dnSpy.Images,OneLevelUp", Group = "0,FCBA133F-F62B-4DB2-BEC9-5AE11C95873B", Order = 30.0)]
	internal sealed class CollapseTreeViewCommand : MenuItemBase
	{
		// Token: 0x06001837 RID: 6199 RVA: 0x00060717 File Offset: 0x0005E917
		[ImportingConstructor]
		private CollapseTreeViewCommand(IDocumentTreeView documentTreeView)
		{
			this.documentTreeView = documentTreeView;
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x00060726 File Offset: 0x0005E926
		public override void Execute(IMenuItemContext context)
		{
			this.documentTreeView.TreeView.CollapseUnusedNodes();
		}

		// Token: 0x04000925 RID: 2341
		private readonly IDocumentTreeView documentTreeView;
	}
}
