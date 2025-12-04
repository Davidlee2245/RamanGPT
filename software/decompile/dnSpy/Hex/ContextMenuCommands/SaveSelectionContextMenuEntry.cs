using System;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.Commands;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000497 RID: 1175
	[ExportMenuItem(Header = "res:HexEditorSaveSelectionCommand", Icon = "img:dnSpy.Images,Save", InputGestureText = "res:ShortCutKeyCtrlAltS", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 100.0)]
	internal sealed class SaveSelectionContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x06002787 RID: 10119 RVA: 0x000A5E89 File Offset: 0x000A4089
		private SaveSelectionContextMenuEntry() : base(HexCommandIds.SaveSelection)
		{
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x000A5E93 File Offset: 0x000A4093
		public override bool IsEnabled(HexViewContext context)
		{
			return !context.HexView.Selection.IsEmpty;
		}
	}
}
