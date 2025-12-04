using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B4 RID: 1204
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyAbsoluteFileOffsetCommand", InputGestureText = "res:ShortCutKeyCtrlShiftA", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 150.0)]
	internal sealed class CopyAbsoluteFileOffsetContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027BC RID: 10172 RVA: 0x000A61E6 File Offset: 0x000A43E6
		private CopyAbsoluteFileOffsetContextMenuEntry() : base(HexEditorIds.CopyAbsoluteFileOffset)
		{
		}
	}
}
