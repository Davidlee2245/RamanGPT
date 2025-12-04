using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005C7 RID: 1479
	[ExportMenuItem(Header = "res:UseHorizontalTabGroupsCommand", Icon = "img:dnSpy.Images,SplitScreenHorizontally", Group = "3000,15174C91-6EA8-47E3-880E-FCDF607974F1", Order = 10.0)]
	internal sealed class UseHorizontalTabGroupsCtxMenuCommand : CtxMenuTabGroupCommand
	{
		// Token: 0x06002E12 RID: 11794 RVA: 0x000BB609 File Offset: 0x000B9809
		[ImportingConstructor]
		private UseHorizontalTabGroupsCtxMenuCommand(IDocumentTabService documentTabService) : base(documentTabService)
		{
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x000BB612 File Offset: 0x000B9812
		public override bool IsVisible(TabGroupContext context)
		{
			return context.TabGroupService.UseHorizontalTabGroupsCanExecute;
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000BB61F File Offset: 0x000B981F
		public override void Execute(TabGroupContext context)
		{
			context.TabGroupService.UseHorizontalTabGroups();
		}
	}
}
