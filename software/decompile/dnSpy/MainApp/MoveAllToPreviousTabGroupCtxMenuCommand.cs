using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A4 RID: 676
	[ExportMenuItem(Header = "res:MoveAllToPreviousTabGroupCommand", Group = "1000,32E1C678-7889-499D-8BC3-C22160E7E2AC", Order = 50.0)]
	internal sealed class MoveAllToPreviousTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001791 RID: 6033 RVA: 0x0005DD4C File Offset: 0x0005BF4C
		[ImportingConstructor]
		private MoveAllToPreviousTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x0005DD55 File Offset: 0x0005BF55
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.MoveAllToPreviousTabGroupCanExecute;
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x0005DD62 File Offset: 0x0005BF62
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.MoveAllToPreviousTabGroup();
		}
	}
}
