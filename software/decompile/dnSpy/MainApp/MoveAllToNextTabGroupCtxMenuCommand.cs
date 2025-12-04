using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A2 RID: 674
	[ExportMenuItem(Header = "res:MoveAllTabsToNextTabGroupCommand", Group = "1000,32E1C678-7889-499D-8BC3-C22160E7E2AC", Order = 30.0)]
	internal sealed class MoveAllToNextTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600178B RID: 6027 RVA: 0x0005DD06 File Offset: 0x0005BF06
		[ImportingConstructor]
		private MoveAllToNextTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x0005DD0F File Offset: 0x0005BF0F
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.MoveAllToNextTabGroupCanExecute;
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x0005DD1C File Offset: 0x0005BF1C
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.MoveAllToNextTabGroup();
		}
	}
}
