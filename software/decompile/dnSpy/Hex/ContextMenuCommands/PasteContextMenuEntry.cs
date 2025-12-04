using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B8 RID: 1208
	[ExportMenuItem(OwnerGuid = "48DD26BA-2A11-444C-BE29-355BFA72C97D", Header = "res:PasteCommand", Icon = "img:dnSpy.Images,Paste", InputGestureText = "res:ShortCutKeyCtrlV", Group = "0,4EA9BCF4-A2E1-4D46-B17F-B61787CEF6FF", Order = 0.0)]
	internal sealed class PasteContextMenuEntry : PasteHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027C4 RID: 10180 RVA: 0x000A623E File Offset: 0x000A443E
		private PasteContextMenuEntry() : base(StandardIds.Paste)
		{
		}
	}
}
