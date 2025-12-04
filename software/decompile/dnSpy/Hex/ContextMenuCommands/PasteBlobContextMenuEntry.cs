using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004BD RID: 1213
	[ExportMenuItem(OwnerGuid = "48DD26BA-2A11-444C-BE29-355BFA72C97D", Header = "res:PasteDotNetMetaDataBlobCommand", InputGestureText = "res:ShortCutKeyCtrlB", Group = "0,4EA9BCF4-A2E1-4D46-B17F-B61787CEF6FF", Order = 50.0)]
	internal sealed class PasteBlobContextMenuEntry : PasteHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027C9 RID: 10185 RVA: 0x000A626F File Offset: 0x000A446F
		private PasteBlobContextMenuEntry() : base(HexEditorIds.PasteBlob)
		{
		}
	}
}
