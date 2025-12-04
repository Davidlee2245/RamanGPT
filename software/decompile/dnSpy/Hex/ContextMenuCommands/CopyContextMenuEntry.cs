using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A5 RID: 1189
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Header = "res:CopyCommand", Icon = "img:dnSpy.Images,Copy", InputGestureText = "res:CopyKey", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 0.0)]
	internal sealed class CopyContextMenuEntry : CopyHexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027A7 RID: 10151 RVA: 0x000A60BE File Offset: 0x000A42BE
		private CopyContextMenuEntry() : base(StandardIds.Copy)
		{
		}
	}
}
