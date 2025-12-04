using System;
using dnSpy.Contracts.Command;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004A4 RID: 1188
	internal abstract class CopyHexViewCommandTargetMenuItemBase : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027A4 RID: 10148 RVA: 0x000A6097 File Offset: 0x000A4297
		protected CopyHexViewCommandTargetMenuItemBase(StandardIds cmdId) : base(cmdId)
		{
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x000A60A0 File Offset: 0x000A42A0
		protected CopyHexViewCommandTargetMenuItemBase(HexEditorIds cmdId) : base(cmdId)
		{
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x000A60A9 File Offset: 0x000A42A9
		public override bool IsEnabled(HexViewContext context)
		{
			return !context.HexView.Selection.IsEmpty;
		}
	}
}
