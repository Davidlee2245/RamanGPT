using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B6 RID: 1206
	[ExportMenuItem(Header = "res:PasteSpecialCommand", Icon = "img:dnSpy.Images,Paste", Guid = "48DD26BA-2A11-444C-BE29-355BFA72C97D", Group = "99000,34DCFAE6-7D6A-428A-8E71-5151616A08A3", Order = 10.0)]
	internal sealed class PasteSpecialContextMenuEntry : HexViewCommandTargetMenuItemBase2
	{
		// Token: 0x060027BE RID: 10174 RVA: 0x000A61FA File Offset: 0x000A43FA
		public override bool IsVisible(HexViewContext context)
		{
			return !base.IsReadOnly(context) && base.IsVisible(context);
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x000A620E File Offset: 0x000A440E
		public override void Execute(HexViewContext context)
		{
		}
	}
}
