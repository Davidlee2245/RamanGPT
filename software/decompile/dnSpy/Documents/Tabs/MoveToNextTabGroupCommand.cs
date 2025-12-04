using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D0 RID: 1488
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:MoveToNextTabGroupCommand", Group = "1000,3890B3CB-2DE5-4745-A8F8-61A379485345", Order = 20.0)]
	internal sealed class MoveToNextTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E2E RID: 11822 RVA: 0x000BB86B File Offset: 0x000B9A6B
		[ImportingConstructor]
		private MoveToNextTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x000BB874 File Offset: 0x000B9A74
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.MoveToNextTabGroupCanExecute;
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x000BB881 File Offset: 0x000B9A81
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.MoveToNextTabGroup();
		}
	}
}
