using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004BB RID: 1211
	[ExportMenuItem(OwnerGuid = "48DD26BA-2A11-444C-BE29-355BFA72C97D", Header = "res:PasteUnicodeCommand", InputGestureText = "res:ShortCutKeyCtrlU", Group = "0,4EA9BCF4-A2E1-4D46-B17F-B61787CEF6FF", Order = 30.0)]
	internal sealed class PasteUnicodeStringContextMenuEntry : PasteHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027C7 RID: 10183 RVA: 0x000A625B File Offset: 0x000A445B
		private PasteUnicodeStringContextMenuEntry() : base(HexEditorIds.PasteUnicodeString)
		{
		}
	}
}
