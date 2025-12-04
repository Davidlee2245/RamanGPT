using System;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.Commands;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A2 RID: 1186
	[ExportMenuItem(Header = "res:HexEditorSettingsCommand", Icon = "img:dnSpy.Images,Settings", Group = "100000,0794156A-1EDE-45EC-9C41-48E27DE14085", Order = 1000000.0)]
	internal sealed class EditLocalSettingsContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027A1 RID: 10145 RVA: 0x000A6083 File Offset: 0x000A4283
		private EditLocalSettingsContextMenuEntry() : base(HexCommandIds.EditLocalSettings)
		{
		}
	}
}
