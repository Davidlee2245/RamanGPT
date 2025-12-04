using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B3 RID: 1203
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyFileOffsetCommand", InputGestureText = "res:ShortCutKeyCtrlShiftO", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 140.0)]
	internal sealed class CopyFileOffsetContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027BB RID: 10171 RVA: 0x000A61DC File Offset: 0x000A43DC
		private CopyFileOffsetContextMenuEntry() : base(HexEditorIds.CopyFileOffset)
		{
		}
	}
}
