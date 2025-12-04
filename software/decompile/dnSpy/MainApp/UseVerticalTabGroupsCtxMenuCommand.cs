using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002AA RID: 682
	[ExportMenuItem(Header = "res:UseVerticalTabGroupsCommand", Icon = "img:dnSpy.Images,SplitScreenVertically", Group = "3000,3F438576-672F-4865-B581-759D5DC678D5", Order = 0.0)]
	internal sealed class UseVerticalTabGroupsCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x060017A3 RID: 6051 RVA: 0x0005DE1E File Offset: 0x0005C01E
		[ImportingConstructor]
		private UseVerticalTabGroupsCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0005DE27 File Offset: 0x0005C027
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.UseVerticalTabGroupsCanExecute;
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x0005DE34 File Offset: 0x0005C034
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.UseVerticalTabGroups();
		}
	}
}
