using System;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.MainApp
{
	// Token: 0x02000291 RID: 657
	internal abstract class CtxMenuToolWindowGroupCommand : MenuItemBase<ToolWindowGroupContext>
	{
		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x0600175A RID: 5978 RVA: 0x0005D9FB File Offset: 0x0005BBFB
		protected sealed override object CachedContextKey
		{
			get
			{
				return CtxMenuToolWindowGroupCommand.ContextKey;
			}
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x0005DA02 File Offset: 0x0005BC02
		protected sealed override ToolWindowGroupContext CreateContext(IMenuItemContext context)
		{
			return this.CreateContextInternal(context);
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x0005DA0B File Offset: 0x0005BC0B
		protected CtxMenuToolWindowGroupCommand(IDsToolWindowService toolWindowService)
		{
			this.toolWindowService = toolWindowService;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0005DA1C File Offset: 0x0005BC1C
		protected ToolWindowGroupContext CreateContextInternal(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_TOOLWINDOW_TABCONTROL_GUID))
			{
				return null;
			}
			IToolWindowGroup twg = context.Find<IToolWindowGroup>();
			if (twg == null || !this.toolWindowService.Owns(twg))
			{
				return null;
			}
			return new ToolWindowGroupContext(this.toolWindowService, twg);
		}

		// Token: 0x040008D5 RID: 2261
		private static readonly object ContextKey = new object();

		// Token: 0x040008D6 RID: 2262
		private readonly IDsToolWindowService toolWindowService;
	}
}
