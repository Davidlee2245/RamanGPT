using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200029D RID: 669
	[ExportMenuItem(OwnerGuid = "047ECD64-82EF-4774-9C0A-330A61989432", Header = "res:MoveRightCommand", Icon = "img:dnSpy.Images,ToolstripPanelRight", Group = "0,174B60EE-279F-4DA4-9F07-44FFD03E4421", Order = 20.0)]
	internal sealed class MoveGroupTWRightCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600177C RID: 6012 RVA: 0x0005DC3B File Offset: 0x0005BE3B
		[ImportingConstructor]
		private MoveGroupTWRightCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x0005DC44 File Offset: 0x0005BE44
		public override bool IsEnabled(ToolWindowGroupContext context)
		{
			return context.DsToolWindowService.CanMove(context.ToolWindowGroup, AppToolWindowLocation.Right);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x0005DC58 File Offset: 0x0005BE58
		public override void Execute(ToolWindowGroupContext context)
		{
			context.DsToolWindowService.Move(context.ToolWindowGroup, AppToolWindowLocation.Right);
		}
	}
}
