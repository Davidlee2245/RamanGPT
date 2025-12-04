using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x0200049A RID: 1178
	[ExportMenuItem(Icon = "img:dnSpy.Images,Cancel", InputGestureText = "res:ShortCutKeyDelete", Group = "1000,63AE7AC9-B507-4474-9BB3-9B64B2036D34", Order = 0.0)]
	internal sealed class DeleteContextMenuEntry : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x0600278D RID: 10125 RVA: 0x000A5F08 File Offset: 0x000A4108
		private DeleteContextMenuEntry() : base(HexEditorIds.DELETE)
		{
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x000A5F11 File Offset: 0x000A4111
		public override bool IsVisible(HexViewContext context)
		{
			return !base.IsReadOnly(context) && base.IsVisible(context);
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x000A5F25 File Offset: 0x000A4125
		public override string GetHeader(HexViewContext context)
		{
			if (context.HexView.Selection.IsEmpty)
			{
				return dnSpy_Resources.ClearByteCommand;
			}
			return dnSpy_Resources.ClearSelectedBytesCommand;
		}
	}
}
