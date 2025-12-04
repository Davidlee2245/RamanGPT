using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B2 RID: 1202
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 130.0)]
	internal sealed class CopyUInt64BigEndianContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027B9 RID: 10169 RVA: 0x000A61B2 File Offset: 0x000A43B2
		private CopyUInt64BigEndianContextMenuEntry() : base(HexEditorIds.CopyUInt64BigEndian)
		{
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x000A61BC File Offset: 0x000A43BC
		public override string GetHeader(HexViewContext context)
		{
			return string.Format(dnSpy_Resources.CopyDataCommand, "UInt64 (" + dnSpy_Resources.BigEndian + ")");
		}
	}
}
