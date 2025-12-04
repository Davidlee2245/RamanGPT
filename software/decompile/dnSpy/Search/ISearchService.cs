using System;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Search;

namespace dnSpy.Search
{
	// Token: 0x0200022D RID: 557
	internal interface ISearchService : IUIObjectProvider
	{
		// Token: 0x06001271 RID: 4721
		void OnShow();

		// Token: 0x06001272 RID: 4722
		void OnClose();

		// Token: 0x06001273 RID: 4723
		void Focus();

		// Token: 0x06001274 RID: 4724
		void FollowResult(ISearchResult searchResult, bool newTab);

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001275 RID: 4725
		// (set) Token: 0x06001276 RID: 4726
		SearchLocation SearchLocation { get; set; }

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001277 RID: 4727
		// (set) Token: 0x06001278 RID: 4728
		SearchType SearchType { get; set; }

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001279 RID: 4729
		// (set) Token: 0x0600127A RID: 4730
		string SearchText { get; set; }
	}
}
