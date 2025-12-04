using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004AB RID: 1195
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyOffsetCommand", InputGestureText = "res:ShortCutKeyCtrlAltO", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 60.0)]
	internal sealed class CopyOffsetContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027AD RID: 10157 RVA: 0x000A60F9 File Offset: 0x000A42F9
		private CopyOffsetContextMenuEntry() : base(HexEditorIds.CopyOffset)
		{
		}
	}
}
