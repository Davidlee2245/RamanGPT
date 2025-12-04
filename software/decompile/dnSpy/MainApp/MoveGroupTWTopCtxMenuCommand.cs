using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200029B RID: 667
	[ExportMenuItem(OwnerGuid = "047ECD64-82EF-4774-9C0A-330A61989432", Header = "res:MoveTopCommand", Icon = "img:dnSpy.Images,ToolstripPanelTop", Group = "0,174B60EE-279F-4DA4-9F07-44FFD03E4421", Order = 0.0)]
	internal sealed class MoveGroupTWTopCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001776 RID: 6006 RVA: 0x0005DBD9 File Offset: 0x0005BDD9
		[ImportingConstructor]
		private MoveGroupTWTopCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x0005DBE2 File Offset: 0x0005BDE2
		public override bool IsEnabled(ToolWindowGroupContext context)
		{
			return context.DsToolWindowService.CanMove(context.ToolWindowGroup, AppToolWindowLocation.Top);
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x0005DBF6 File Offset: 0x0005BDF6
		public override void Execute(ToolWindowGroupContext context)
		{
			context.DsToolWindowService.Move(context.ToolWindowGroup, AppToolWindowLocation.Top);
		}
	}
}
