using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004AC RID: 1196
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyValueCommand", InputGestureText = "res:ShortCutKeyCtrlShiftV", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 70.0)]
	internal sealed class CopyValueContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027AE RID: 10158 RVA: 0x000A6103 File Offset: 0x000A4303
		private CopyValueContextMenuEntry() : base(HexEditorIds.CopyValue)
		{
		}
	}
}
