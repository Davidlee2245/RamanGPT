using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005CF RID: 1487
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:NewVerticalTabGroupCommand", Icon = "img:dnSpy.Images,SplitScreenVertically", Group = "1000,3890B3CB-2DE5-4745-A8F8-61A379485345", Order = 10.0)]
	internal sealed class NewVerticalTabGroupCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E2B RID: 11819 RVA: 0x000BB847 File Offset: 0x000B9A47
		[ImportingConstructor]
		private NewVerticalTabGroupCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000BB850 File Offset: 0x000B9A50
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.NewVerticalTabGroupCanExecute;
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x000BB85D File Offset: 0x000B9A5D
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.NewVerticalTabGroup(null);
		}
	}
}
