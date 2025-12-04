using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005BE RID: 1470
	[ExportMenuItem(Header = "res:MoveAllTabsToNextTabGroupCommand", Group = "1000,1F89B1F4-8A1F-41FC-8B19-AF3F36AE806E", Order = 30.0)]
	internal sealed class MoveAllToNextTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002DF7 RID: 11767 RVA: 0x000BB4CE File Offset: 0x000B96CE
		[ImportingConstructor]
		private MoveAllToNextTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x000BB4D7 File Offset: 0x000B96D7
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.MoveAllToNextTabGroupCanExecute;
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x000BB4E4 File Offset: 0x000B96E4
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.MoveAllToNextTabGroup();
		}
	}
}
