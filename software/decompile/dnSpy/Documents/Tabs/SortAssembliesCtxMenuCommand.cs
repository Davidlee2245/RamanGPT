using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000576 RID: 1398
	[ExportMenuItem(Header = "res:SortAsmsCommand", Icon = "img:dnSpy.Images,SortAscending", Group = "11000,15776535-8A1D-4255-8C3D-331163324C7C", Order = 40.0)]
	internal sealed class SortAssembliesCtxMenuCommand : MenuItemBase
	{
		// Token: 0x06002C67 RID: 11367 RVA: 0x000B4CF3 File Offset: 0x000B2EF3
		[ImportingConstructor]
		private SortAssembliesCtxMenuCommand(IDocumentTreeView documentTreeView)
		{
			this.documentTreeView = documentTreeView;
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x000B4D04 File Offset: 0x000B2F04
		public override bool IsVisible(IMenuItemContext context)
		{
			return context.CreatorObject.Guid == new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID);
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x000B4D2E File Offset: 0x000B2F2E
		public override bool IsEnabled(IMenuItemContext context)
		{
			return this.documentTreeView.CanSortTopNodes;
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000B4D3B File Offset: 0x000B2F3B
		public override void Execute(IMenuItemContext context)
		{
			this.documentTreeView.SortTopNodes();
		}

		// Token: 0x04001117 RID: 4375
		private readonly IDocumentTreeView documentTreeView;
	}
}
