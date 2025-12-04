using System;
using System.Collections;
using dnSpy.Contracts.Search;

namespace dnSpy.Search
{
	// Token: 0x02000228 RID: 552
	internal sealed class SearchResult_Comparer : IComparer
	{
		// Token: 0x06001243 RID: 4675 RVA: 0x00052ACC File Offset: 0x00050CCC
		public int Compare(object x, object y)
		{
			ISearchResult a = x as ISearchResult;
			ISearchResult b = y as ISearchResult;
			if (a == null)
			{
				return 1;
			}
			if (b == null)
			{
				return -1;
			}
			if (a == b)
			{
				return 0;
			}
			return a.CompareTo(b);
		}
	}
}
