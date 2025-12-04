using System;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.Commands;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000493 RID: 1171
	[ExportMenuItem(Header = "res:GoToOffsetCommand", InputGestureText = "res:ShortCutKeyCtrlG", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 0.0)]
	internal sealed class GoToPositionContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x06002783 RID: 10115 RVA: 0x000A5E63 File Offset: 0x000A4063
		private GoToPositionContextMenuEntry() : base(HexCommandIds.GoToPositionAbsolute)
		{
		}
	}
}
