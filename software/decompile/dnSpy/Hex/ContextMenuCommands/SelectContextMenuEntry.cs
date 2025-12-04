using System;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.Commands;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004BF RID: 1215
	[ExportMenuItem(OwnerGuid = "2DD0F02F-8DB4-40AF-A03A-1EE06849FEEA", Header = "res:HexEditorSelectCommand", Icon = "img:dnSpy.Images,Select", InputGestureText = "res:ShortCutKeyCtrlL", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 0.0)]
	internal sealed class SelectContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027CC RID: 10188 RVA: 0x000A6283 File Offset: 0x000A4483
		private SelectContextMenuEntry() : base(HexCommandIds.Select)
		{
		}
	}
}
