using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000575 RID: 1397
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Header = "res:SortAsmsCommand", Icon = "img:dnSpy.Images,SortAscending", Group = "1000,636D9C45-00A9-461F-8947-E01755929A5B", Order = 100.0)]
	internal sealed class SortAssembliesCommand : MenuItemBase
	{
		// Token: 0x06002C64 RID: 11364 RVA: 0x000B4CCA File Offset: 0x000B2ECA
		[ImportingConstructor]
		private SortAssembliesCommand(IDocumentTreeView documentTreeView)
		{
			this.documentTreeView = documentTreeView;
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x000B4CD9 File Offset: 0x000B2ED9
		public override bool IsEnabled(IMenuItemContext context)
		{
			return this.documentTreeView.CanSortTopNodes;
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x000B4CE6 File Offset: 0x000B2EE6
		public override void Execute(IMenuItemContext context)
		{
			this.documentTreeView.SortTopNodes();
		}

		// Token: 0x04001116 RID: 4374
		private readonly IDocumentTreeView documentTreeView;
	}
}
