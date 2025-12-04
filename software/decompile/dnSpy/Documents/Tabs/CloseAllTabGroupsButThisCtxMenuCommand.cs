using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C2 RID: 1474
	[ExportMenuItem(Header = "res:CloseAllTabGroupsButThisCommand", Group = "2000,80871274-20F2-4A51-8697-C3439781CA40", Order = 10.0)]
	internal sealed class CloseAllTabGroupsButThisCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002E03 RID: 11779 RVA: 0x000BB55A File Offset: 0x000B975A
		[ImportingConstructor]
		private CloseAllTabGroupsButThisCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000BB563 File Offset: 0x000B9763
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.CloseAllTabGroupsButThisCanExecute;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x000BB570 File Offset: 0x000B9770
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.CloseAllTabGroupsButThis();
		}
	}
}
