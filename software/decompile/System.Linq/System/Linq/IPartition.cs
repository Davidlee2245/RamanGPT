using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000058 RID: 88
	internal interface IPartition<TElement> : IIListProvider<TElement>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06000393 RID: 915
		IPartition<TElement> Skip(int count);

		// Token: 0x06000394 RID: 916
		IPartition<TElement> Take(int count);

		// Token: 0x06000395 RID: 917
		TElement TryGetElementAt(int index, out bool found);

		// Token: 0x06000396 RID: 918
		TElement TryGetFirst(out bool found);

		// Token: 0x06000397 RID: 919
		TElement TryGetLast(out bool found);
	}
}
