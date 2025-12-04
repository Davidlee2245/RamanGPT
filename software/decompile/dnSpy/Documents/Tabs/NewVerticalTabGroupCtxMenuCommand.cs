using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005BC RID: 1468
	[ExportMenuItem(Header = "res:NewVerticalTabGroupCommand", Icon = "img:dnSpy.Images,SplitScreenVertically", Group = "1000,1F89B1F4-8A1F-41FC-8B19-AF3F36AE806E", Order = 10.0)]
	internal sealed class NewVerticalTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DF1 RID: 11761 RVA: 0x000BB487 File Offset: 0x000B9687
		[ImportingConstructor]
		private NewVerticalTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x000BB490 File Offset: 0x000B9690
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.NewVerticalTabGroupCanExecute;
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000BB49D File Offset: 0x000B969D
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.NewVerticalTabGroup(null);
		}
	}
}
