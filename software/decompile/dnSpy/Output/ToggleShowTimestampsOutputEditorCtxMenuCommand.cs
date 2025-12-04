using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Output
{
	// Token: 0x0200023E RID: 574
	[ExportMenuItem(Header = "res:ShowTimestampsCommand", Group = "1000,DF1E714B-B1E3-4B6F-948E-36C4B69AA649", Order = 10.0)]
	internal sealed class ToggleShowTimestampsOutputEditorCtxMenuCommand : LogEditorCtxMenuCommand
	{
		// Token: 0x06001576 RID: 5494 RVA: 0x0005775A File Offset: 0x0005595A
		private ToggleShowTimestampsOutputEditorCtxMenuCommand() : base(OutputCommands.ToggleShowTimestampsCommand)
		{
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x00057767 File Offset: 0x00055967
		public override bool IsChecked(LogEditorCtxMenuContext context)
		{
			return context.Owner.ShowTimestamps;
		}
	}
}
