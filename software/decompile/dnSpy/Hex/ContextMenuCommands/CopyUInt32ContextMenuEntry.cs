using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004AF RID: 1199
	[ExportMenuItem(OwnerGuid = "D7D8B565-DC1A-411C-B236-480A2953F82E", InputGestureText = "res:ShortCutKeyCtrlShiftQ", Group = "0,9BD31DFF-6415-46C5-87B9-84B082F41C0F", Order = 100.0)]
	internal sealed class CopyUInt32ContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027B3 RID: 10163 RVA: 0x000A6152 File Offset: 0x000A4352
		private CopyUInt32ContextMenuEntry() : base(HexEditorIds.CopyUInt32)
		{
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x000A615C File Offset: 0x000A435C
		public override string GetHeader(HexViewContext context)
		{
			return string.Format(dnSpy_Resources.CopyDataCommand, "UInt32");
		}
	}
}
