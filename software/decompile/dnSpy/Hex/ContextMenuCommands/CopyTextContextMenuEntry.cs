using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004AA RID: 1194
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyTextCommand", InputGestureText = "res:ShortCutKeyCtrlShiftC", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 50.0)]
	internal sealed class CopyTextContextMenuEntry : CopyHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027AC RID: 10156 RVA: 0x000A60EF File Offset: 0x000A42EF
		private CopyTextContextMenuEntry() : base(HexEditorIds.CopyText)
		{
		}
	}
}
