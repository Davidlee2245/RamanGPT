using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Linq
{
	// Token: 0x0200005A RID: 90
	public interface IOrderedEnumerable<[Nullable(2)] out TElement> : IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x0600039B RID: 923
		[NullableContext(1)]
		IOrderedEnumerable<TElement> CreateOrderedEnumerable<[Nullable(2)] TKey>(Func<TElement, TKey> keySelector, [Nullable(new byte[]
		{
			2,
			1
		})] IComparer<TKey> comparer, bool descending);
	}
}
