using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005DA RID: 1498
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:UseVerticalTabGroupsCommand", Icon = "img:dnSpy.Images,SplitScreenVertically", Group = "3000,7E948EE4-59EA-47F2-B1C8-C5A5DB6F13B9", Order = 0.0)]
	internal sealed class UseVerticalTabGroupsCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E4D RID: 11853 RVA: 0x000BB9CC File Offset: 0x000B9BCC
		[ImportingConstructor]
		private UseVerticalTabGroupsCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x000BB9D5 File Offset: 0x000B9BD5
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.UseVerticalTabGroupsCanExecute;
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x000BB9E2 File Offset: 0x000B9BE2
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.UseVerticalTabGroups();
		}
	}
}
