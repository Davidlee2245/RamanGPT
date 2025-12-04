using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C5 RID: 1221
	[ExportMenuItem(Header = "res:IncrementalSearchCommand", Icon = "img:dnSpy.Images,Search", InputGestureText = "res:ShortCutKeyCtrlI", Group = "101000,8BD504DA-A927-4CBC-9E77-C873560C530F", Order = 10.0)]
	internal sealed class IncrementalSearchForwardContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027D3 RID: 10195 RVA: 0x000A62D0 File Offset: 0x000A44D0
		private IncrementalSearchForwardContextMenuEntry() : base(StandardIds.IncrementalSearchForward)
		{
		}
	}
}
