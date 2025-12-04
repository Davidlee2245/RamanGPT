using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B9 RID: 1209
	[ExportMenuItem(OwnerGuid = "48DD26BA-2A11-444C-BE29-355BFA72C97D", Header = "res:PasteUTF8Command", InputGestureText = "res:ShortCutKeyCtrl8", Group = "0,4EA9BCF4-A2E1-4D46-B17F-B61787CEF6FF", Order = 10.0)]
	internal sealed class PasteUtf8StringContextMenuEntry : PasteHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027C5 RID: 10181 RVA: 0x000A6247 File Offset: 0x000A4447
		private PasteUtf8StringContextMenuEntry() : base(HexEditorIds.PasteUtf8String)
		{
		}
	}
}
