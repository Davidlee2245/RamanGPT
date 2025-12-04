using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C3 RID: 1219
	[ExportMenuItem(Header = "res:Refresh", Icon = "img:dnSpy.Images,Refresh", InputGestureText = "res:ShortCutKeyF5", Group = "10000,73D6E16B-6AF4-4F6D-8515-6D63ECDBFA3F", Order = 1000.0)]
	internal sealed class RefreshContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027D0 RID: 10192 RVA: 0x000A62AB File Offset: 0x000A44AB
		private RefreshContextMenuEntry() : base(HexEditorIds.Refresh)
		{
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x000A62B5 File Offset: 0x000A44B5
		public override bool IsVisible(HexViewContext context)
		{
			return context.HexView.Buffer.IsVolatile;
		}
	}
}
