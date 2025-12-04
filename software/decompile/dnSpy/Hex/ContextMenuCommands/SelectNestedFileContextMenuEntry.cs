using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C1 RID: 1217
	[ExportMenuItem(OwnerGuid = "2DD0F02F-8DB4-40AF-A03A-1EE06849FEEA", Header = "res:HexEditorSelectNestedFileCommand", InputGestureText = "res:ShortCutKeyCtrlECtrlN", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 20.0)]
	internal sealed class SelectNestedFileContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027CE RID: 10190 RVA: 0x000A6297 File Offset: 0x000A4497
		private SelectNestedFileContextMenuEntry() : base(HexEditorIds.SelectNestedFile)
		{
		}
	}
}
