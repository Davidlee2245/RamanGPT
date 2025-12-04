using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Output
{
	// Token: 0x0200023D RID: 573
	[ExportMenuItem(Header = "res:ShowLineNumbersCommand", Group = "1000,DF1E714B-B1E3-4B6F-948E-36C4B69AA649", Order = 0.0)]
	internal sealed class ToggleShowLineNumbersOutputEditorCtxMenuCommand : LogEditorCtxMenuCommand
	{
		// Token: 0x06001574 RID: 5492 RVA: 0x00057740 File Offset: 0x00055940
		private ToggleShowLineNumbersOutputEditorCtxMenuCommand() : base(OutputCommands.ToggleShowLineNumbersCommand)
		{
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x0005774D File Offset: 0x0005594D
		public override bool IsChecked(LogEditorCtxMenuContext context)
		{
			return context.Owner.ShowLineNumbers;
		}
	}
}
