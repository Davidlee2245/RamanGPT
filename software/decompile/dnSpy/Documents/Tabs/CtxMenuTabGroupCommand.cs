using System;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B6 RID: 1462
	internal abstract class CtxMenuTabGroupCommand : MenuItemBase<TabGroupContext>
	{
		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06002DDC RID: 11740 RVA: 0x000BB34D File Offset: 0x000B954D
		protected sealed override object CachedContextKey
		{
			get
			{
				return CtxMenuTabGroupCommand.ContextKey;
			}
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000BB354 File Offset: 0x000B9554
		protected sealed override TabGroupContext CreateContext(IMenuItemContext context)
		{
			return this.CreateContextInternal(context);
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x000BB35D File Offset: 0x000B955D
		protected CtxMenuTabGroupCommand(IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x000BB36C File Offset: 0x000B956C
		private TabGroupContext CreateContextInternal(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TABCONTROL_GUID))
			{
				return null;
			}
			ITabGroup tabGroup = context.Find<ITabGroup>();
			if (tabGroup == null || !this.documentTabService.Owns(tabGroup))
			{
				return null;
			}
			return new TabGroupContext(tabGroup);
		}

		// Token: 0x040011BA RID: 4538
		private static readonly object ContextKey = new object();

		// Token: 0x040011BB RID: 4539
		protected readonly IDocumentTabService documentTabService;
	}
}
