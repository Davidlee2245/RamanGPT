using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000297 RID: 663
	[ExportMenuItem(OwnerGuid = "D54D52CB-A6FC-408C-9A52-EA0D53AEEC3A", Header = "res:MoveTopCommand", Icon = "img:dnSpy.Images,ToolstripPanelTop", Group = "0,92C51A9F-DE4B-4D7F-B1DC-AAA482936B5C", Order = 0.0)]
	internal sealed class MoveTWTopCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x0600176A RID: 5994 RVA: 0x0005DAED File Offset: 0x0005BCED
		[ImportingConstructor]
		private MoveTWTopCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x0005DAF6 File Offset: 0x0005BCF6
		public override bool IsEnabled(ToolWindowGroupContext context)
		{
			return context.DsToolWindowService.CanMove(context.ToolWindowGroup.ActiveTabContent, AppToolWindowLocation.Top);
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x0005DB0F File Offset: 0x0005BD0F
		public override void Execute(ToolWindowGroupContext context)
		{
			context.DsToolWindowService.Move(context.ToolWindowGroup.ActiveTabContent, AppToolWindowLocation.Top);
		}
	}
}
