using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A8 RID: 1192
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyCSharpArrayCommand", InputGestureText = "res:ShortCutKeyCtrlShiftH", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 30.0)]
	internal sealed class CopyCSharpArrayContextMenuEntry : CopyHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027AA RID: 10154 RVA: 0x000A60DB File Offset: 0x000A42DB
		private CopyCSharpArrayContextMenuEntry() : base(HexEditorIds.CopyCSharpArray)
		{
		}
	}
}
