using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000293 RID: 659
	[ExportMenuItem(Header = "res:HideAllToolWindowsCommand", Icon = "img:dnSpy.Images,CloseDocumentGroup", Group = "0,D6F31BC9-2474-44B9-8786-D3044F6F402C", Order = 20.0)]
	internal sealed class CloseAllTabsTWCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001762 RID: 5986 RVA: 0x0005DA9F File Offset: 0x0005BC9F
		[ImportingConstructor]
		private CloseAllTabsTWCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x0005DAA8 File Offset: 0x0005BCA8
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.CloseAllTabsCanExecute;
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x0005DAB5 File Offset: 0x0005BCB5
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.CloseAllTabs();
		}
	}
}
