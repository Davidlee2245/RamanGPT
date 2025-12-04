using System;
using dnSpy.Contracts.Command;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004B7 RID: 1207
	internal abstract class PasteHexViewCommandTargetMenuItemBase : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x060027C1 RID: 10177 RVA: 0x000A6218 File Offset: 0x000A4418
		protected PasteHexViewCommandTargetMenuItemBase(StandardIds cmdId) : base(cmdId)
		{
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x000A6221 File Offset: 0x000A4421
		protected PasteHexViewCommandTargetMenuItemBase(HexEditorIds cmdId) : base(cmdId)
		{
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x000A622A File Offset: 0x000A442A
		public override bool IsVisible(HexViewContext context)
		{
			return !base.IsReadOnly(context) && base.IsVisible(context);
		}
	}
}
