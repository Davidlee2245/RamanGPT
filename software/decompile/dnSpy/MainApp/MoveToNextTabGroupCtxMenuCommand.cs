using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A1 RID: 673
	[ExportMenuItem(Header = "res:MoveToNextTabGroupCommand", Group = "1000,32E1C678-7889-499D-8BC3-C22160E7E2AC", Order = 20.0)]
	internal sealed class MoveToNextTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001788 RID: 6024 RVA: 0x0005DCE3 File Offset: 0x0005BEE3
		[ImportingConstructor]
		private MoveToNextTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0005DCEC File Offset: 0x0005BEEC
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.MoveToNextTabGroupCanExecute;
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0005DCF9 File Offset: 0x0005BEF9
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.MoveToNextTabGroup();
		}
	}
}
