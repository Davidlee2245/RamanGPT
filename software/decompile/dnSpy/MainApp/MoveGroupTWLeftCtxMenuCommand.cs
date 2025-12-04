using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200029C RID: 668
	[ExportMenuItem(OwnerGuid = "047ECD64-82EF-4774-9C0A-330A61989432", Header = "res:MoveLeftCommand", Icon = "img:dnSpy.Images,ToolstripPanelLeft", Group = "0,174B60EE-279F-4DA4-9F07-44FFD03E4421", Order = 10.0)]
	internal sealed class MoveGroupTWLeftCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001779 RID: 6009 RVA: 0x0005DC0A File Offset: 0x0005BE0A
		[ImportingConstructor]
		private MoveGroupTWLeftCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0005DC13 File Offset: 0x0005BE13
		public override bool IsEnabled(ToolWindowGroupContext context)
		{
			return context.DsToolWindowService.CanMove(context.ToolWindowGroup, AppToolWindowLocation.Left);
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x0005DC27 File Offset: 0x0005BE27
		public override void Execute(ToolWindowGroupContext context)
		{
			context.DsToolWindowService.Move(context.ToolWindowGroup, AppToolWindowLocation.Left);
		}
	}
}
