using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B5 RID: 1205
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyRVACommand", InputGestureText = "res:ShortCutKeyCtrlShiftR", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 160.0)]
	internal sealed class CopyRVAContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027BD RID: 10173 RVA: 0x000A61F0 File Offset: 0x000A43F0
		private CopyRVAContextMenuEntry() : base(HexEditorIds.CopyRVA)
		{
		}
	}
}
