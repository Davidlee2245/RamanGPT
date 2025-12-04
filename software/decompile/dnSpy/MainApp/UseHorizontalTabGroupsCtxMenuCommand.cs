using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002AB RID: 683
	[ExportMenuItem(Header = "res:UseHorizontalTabGroupsCommand", Icon = "img:dnSpy.Images,SplitScreenHorizontally", Group = "3000,3F438576-672F-4865-B581-759D5DC678D5", Order = 10.0)]
	internal sealed class UseHorizontalTabGroupsCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x060017A6 RID: 6054 RVA: 0x0005DE41 File Offset: 0x0005C041
		[ImportingConstructor]
		private UseHorizontalTabGroupsCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0005DE4A File Offset: 0x0005C04A
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.UseHorizontalTabGroupsCanExecute;
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0005DE57 File Offset: 0x0005C057
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.UseHorizontalTabGroups();
		}
	}
}
