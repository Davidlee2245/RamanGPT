using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C6 RID: 1478
	[ExportMenuItem(Header = "res:UseVerticalTabGroupsCommand", Icon = "img:dnSpy.Images,SplitScreenVertically", Group = "3000,15174C91-6EA8-47E3-880E-FCDF607974F1", Order = 0.0)]
	internal sealed class UseVerticalTabGroupsCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002E0F RID: 11791 RVA: 0x000BB5E6 File Offset: 0x000B97E6
		[ImportingConstructor]
		private UseVerticalTabGroupsCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x000BB5EF File Offset: 0x000B97EF
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.UseVerticalTabGroupsCanExecute;
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x000BB5FC File Offset: 0x000B97FC
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.UseVerticalTabGroups();
		}
	}
}
