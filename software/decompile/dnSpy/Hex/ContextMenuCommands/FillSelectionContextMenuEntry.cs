using System;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.Commands;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x0200049B RID: 1179
	[ExportMenuItem(Header = "res:FillSelectionCommand", Icon = "img:dnSpy.Images,Fill", Group = "1000,63AE7AC9-B507-4474-9BB3-9B64B2036D34", Order = 10.0)]
	internal sealed class FillSelectionContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x06002790 RID: 10128 RVA: 0x000A5F44 File Offset: 0x000A4144
		private FillSelectionContextMenuEntry() : base(HexCommandIds.FillSelection)
		{
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x000A5F4E File Offset: 0x000A414E
		public override bool IsVisible(HexViewContext context)
		{
			return !base.IsReadOnly(context) && base.IsVisible(context);
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x000A5F62 File Offset: 0x000A4162
		public override bool IsEnabled(HexViewContext context)
		{
			return !context.HexView.Selection.IsEmpty;
		}
	}
}
