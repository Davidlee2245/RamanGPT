using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A3 RID: 675
	[ExportMenuItem(Header = "res:MoveToPreviousTabGroupCommand", Group = "1000,32E1C678-7889-499D-8BC3-C22160E7E2AC", Order = 40.0)]
	internal sealed class MoveToPreviousTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600178E RID: 6030 RVA: 0x0005DD29 File Offset: 0x0005BF29
		[ImportingConstructor]
		private MoveToPreviousTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x0005DD32 File Offset: 0x0005BF32
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.MoveToPreviousTabGroupCanExecute;
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x0005DD3F File Offset: 0x0005BF3F
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.MoveToPreviousTabGroup();
		}
	}
}
