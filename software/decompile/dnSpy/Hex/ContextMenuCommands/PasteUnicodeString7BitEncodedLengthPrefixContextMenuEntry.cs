using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004BC RID: 1212
	[ExportMenuItem(OwnerGuid = "48DD26BA-2A11-444C-BE29-355BFA72C97D", Header = "res:PasteUnicodeAndLength7Command", InputGestureText = "res:ShortCutKeyCtrlKCtrlU", Group = "0,4EA9BCF4-A2E1-4D46-B17F-B61787CEF6FF", Order = 40.0)]
	internal sealed class PasteUnicodeString7BitEncodedLengthPrefixContextMenuEntry : PasteHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027C8 RID: 10184 RVA: 0x000A6265 File Offset: 0x000A4465
		private PasteUnicodeString7BitEncodedLengthPrefixContextMenuEntry() : base(HexEditorIds.PasteUnicodeString7BitEncodedLengthPrefix)
		{
		}
	}
}
