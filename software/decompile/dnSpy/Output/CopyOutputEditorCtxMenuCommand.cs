using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Output
{
	// Token: 0x0200023B RID: 571
	[ExportMenuItem(Header = "res:CopyCommand", Icon = "img:dnSpy.Images,Copy", InputGestureText = "res:CopyKey", Group = "0,7E2D36F5-9F04-411C-81B6-DD92B53A9D57", Order = 0.0)]
	internal sealed class CopyOutputEditorCtxMenuCommand : LogEditorCtxMenuCommand
	{
		// Token: 0x06001572 RID: 5490 RVA: 0x00057726 File Offset: 0x00055926
		private CopyOutputEditorCtxMenuCommand() : base(OutputCommands.CopyCommand)
		{
		}
	}
}
