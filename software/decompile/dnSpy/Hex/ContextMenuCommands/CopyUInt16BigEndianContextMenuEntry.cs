using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004AE RID: 1198
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 90.0)]
	internal sealed class CopyUInt16BigEndianContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027B1 RID: 10161 RVA: 0x000A6128 File Offset: 0x000A4328
		private CopyUInt16BigEndianContextMenuEntry() : base(HexEditorIds.CopyUInt16BigEndian)
		{
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x000A6132 File Offset: 0x000A4332
		public override string GetHeader(HexViewContext context)
		{
			return string.Format(dnSpy_Resources.CopyDataCommand, "UInt16 (" + dnSpy_Resources.BigEndian + ")");
		}
	}
}
