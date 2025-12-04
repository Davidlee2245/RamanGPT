using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.Commands;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000491 RID: 1169
	internal abstract class HexViewCommandTargetMenuItemBase : CommandTargetMenuItemBase<HexViewContext>
	{
		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002777 RID: 10103 RVA: 0x000A5DAC File Offset: 0x000A3FAC
		protected sealed override object CachedContextKey
		{
			get
			{
				return HexViewCommandTargetMenuItemBase.ContextKey;
			}
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x000A5DB3 File Offset: 0x000A3FB3
		protected HexViewCommandTargetMenuItemBase(StandardIds cmdId) : base(CommandConstants.StandardGroup, (int)cmdId)
		{
		}

		// Token: 0x06002779 RID: 10105 RVA: 0x000A5DC1 File Offset: 0x000A3FC1
		protected HexViewCommandTargetMenuItemBase(HexCommandIds cmdId) : base(HexCommandConstants.HexCommandGroup, (int)cmdId)
		{
		}

		// Token: 0x0600277A RID: 10106 RVA: 0x000A5DCF File Offset: 0x000A3FCF
		protected HexViewCommandTargetMenuItemBase(HexEditorIds cmdId) : base(CommandConstants.HexEditorGroup, (int)cmdId)
		{
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x000A5DDD File Offset: 0x000A3FDD
		protected HexViewCommandTargetMenuItemBase(Guid guid, int cmdId) : base(guid, cmdId)
		{
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x000A5DE8 File Offset: 0x000A3FE8
		protected override HexViewContext CreateContext(IMenuItemContext context)
		{
			HexView hexView = context.Find<HexView>();
			if (hexView == null)
			{
				return null;
			}
			return new HexViewContext(hexView);
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x000A5E07 File Offset: 0x000A4007
		protected override ICommandTarget GetCommandTarget(HexViewContext context)
		{
			return context.HexView.CommandTarget;
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x000A5E14 File Offset: 0x000A4014
		protected bool IsReadOnly(HexViewContext context)
		{
			return context.HexView.Buffer.IsReadOnly || context.HexView.Options.DoesViewProhibitUserInput();
		}

		// Token: 0x04000F40 RID: 3904
		private static readonly object ContextKey = new object();
	}
}
