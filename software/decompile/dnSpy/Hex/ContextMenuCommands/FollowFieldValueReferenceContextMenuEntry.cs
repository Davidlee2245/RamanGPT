using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000496 RID: 1174
	[ExportMenuItem(Header = "res:HexFollowFieldValueReference", InputGestureText = "res:ShortCutKeyCtrlF12", Group = "0,261BB98C-6C43-4258-9C4E-7A3702298DE0", Order = 30.0)]
	internal sealed class FollowFieldValueReferenceContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x06002786 RID: 10118 RVA: 0x000A5E7F File Offset: 0x000A407F
		private FollowFieldValueReferenceContextMenuEntry() : base(HexEditorIds.FollowFieldValueReference)
		{
		}
	}
}
