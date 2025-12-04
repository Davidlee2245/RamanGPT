using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200029E RID: 670
	[ExportMenuItem(OwnerGuid = "047ECD64-82EF-4774-9C0A-330A61989432", Header = "res:MoveBottomCommand", Icon = "img:dnSpy.Images,ToolstripPanelBottom", Group = "0,174B60EE-279F-4DA4-9F07-44FFD03E4421", Order = 30.0)]
	internal sealed class MoveGroupTWBottomCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600177F RID: 6015 RVA: 0x0005DC6C File Offset: 0x0005BE6C
		[ImportingConstructor]
		private MoveGroupTWBottomCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x0005DC75 File Offset: 0x0005BE75
		public override bool IsEnabled(ToolWindowGroupContext context)
		{
			return context.DsToolWindowService.CanMove(context.ToolWindowGroup, AppToolWindowLocation.Bottom);
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x0005DC89 File Offset: 0x0005BE89
		public override void Execute(ToolWindowGroupContext context)
		{
			context.DsToolWindowService.Move(context.ToolWindowGroup, AppToolWindowLocation.Bottom);
		}
	}
}
