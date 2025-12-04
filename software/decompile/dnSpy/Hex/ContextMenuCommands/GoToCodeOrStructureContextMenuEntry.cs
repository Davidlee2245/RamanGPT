using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000495 RID: 1173
	[ExportMenuItem(Header = "res:HexGoToCodeOrStructure", InputGestureText = "res:ShortCutKeyF12", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 20.0)]
	internal sealed class GoToCodeOrStructureContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x06002785 RID: 10117 RVA: 0x000A5E75 File Offset: 0x000A4075
		private GoToCodeOrStructureContextMenuEntry() : base(HexEditorIds.GoToCodeOrStructure)
		{
		}
	}
}
