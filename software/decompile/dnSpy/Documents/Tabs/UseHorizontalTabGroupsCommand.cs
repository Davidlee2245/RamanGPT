using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005DB RID: 1499
	[ExportMenuItem(OwnerGuid = "5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4", Header = "res:UseHorizontalTabGroupsCommand", Icon = "img:dnSpy.Images,SplitScreenHorizontally", Group = "3000,7E948EE4-59EA-47F2-B1C8-C5A5DB6F13B9", Order = 10.0)]
	internal sealed class UseHorizontalTabGroupsCommand : MenuTabGroupCommand
	{
		// Token: 0x06002E50 RID: 11856 RVA: 0x000BB9EF File Offset: 0x000B9BEF
		[ImportingConstructor]
		private UseHorizontalTabGroupsCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x000BB9F8 File Offset: 0x000B9BF8
		public override bool IsVisible(MenuTabGroupContext context)
		{
			return context.TabGroupService.UseHorizontalTabGroupsCanExecute;
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x000BBA05 File Offset: 0x000B9C05
		public override void Execute(MenuTabGroupContext context)
		{
			context.TabGroupService.UseHorizontalTabGroups();
		}
	}
}
