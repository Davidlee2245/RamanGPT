using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200029F RID: 671
	[ExportMenuItem(Header = "res:NewHorizontalTabGroupCommand", Icon = "img:dnSpy.Images,SplitScreenHorizontally", Group = "1000,32E1C678-7889-499D-8BC3-C22160E7E2AC", Order = 0.0)]
	internal sealed class NewHorizontalTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001782 RID: 6018 RVA: 0x0005DC9D File Offset: 0x0005BE9D
		[ImportingConstructor]
		private NewHorizontalTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x0005DCA6 File Offset: 0x0005BEA6
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.NewHorizontalTabGroupCanExecute;
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x0005DCB3 File Offset: 0x0005BEB3
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.NewHorizontalTabGroup();
		}
	}
}
