using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200004E RID: 78
	internal readonly struct Buffer<TElement>
	{
		// Token: 0x0600036B RID: 875 RVA: 0x000164C8 File Offset: 0x000154C8
		internal Buffer(IEnumerable<TElement> source)
		{
			IIListProvider<TElement> iilistProvider = source as IIListProvider<TElement>;
			if (iilistProvider != null)
			{
				TElement[] array = iilistProvider.ToArray();
				this._items = array;
				this._count = array.Length;
				return;
			}
			this._items = EnumerableHelpers.ToArray<TElement>(source, out this._count);
		}

		// Token: 0x04000165 RID: 357
		internal readonly TElement[] _items;

		// Token: 0x04000166 RID: 358
		internal readonly int _count;
	}
}
