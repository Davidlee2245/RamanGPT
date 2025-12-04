using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x020002A0 RID: 672
	[ExportMenuItem(Header = "res:NewVerticalTabGroupCommand", Icon = "img:dnSpy.Images,SplitScreenVertically", Group = "1000,32E1C678-7889-499D-8BC3-C22160E7E2AC", Order = 10.0)]
	internal sealed class NewVerticalTabGroupCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001785 RID: 6021 RVA: 0x0005DCC0 File Offset: 0x0005BEC0
		[ImportingConstructor]
		private NewVerticalTabGroupCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x0005DCC9 File Offset: 0x0005BEC9
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroupService.NewVerticalTabGroupCanExecute;
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x0005DCD6 File Offset: 0x0005BED6
		public override void Execute(ToolWindowGroupContext context)
		{
			context.ToolWindowGroupService.NewVerticalTabGroup();
		}
	}
}
