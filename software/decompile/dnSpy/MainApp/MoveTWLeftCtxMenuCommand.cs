using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000298 RID: 664
	[ExportMenuItem(OwnerGuid = "D54D52CB-A6FC-408C-9A52-EA0D53AEEC3A", Header = "res:MoveLeftCommand", Icon = "img:dnSpy.Images,ToolstripPanelLeft", Group = "0,92C51A9F-DE4B-4D7F-B1DC-AAA482936B5C", Order = 10.0)]
	internal sealed class MoveTWLeftCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600176D RID: 5997 RVA: 0x0005DB28 File Offset: 0x0005BD28
		[ImportingConstructor]
		private MoveTWLeftCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0005DB31 File Offset: 0x0005BD31
		public override bool IsEnabled(ToolWindowGroupContext context)
		{
			return context.DsToolWindowService.CanMove(context.ToolWindowGroup.ActiveTabContent, AppToolWindowLocation.Left);
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x0005DB4A File Offset: 0x0005BD4A
		public override void Execute(ToolWindowGroupContext context)
		{
			context.DsToolWindowService.Move(context.ToolWindowGroup.ActiveTabContent, AppToolWindowLocation.Left);
		}
	}
}
