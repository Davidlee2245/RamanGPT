using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000296 RID: 662
	[ExportMenuItem(Header = "res:MoveToolWindowGroupCommand", Guid = "047ECD64-82EF-4774-9C0A-330A61989432", Group = "0,D6F31BC9-2474-44B9-8786-D3044F6F402C", Order = 40.0)]
	internal sealed class MoveGroupTWCtxMenuCommand : CtxMenuToolWindowGroupCommand
	{
		// Token: 0x06001767 RID: 5991 RVA: 0x0005DACD File Offset: 0x0005BCCD
		[ImportingConstructor]
		private MoveGroupTWCtxMenuCommand(IDsToolWindowService toolWindowService) : base(toolWindowService)
		{
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0005DAD6 File Offset: 0x0005BCD6
		public override bool IsVisible(ToolWindowGroupContext context)
		{
			return context.ToolWindowGroup.TabContents.Count<ToolWindowContent>() > 1;
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x0005DAEB File Offset: 0x0005BCEB
		public override void Execute(ToolWindowGroupContext context)
		{
		}
	}
}
