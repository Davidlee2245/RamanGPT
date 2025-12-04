using System;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Search;

namespace dnSpy.Search
{
	// Token: 0x02000215 RID: 533
	internal abstract class OpenReferenceCtxMenuCommandBase : MenuItemBase
	{
		// Token: 0x060011A6 RID: 4518 RVA: 0x0004E116 File Offset: 0x0004C316
		protected OpenReferenceCtxMenuCommandBase(Lazy<ISearchService> searchService, bool newTab)
		{
			this.searchService = searchService;
			this.newTab = newTab;
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0004E12C File Offset: 0x0004C32C
		public override void Execute(IMenuItemContext context)
		{
			ISearchResult res = this.GetReference(context);
			if (res == null)
			{
				return;
			}
			this.searchService.Value.FollowResult(res, this.newTab);
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0004E15C File Offset: 0x0004C35C
		public override bool IsVisible(IMenuItemContext context)
		{
			return this.GetReference(context) != null;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0004E168 File Offset: 0x0004C368
		private ISearchResult GetReference(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_SEARCH_GUID))
			{
				return null;
			}
			return context.Find<ISearchResult>();
		}

		// Token: 0x04000778 RID: 1912
		private readonly Lazy<ISearchService> searchService;

		// Token: 0x04000779 RID: 1913
		private readonly bool newTab;
	}
}
