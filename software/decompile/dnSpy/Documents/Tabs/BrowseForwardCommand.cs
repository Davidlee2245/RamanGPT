using System;
using System.Windows.Input;
using dnSpy.Contracts.ToolBars;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200059D RID: 1437
	[ExportToolBarButton(OwnerGuid = "DCDABF16-B5AF-484F-92FD-E852918BF367", Icon = "img:dnSpy.Images,Forwards", Group = "1000,CB78D3F7-1CB1-4AC2-BDD2-731805C4DB5D", Order = 10.0)]
	internal sealed class BrowseForwardCommand : ToolBarButtonCommand
	{
		// Token: 0x06002D41 RID: 11585 RVA: 0x000B85CE File Offset: 0x000B67CE
		public BrowseForwardCommand() : base(NavigationCommands.BrowseForward)
		{
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x000B85DB File Offset: 0x000B67DB
		public override string GetToolTip(IToolBarItemContext context)
		{
			return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.NavigateForwardCommand, dnSpy_Resources.ShortCutKeyAltRightArrow);
		}
	}
}
