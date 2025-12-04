using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A9 RID: 1193
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyVisualBasicArrayCommand", InputGestureText = "res:ShortCutKeyCtrlShiftB", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 40.0)]
	internal sealed class CopyVisualBasicArrayContextMenuEntry : CopyHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027AB RID: 10155 RVA: 0x000A60E5 File Offset: 0x000A42E5
		private CopyVisualBasicArrayContextMenuEntry() : base(HexEditorIds.CopyVisualBasicArray)
		{
		}
	}
}
