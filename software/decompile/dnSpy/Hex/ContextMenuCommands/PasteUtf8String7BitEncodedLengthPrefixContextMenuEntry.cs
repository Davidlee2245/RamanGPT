using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004BA RID: 1210
	[ExportMenuItem(OwnerGuid = "48DD26BA-2A11-444C-BE29-355BFA72C97D", Header = "res:PasteUTF8AndLength7Command", InputGestureText = "res:ShortCutKeyCtrlKCtrl8", Group = "0,4EA9BCF4-A2E1-4D46-B17F-B61787CEF6FF", Order = 20.0)]
	internal sealed class PasteUtf8String7BitEncodedLengthPrefixContextMenuEntry : PasteHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027C6 RID: 10182 RVA: 0x000A6251 File Offset: 0x000A4451
		private PasteUtf8String7BitEncodedLengthPrefixContextMenuEntry() : base(HexEditorIds.PasteUtf8String7BitEncodedLengthPrefix)
		{
		}
	}
}
