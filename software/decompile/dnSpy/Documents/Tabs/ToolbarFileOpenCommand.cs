using System;
using System.Windows.Input;
using dnSpy.Contracts.ToolBars;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200056D RID: 1389
	[ExportToolBarButton(OwnerGuid = "DCDABF16-B5AF-484F-92FD-E852918BF367", Icon = "img:dnSpy.Images,OpenFolder", Group = "2000,B9D638D4-E58A-4737-9F3F-47DCDADEDFE9", Order = 0.0)]
	internal sealed class ToolbarFileOpenCommand : ToolBarButtonCommand
	{
		// Token: 0x06002C4B RID: 11339 RVA: 0x000B48EE File Offset: 0x000B2AEE
		public ToolbarFileOpenCommand() : base(ApplicationCommands.Open)
		{
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x000B48FB File Offset: 0x000B2AFB
		public override string GetToolTip(IToolBarItemContext context)
		{
			return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.OpenToolBarToolTip, dnSpy_Resources.ShortCutKeyCtrlO);
		}
	}
}
