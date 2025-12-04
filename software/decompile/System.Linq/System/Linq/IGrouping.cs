using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Linq
{
	// Token: 0x02000054 RID: 84
	[NullableContext(1)]
	public interface IGrouping<[Nullable(2)] out TKey, [Nullable(2)] out TElement> : IEnumerable<!1>, IEnumerable
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000377 RID: 887
		TKey Key { get; }
	}
}
