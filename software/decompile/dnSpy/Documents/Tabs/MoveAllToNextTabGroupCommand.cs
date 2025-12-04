using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D1 RID: 1489
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:MoveAllTabsToNextTabGroupCommand", Group = "1000,3890B3CB-2DE5-4745-A8F8-61A379485345", Order = 30.0)]
	internal sealed class MoveAllToNextTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E31 RID: 11825 RVA: 0x000BB88E File Offset: 0x000B9A8E
		[ImportingConstructor]
		private MoveAllToNextTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x000BB897 File Offset: 0x000B9A97
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.MoveAllToNextTabGroupCanExecute;
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x000BB8A4 File Offset: 0x000B9AA4
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.MoveAllToNextTabGroup();
		}
	}
}
