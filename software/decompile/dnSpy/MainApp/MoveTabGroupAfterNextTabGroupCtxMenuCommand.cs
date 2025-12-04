using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A7 RID: 679
	[ExportMenuItem(Header = "res:MoveTabGroupAfterNextTabGroupCommand", Group = "2000,61D665C4-B55D-45BF-B592-85D174C0A1E7", Order = 20.0)]
	internal sealed class MoveTabGroupAfterNextTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600179A RID: 6042 RVA: 0x0005DDB5 File Offset: 0x0005BFB5
		[ImportingConstructor]
		private MoveTabGroupAfterNextTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x0005DDBE File Offset: 0x0005BFBE
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.MoveTabGroupAfterNextTabGroupCanExecute;
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x0005DDCB File Offset: 0x0005BFCB
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.MoveTabGroupAfterNextTabGroup();
		}
	}
}
