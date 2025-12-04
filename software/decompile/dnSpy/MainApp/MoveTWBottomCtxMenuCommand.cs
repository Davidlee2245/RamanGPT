using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200029A RID: 666
	[ExportMenuItem(OwnerGuid = "D54D52CB-A6FC-408C-9A52-EA0D53AEEC3A", Header = "res:MoveBottomCommand", Icon = "img:dnSpy.Images,ToolstripPanelBottom", Group = "0,92C51A9F-DE4B-4D7F-B1DC-AAA482936B5C", Order = 30.0)]
	internal sealed class MoveTWBottomCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001773 RID: 6003 RVA: 0x0005DB9E File Offset: 0x0005BD9E
		[ImportingConstructor]
		private MoveTWBottomCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x0005DBA7 File Offset: 0x0005BDA7
		public override bool IsEnabled(ToolWindowGroupContext context)
		{
			return context.DsToolWindowService.CanMove(context.ToolWindowGroup.ActiveTabContent, AppToolWindowLocation.Bottom);
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x0005DBC0 File Offset: 0x0005BDC0
		public override void Execute(ToolWindowGroupContext context)
		{
			context.DsToolWindowService.Move(context.ToolWindowGroup.ActiveTabContent, AppToolWindowLocation.Bottom);
		}
	}
}
