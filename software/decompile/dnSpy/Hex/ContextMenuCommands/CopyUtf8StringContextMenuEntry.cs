using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A6 RID: 1190
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyUTF8StringCommand", InputGestureText = "res:ShortCutKeyCtrlShift8", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 10.0)]
	internal sealed class CopyUtf8StringContextMenuEntry : CopyHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027A8 RID: 10152 RVA: 0x000A60C7 File Offset: 0x000A42C7
		private CopyUtf8StringContextMenuEntry() : base(HexEditorIds.CopyUtf8String)
		{
		}
	}
}
