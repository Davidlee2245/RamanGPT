using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A7 RID: 1191
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyUnicodeStringCommand", InputGestureText = "res:ShortCutKeyCtrlShiftU", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 20.0)]
	internal sealed class CopyUnicodeStringContextMenuEntry : CopyHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027A9 RID: 10153 RVA: 0x000A60D1 File Offset: 0x000A42D1
		private CopyUnicodeStringContextMenuEntry() : base(HexEditorIds.CopyUnicodeString)
		{
		}
	}
}
