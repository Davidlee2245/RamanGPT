using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C4 RID: 1476
	[ExportMenuItem(Header = "res:MoveTabGroupBeforePreviousTabGroupCommand", Group = "2000,80871274-20F2-4A51-8697-C3439781CA40", Order = 30.0)]
	internal sealed class MoveTabGroupBeforePreviousTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002E09 RID: 11785 RVA: 0x000BB5A0 File Offset: 0x000B97A0
		[ImportingConstructor]
		private MoveTabGroupBeforePreviousTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x000BB5A9 File Offset: 0x000B97A9
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.MoveTabGroupBeforePreviousTabGroupCanExecute;
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x000BB5B6 File Offset: 0x000B97B6
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.MoveTabGroupBeforePreviousTabGroup();
		}
	}
}
