using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C0 RID: 1216
	[ExportMenuItem(OwnerGuid = "2DD0F02F-8DB4-40AF-A03A-1EE06849FEEA", Header = "res:HexEditorSelectFileCommand", InputGestureText = "res:ShortCutKeyCtrlECtrlF", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 10.0)]
	internal sealed class SelectFileContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027CD RID: 10189 RVA: 0x000A628D File Offset: 0x000A448D
		private SelectFileContextMenuEntry() : base(HexEditorIds.SelectFile)
		{
		}
	}
}
