using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000292 RID: 658
	[ExportMenuItem(Header = "res:HideToolWindowCommand", InputGestureText = "res:ShortCutKeyShiftEsc", Icon = "img:dnSpy.Images,TableViewNameOnly", Group = "0,D6F31BC9-2474-44B9-8786-D3044F6F402C", Order = 10.0)]
	internal sealed class HideTWCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600175F RID: 5983 RVA: 0x0005DA7C File Offset: 0x0005BC7C
		[ImportingConstructor]
		private HideTWCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x0005DA85 File Offset: 0x0005BC85
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroup.CloseActiveTabCanExecute;
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x0005DA92 File Offset: 0x0005BC92
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroup.CloseActiveTab();
		}
	}
}
