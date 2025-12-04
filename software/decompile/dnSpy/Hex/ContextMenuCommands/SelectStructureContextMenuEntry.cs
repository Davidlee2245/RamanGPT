using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C2 RID: 1218
	[ExportMenuItem(OwnerGuid = "2DD0F02F-8DB4-40AF-A03A-1EE06849FEEA", Header = "res:HexEditorSelectStructureCommand", InputGestureText = "res:ShortCutKeyCtrlECtrlS", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 30.0)]
	internal sealed class SelectStructureContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027CF RID: 10191 RVA: 0x000A62A1 File Offset: 0x000A44A1
		private SelectStructureContextMenuEntry() : base(HexEditorIds.SelectStructure)
		{
		}
	}
}
