using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005D4 RID: 1492
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:CloseAllTabsCommand", Icon = "img:dnSpy.Images,CloseDocumentGroup", Group = "1000,3890B3CB-2DE5-4745-A8F8-61A379485345", Order = 60.0)]
	internal sealed class CloseAllTabsCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E3A RID: 11834 RVA: 0x000BB8F7 File Offset: 0x000B9AF7
		[ImportingConstructor]
		private CloseAllTabsCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x000BB900 File Offset: 0x000B9B00
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return true;
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x000BB903 File Offset: 0x000B9B03
		public override bool IsEnabled(MenuTabGroupContext context)
		{
			return context.TabGroupService.CloseAllTabsCanExecute;
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x000BB910 File Offset: 0x000B9B10
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.CloseAllTabs();
		}
	}
}
