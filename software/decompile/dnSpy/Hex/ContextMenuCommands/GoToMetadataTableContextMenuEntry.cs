using System;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.Commands;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000494 RID: 1172
	[ExportMenuItem(Header = "res:GoToMetadataCommand", InputGestureText = "res:ShortCutKeyCtrlM", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 10.0)]
	internal sealed class GoToMetadataTableContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x06002784 RID: 10116 RVA: 0x000A5E6C File Offset: 0x000A406C
		private GoToMetadataTableContextMenuEntry() : base(HexCommandIds.GoToMetadataTable)
		{
		}
	}
}
