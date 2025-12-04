using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C3 RID: 1475
	[ExportMenuItem(Header = "res:MoveTabGroupAfterNextTabGroupCommand", Group = "2000,80871274-20F2-4A51-8697-C3439781CA40", Order = 20.0)]
	internal sealed class MoveTabGroupAfterNextTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002E06 RID: 11782 RVA: 0x000BB57D File Offset: 0x000B977D
		[ImportingConstructor]
		private MoveTabGroupAfterNextTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000BB586 File Offset: 0x000B9786
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.MoveTabGroupAfterNextTabGroupCanExecute;
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x000BB593 File Offset: 0x000B9793
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.MoveTabGroupAfterNextTabGroup();
		}
	}
}
