using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A9 RID: 681
	[ExportMenuItem(Header = "res:MergeAllTabGroupsCommand", Group = "2000,61D665C4-B55D-45BF-B592-85D174C0A1E7", Order = 40.0)]
	internal sealed class MergeAllTabGroupsCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x060017A0 RID: 6048 RVA: 0x0005DDFB File Offset: 0x0005BFFB
		[ImportingConstructor]
		private MergeAllTabGroupsCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0005DE04 File Offset: 0x0005C004
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.MergeAllTabGroupsCanExecute;
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x0005DE11 File Offset: 0x0005C011
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.MergeAllTabGroups();
		}
	}
}
