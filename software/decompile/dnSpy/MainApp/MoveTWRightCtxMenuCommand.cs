using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000299 RID: 665
	[ExportMenuItem(OwnerGuid = "D54D52CB-A6FC-408C-9A52-EA0D53AEEC3A", Header = "res:MoveRightCommand", Icon = "img:dnSpy.Images,ToolstripPanelRight", Group = "0,92C51A9F-DE4B-4D7F-B1DC-AAA482936B5C", Order = 20.0)]
	internal sealed class MoveTWRightCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001770 RID: 6000 RVA: 0x0005DB63 File Offset: 0x0005BD63
		[ImportingConstructor]
		private MoveTWRightCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x0005DB6C File Offset: 0x0005BD6C
		public override bool IsEnabled(ToolWindowGroupContext context)
		{
			return context.DsToolWindowService.CanMove(context.ToolWindowGroup.ActiveTabContent, AppToolWindowLocation.Right);
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0005DB85 File Offset: 0x0005BD85
		public override void Execute(ToolWindowGroupContext context)
		{
			context.DsToolWindowService.Move(context.ToolWindowGroup.ActiveTabContent, AppToolWindowLocation.Right);
		}
	}
}
