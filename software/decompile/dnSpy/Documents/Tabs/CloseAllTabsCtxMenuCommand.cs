using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B8 RID: 1464
	[ExportMenuItem(Header = "res:CloseAllTabsCommand", Icon = "img:dnSpy.Images,CloseDocumentGroup", Group = "0,FABC0864-6B57-4C49-A1AF-6015F7CFB5F4", Order = 20.0)]
	internal sealed class CloseAllTabsCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DE4 RID: 11748 RVA: 0x000BB3E9 File Offset: 0x000B95E9
		[ImportingConstructor]
		private CloseAllTabsCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x000BB3F2 File Offset: 0x000B95F2
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.CloseAllTabsCanExecute;
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x000BB3FF File Offset: 0x000B95FF
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.CloseAllTabs();
		}
	}
}
