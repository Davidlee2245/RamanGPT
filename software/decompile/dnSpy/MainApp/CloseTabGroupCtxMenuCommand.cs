using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A5 RID: 677
	[ExportMenuItem(Header = "res:CloseTabGroupCommand", Group = "2000,61D665C4-B55D-45BF-B592-85D174C0A1E7", Order = 0.0)]
	internal sealed class CloseTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001794 RID: 6036 RVA: 0x0005DD6F File Offset: 0x0005BF6F
		[ImportingConstructor]
		private CloseTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x0005DD78 File Offset: 0x0005BF78
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.CloseTabGroupCanExecute;
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x0005DD85 File Offset: 0x0005BF85
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.CloseTabGroup();
		}
	}
}
