using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000057 RID: 87
	internal interface IIListProvider<TElement> : IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06000390 RID: 912
		TElement[] ToArray();

		// Token: 0x06000391 RID: 913
		List<TElement> ToList();

		// Token: 0x06000392 RID: 914
		int GetCount(bool onlyIfCheap);
	}
}
