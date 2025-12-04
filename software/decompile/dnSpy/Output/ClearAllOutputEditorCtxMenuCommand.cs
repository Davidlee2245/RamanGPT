using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Output
{
	// Token: 0x0200023C RID: 572
	[ExportMenuItem(Header = "res:ClearAllCommand", Icon = "img:dnSpy.Images,ClearWindowContent", InputGestureText = "res:ShortCutKeyCtrlL", Group = "0,7E2D36F5-9F04-411C-81B6-DD92B53A9D57", Order = 10.0)]
	internal sealed class ClearAllOutputEditorCtxMenuCommand : LogEditorCtxMenuCommand
	{
		// Token: 0x06001573 RID: 5491 RVA: 0x00057733 File Offset: 0x00055933
		private ClearAllOutputEditorCtxMenuCommand() : base(OutputCommands.ClearAllCommand)
		{
		}
	}
}
