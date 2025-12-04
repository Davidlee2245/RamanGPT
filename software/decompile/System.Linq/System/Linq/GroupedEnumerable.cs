using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000044 RID: 68
	internal sealed class GroupedEnumerable<TSource, TKey, TElement> : IIListProvider<IGrouping<TKey, TElement>>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x060002FE RID: 766 RVA: 0x000152FC File Offset: 0x000142FC
		public IGrouping<TKey, TElement>[] ToArray()
		{
			IIListProvider<IGrouping<TKey, TElement>> iilistProvider = Lookup<TKey, TElement>.Create<TSource>(this._source, this._keySelector, this._elementSelector, this._comparer);
			return iilistProvider.ToArray();
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00015330 File Offset: 0x00014330
		public List<IGrouping<TKey, TElement>> ToList()
		{
			IIListProvider<IGrouping<TKey, TElement>> iilistProvider = Lookup<TKey, TElement>.Create<TSource>(this._source, this._keySelector, this._elementSelector, this._comparer);
			return iilistProvider.ToList();
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00015361 File Offset: 0x00014361
		public int GetCount(bool onlyIfCheap)
		{
			if (!onlyIfCheap)
			{
				return Lookup<TKey, TElement>.Create<TSource>(this._source, this._keySelector, this._elementSelector, this._comparer).Count;
			}
			return -1;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001538C File Offset: 0x0001438C
		public GroupedEnumerable(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (keySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.keySelector);
			}
			if (elementSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.elementSelector);
			}
			this._source = source;
			this._keySelector = keySelector;
			this._elementSelector = elementSelector;
			this._comparer = comparer;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x000153D9 File Offset: 0x000143D9
		public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
		{
			return Lookup<TKey, TElement>.Create<TSource>(this._source, this._keySelector, this._elementSelector, this._comparer).GetEnumerator();
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000153FD File Offset: 0x000143FD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400013D RID: 317
		private readonly IEnumerable<TSource> _source;

		// Token: 0x0400013E RID: 318
		private readonly Func<TSource, TKey> _keySelector;

		// Token: 0x0400013F RID: 319
		private readonly Func<TSource, TElement> _elementSelector;

		// Token: 0x04000140 RID: 320
		private readonly IEqualityComparer<TKey> _comparer;
	}
}
