using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000499 RID: 1177
	[ExportMenuItem(Header = "res:ShowAllBytesCommand", InputGestureText = "res:ShortCutKeyCtrlShiftD", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 210.0)]
	internal sealed class ShowAllBytesContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x0600278B RID: 10123 RVA: 0x000A5EC7 File Offset: 0x000A40C7
		private ShowAllBytesContextMenuEntry() : base(HexEditorIds.ShowAllBytes)
		{
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x000A5ED1 File Offset: 0x000A40D1
		public override bool IsVisible(HexViewContext context)
		{
			return context.HexView.BufferLines.BufferSpan != new HexBufferSpan(context.HexView.Buffer, context.HexView.Buffer.Span);
		}
	}
}
