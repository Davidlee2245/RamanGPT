using System;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005CB RID: 1483
	internal abstract class MenuTabGroupCommand : MenuItemBase<MenuTabGroupContext>
	{
		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x000BB76A File Offset: 0x000B996A
		protected sealed override object CachedContextKey
		{
			get
			{
				return MenuTabGroupCommand.ContextKey;
			}
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x000BB774 File Offset: 0x000B9974
		protected sealed override MenuTabGroupContext CreateContext(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid("5904BD1D-1EF3-424F-B531-FE6BCF2FC9D4"))
			{
				return null;
			}
			return new MenuTabGroupContext(this.documentTabService.TabGroupService);
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x000BB7B2 File Offset: 0x000B99B2
		protected MenuTabGroupCommand(IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
		}

		// Token: 0x040011BF RID: 4543
		private static readonly object ContextKey = new object();

		// Token: 0x040011C0 RID: 4544
		protected readonly IDocumentTabService documentTabService;
	}
}
