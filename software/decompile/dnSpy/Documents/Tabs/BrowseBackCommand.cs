using System;
using System.Windows.Input;
using dnSpy.Contracts.ToolBars;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200059C RID: 1436
	[ExportToolBarButton(OwnerGuid = "DCDABF16-B5AF-484F-92FD-E852918BF367", Icon = "img:dnSpy.Images,Backwards", Group = "1000,CB78D3F7-1CB1-4AC2-BDD2-731805C4DB5D", Order = 0.0)]
	internal sealed class BrowseBackCommand : ToolBarButtonCommand
	{
		// Token: 0x06002D3F RID: 11583 RVA: 0x000B85B0 File Offset: 0x000B67B0
		public BrowseBackCommand() : base(NavigationCommands.BrowseBack)
		{
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x000B85BD File Offset: 0x000B67BD
		public override string GetToolTip(IToolBarItemContext context)
		{
			return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.NavigateBackCommand, dnSpy_Resources.ShortCutKeyBackspace);
		}
	}
}
