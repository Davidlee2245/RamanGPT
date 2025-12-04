using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000295 RID: 661
	[ExportMenuItem(Header = "res:MoveToolWindowCommand", Guid = "D54D52CB-A6FC-408C-9A52-EA0D53AEEC3A", Group = "0,D6F31BC9-2474-44B9-8786-D3044F6F402C", Order = 30.0)]
	internal sealed class MoveTWCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001765 RID: 5989 RVA: 0x0005DAC2 File Offset: 0x0005BCC2
		[ImportingConstructor]
		private MoveTWCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x0005DACB File Offset: 0x0005BCCB
		public override void Execute(ToolWindowGroupContext context)
		{
		}
	}
}
