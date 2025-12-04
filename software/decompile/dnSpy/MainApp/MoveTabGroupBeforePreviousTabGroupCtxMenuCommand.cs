using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A8 RID: 680
	[ExportMenuItem(Header = "res:MoveTabGroupBeforePreviousTabGroupCommand", Group = "2000,61D665C4-B55D-45BF-B592-85D174C0A1E7", Order = 30.0)]
	internal sealed class MoveTabGroupBeforePreviousTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600179D RID: 6045 RVA: 0x0005DDD8 File Offset: 0x0005BFD8
		[ImportingConstructor]
		private MoveTabGroupBeforePreviousTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x0005DDE1 File Offset: 0x0005BFE1
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.MoveTabGroupBeforePreviousTabGroupCanExecute;
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0005DDEE File Offset: 0x0005BFEE
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.MoveTabGroupBeforePreviousTabGroup();
		}
	}
}
