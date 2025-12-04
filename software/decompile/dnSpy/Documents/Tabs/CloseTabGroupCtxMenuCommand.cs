using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C1 RID: 1473
	[ExportMenuItem(Header = "res:CloseTabGroupCommand", Group = "2000,80871274-20F2-4A51-8697-C3439781CA40", Order = 0.0)]
	internal sealed class CloseTabGroupCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002E00 RID: 11776 RVA: 0x000BB537 File Offset: 0x000B9737
		[ImportingConstructor]
		private CloseTabGroupCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x000BB540 File Offset: 0x000B9740
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.CloseTabGroupCanExecute;
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x000BB54D File Offset: 0x000B974D
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.CloseTabGroup();
		}
	}
}
