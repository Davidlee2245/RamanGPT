using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C4 RID: 1220
	[ExportMenuItem(Header = "res:FindCommand", Icon = "img:dnSpy.Images,Search", InputGestureText = "res:ShortCutKeyCtrlF", Group = "101000,8BD504DA-A927-4CBC-9E77-C873560C530F", Order = 0.0)]
	internal sealed class FindCommandContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027D2 RID: 10194 RVA: 0x000A62C7 File Offset: 0x000A44C7
		private FindCommandContextMenuEntry() : base(StandardIds.Find)
		{
		}
	}
}
