using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C8 RID: 1480
	[ExportMenuItem(Header = "res:OpenInNewTabCommand", InputGestureText = "res:OpenInNewTabKey", Group = "0,3FEF128B-8320-4ED0-B03B-0932FCCDA98E", Order = 0.0)]
	internal sealed class OpenInNewTabCtxMenuCommand : MenuItemBase
	{
		// Token: 0x06002E15 RID: 11797 RVA: 0x000BB62C File Offset: 0x000B982C
		[ImportingConstructor]
		private OpenInNewTabCtxMenuCommand(IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x000BB63C File Offset: 0x000B983C
		public override bool IsVisible(IMenuItemContext context)
		{
			return context.CreatorObject.Guid == new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID) && InstallTabCommands.CanOpenNewTabInternal(this.documentTabService) && (context.Find<TreeNodeData[]>() ?? Array.Empty<TreeNodeData>()).Length != 0;
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x000BB68A File Offset: 0x000B988A
		public override void Execute(IMenuItemContext context)
		{
			InstallTabCommands.OpenNewTabInternal(this.documentTabService, true);
		}

		// Token: 0x040011BC RID: 4540
		private readonly IDocumentTabService documentTabService;
	}
}
