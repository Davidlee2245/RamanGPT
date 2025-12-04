using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000498 RID: 1176
	[ExportMenuItem(Header = "res:ShowOnlySelectedBytesCommand", InputGestureText = "res:ShortCutKeyCtrlD", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 200.0)]
	internal sealed class ShowOnlySelectedBytesContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x06002789 RID: 10121 RVA: 0x000A5EA8 File Offset: 0x000A40A8
		private ShowOnlySelectedBytesContextMenuEntry() : base(HexEditorIds.ShowOnlySelectedBytes)
		{
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x000A5EB2 File Offset: 0x000A40B2
		public override bool IsVisible(HexViewContext context)
		{
			return !context.HexView.Selection.IsEmpty;
		}
	}
}
