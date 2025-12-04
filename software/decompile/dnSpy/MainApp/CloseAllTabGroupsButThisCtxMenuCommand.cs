using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A6 RID: 678
	[ExportMenuItem(Header = "res:CloseAllTabGroupsButThisCommand", Group = "2000,61D665C4-B55D-45BF-B592-85D174C0A1E7", Order = 10.0)]
	internal sealed class CloseAllTabGroupsButThisCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001797 RID: 6039 RVA: 0x0005DD92 File Offset: 0x0005BF92
		[ImportingConstructor]
		private CloseAllTabGroupsButThisCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x0005DD9B File Offset: 0x0005BF9B
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.CloseAllTabGroupsButThisCanExecute;
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x0005DDA8 File Offset: 0x0005BFA8
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.CloseAllTabGroupsButThis();
		}
	}
}
