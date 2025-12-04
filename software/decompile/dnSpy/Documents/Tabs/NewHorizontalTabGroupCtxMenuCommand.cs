using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005BB RID: 1467
	[ExportMenuItem(Header = "res:NewHorizontalTabGroupCommand", Icon = "img:dnSpy.Images,SplitScreenHorizontally", Group = "1000,1F89B1F4-8A1F-41FC-8B19-AF3F36AE806E", Order = 0.0)]
	internal sealed class NewHorizontalTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DEE RID: 11758 RVA: 0x000BB463 File Offset: 0x000B9663
		[ImportingConstructor]
		private NewHorizontalTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x000BB46C File Offset: 0x000B966C
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.NewHorizontalTabGroupCanExecute;
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000BB479 File Offset: 0x000B9679
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.NewHorizontalTabGroup(null);
		}
	}
}
