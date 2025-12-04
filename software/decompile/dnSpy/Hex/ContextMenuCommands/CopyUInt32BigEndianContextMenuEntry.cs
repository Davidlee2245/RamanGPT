using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B0 RID: 1200
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 110.0)]
	internal sealed class CopyUInt32BigEndianContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027B5 RID: 10165 RVA: 0x000A616D File Offset: 0x000A436D
		private CopyUInt32BigEndianContextMenuEntry() : base(HexEditorIds.CopyUInt32BigEndian)
		{
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x000A6177 File Offset: 0x000A4377
		public override string GetHeader(HexViewContext context)
		{
			return string.Format(dnSpy_Resources.CopyDataCommand, "UInt32 (" + dnSpy_Resources.BigEndian + ")");
		}
	}
}
