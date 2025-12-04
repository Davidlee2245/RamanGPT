using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.Search
{
	// Token: 0x02000232 RID: 562
	[Export(typeof(IToolWindowContentProvider))]
	internal sealed class SearchToolWindowContentProvider : IToolWindowContentProvider
	{
		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x00053BB8 File Offset: 0x00051DB8
		private SearchToolWindowContent SearchToolWindowContent
		{
			get
			{
				SearchToolWindowContent result;
				if ((result = this.searchToolWindowContent) == null)
				{
					result = (this.searchToolWindowContent = new SearchToolWindowContent(this.searchService));
				}
				return result;
			}
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00053BE3 File Offset: 0x00051DE3
		[ImportingConstructor]
		private SearchToolWindowContentProvider(Lazy<ISearchService> searchService)
		{
			this.searchService = searchService;
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x00053BF2 File Offset: 0x00051DF2
		public IEnumerable<ToolWindowContentInfo> ContentInfos
		{
			get
			{
				yield return new ToolWindowContentInfo(SearchToolWindowContent.THE_GUID, AppToolWindowLocation.DefaultHorizontal, AppToolWindowConstants.DEFAULT_CONTENT_ORDER_TOP_SEARCH, false);
				yield break;
			}
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00053BFB File Offset: 0x00051DFB
		public ToolWindowContent GetOrCreate(Guid guid)
		{
			if (guid == SearchToolWindowContent.THE_GUID)
			{
				return this.SearchToolWindowContent;
			}
			return null;
		}

		// Token: 0x040007DA RID: 2010
		private readonly Lazy<ISearchService> searchService;

		// Token: 0x040007DB RID: 2011
		private SearchToolWindowContent searchToolWindowContent;
	}
}
