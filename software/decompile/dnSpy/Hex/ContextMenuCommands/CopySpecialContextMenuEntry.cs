using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A3 RID: 1187
	[ExportMenuItem(Header = "res:CopySpecialCommand", Icon = "img:dnSpy.Images,Copy", Guid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Group = "99000,34DCFAE6-7D6A-428A-8E71-5151616A08A3", Order = 0.0)]
	internal sealed class CopySpecialContextMenuEntry : HexViewCommandTargetMenuItemBase2
	{
		// Token: 0x060027A2 RID: 10146 RVA: 0x000A608D File Offset: 0x000A428D
		public override void Execute(HexViewContext context)
		{
		}
	}
}
