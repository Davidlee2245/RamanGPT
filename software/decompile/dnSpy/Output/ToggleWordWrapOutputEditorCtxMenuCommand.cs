using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Output
{
	// Token: 0x0200023F RID: 575
	[ExportMenuItem(Header = "res:WordWrapHeader", InputGestureText = "res:ShortCutKeyCtrlECtrlW", Icon = "img:dnSpy.Images,WordWrap", Group = "1000,DF1E714B-B1E3-4B6F-948E-36C4B69AA649", Order = 20.0)]
	internal sealed class ToggleWordWrapOutputEditorCtxMenuCommand : LogEditorCtxMenuCommand
	{
		// Token: 0x06001578 RID: 5496 RVA: 0x00057774 File Offset: 0x00055974
		private ToggleWordWrapOutputEditorCtxMenuCommand() : base(OutputCommands.ToggleWordWrapCommand)
		{
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x00057781 File Offset: 0x00055981
		public override bool IsChecked(LogEditorCtxMenuContext context)
		{
			return context.Owner.WordWrap;
		}
	}
}
