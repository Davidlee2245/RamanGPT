using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004BE RID: 1214
	[ExportMenuItem(Header = "res:SelectSpecialCommand", Icon = "img:dnSpy.Images,Select", Guid = "2DD0F02F-8DB4-40AF-A03A-1EE06849FEEA", Group = "99000,34DCFAE6-7D6A-428A-8E71-5151616A08A3", Order = 10.0)]
	internal sealed class SelectSpecialContextMenuEntry : HexViewCommandTargetMenuItemBase2
	{
		// Token: 0x060027CA RID: 10186 RVA: 0x000A6279 File Offset: 0x000A4479
		public override void Execute(HexViewContext context)
		{
		}
	}
}
