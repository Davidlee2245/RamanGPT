using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004AD RID: 1197
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 80.0)]
	internal sealed class CopyUInt16ContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027AF RID: 10159 RVA: 0x000A610D File Offset: 0x000A430D
		private CopyUInt16ContextMenuEntry() : base(HexEditorIds.CopyUInt16)
		{
		}

		// Token: 0x060027B0 RID: 10160 RVA: 0x000A6117 File Offset: 0x000A4317
		public override string GetHeader(HexViewContext context)
		{
			return string.Format(dnSpy_Resources.CopyDataCommand, "UInt16");
		}
	}
}
