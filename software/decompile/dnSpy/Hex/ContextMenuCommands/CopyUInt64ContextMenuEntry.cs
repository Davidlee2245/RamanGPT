using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B1 RID: 1201
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 120.0)]
	internal sealed class CopyUInt64ContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027B7 RID: 10167 RVA: 0x000A6197 File Offset: 0x000A4397
		private CopyUInt64ContextMenuEntry() : base(HexEditorIds.CopyUInt64)
		{
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x000A61A1 File Offset: 0x000A43A1
		public override string GetHeader(HexViewContext context)
		{
			return string.Format(dnSpy_Resources.CopyDataCommand, "UInt64");
		}
	}
}
