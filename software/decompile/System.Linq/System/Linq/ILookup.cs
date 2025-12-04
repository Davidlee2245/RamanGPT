using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Linq
{
	// Token: 0x02000059 RID: 89
	[NullableContext(1)]
	public interface ILookup<[Nullable(2)] TKey, [Nullable(2)] TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000398 RID: 920
		int Count { get; }

		// Token: 0x1700005F RID: 95
		IEnumerable<TElement> this[TKey key]
		{
			get;
		}

		// Token: 0x0600039A RID: 922
		bool Contains(TKey key);
	}
}
