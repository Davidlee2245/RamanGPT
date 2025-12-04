using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005CE RID: 1486
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:NewHorizontalTabGroupCommand", Icon = "img:dnSpy.Images,SplitScreenHorizontally", Group = "1000,3890B3CB-2DE5-4745-A8F8-61A379485345", Order = 0.0)]
	internal sealed class NewHorizontalTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E28 RID: 11816 RVA: 0x000BB823 File Offset: 0x000B9A23
		[ImportingConstructor]
		private NewHorizontalTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x000BB82C File Offset: 0x000B9A2C
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.NewHorizontalTabGroupCanExecute;
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x000BB839 File Offset: 0x000B9A39
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.NewHorizontalTabGroup(null);
		}
	}
}
