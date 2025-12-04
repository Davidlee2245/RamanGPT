using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000045 RID: 69
	internal sealed class GroupedEnumerable<TSource, TKey> : IIListProvider<IGrouping<TKey, TSource>>, IEnumerable<IGrouping<TKey, TSource>>, IEnumerable
	{
		// Token: 0x06000304 RID: 772 RVA: 0x00015408 File Offset: 0x00014408
		public IGrouping<TKey, TSource>[] ToArray()
		{
			IIListProvider<IGrouping<TKey, TSource>> iilistProvider = Lookup<TKey, TSource>.Create(this._source, this._keySelector, this._comparer);
			return iilistProvider.ToArray();
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00015434 File Offset: 0x00014434
		public List<IGrouping<TKey, TSource>> ToList()
		{
			IIListProvider<IGrouping<TKey, TSource>> iilistProvider = Lookup<TKey, TSource>.Create(this._source, this._keySelector, this._comparer);
			return iilistProvider.ToList();
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0001545F File Offset: 0x0001445F
		public int GetCount(bool onlyIfCheap)
		{
			if (!onlyIfCheap)
			{
				return Lookup<TKey, TSource>.Create(this._source, this._keySelector, this._comparer).Count;
			}
			return -1;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00015482 File Offset: 0x00014482
		public GroupedEnumerable(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (keySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.keySelector);
			}
			this._source = source;
			this._keySelector = keySelector;
			this._comparer = comparer;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000154B3 File Offset: 0x000144B3
		public IEnumerator<IGrouping<TKey, TSource>> GetEnumerator()
		{
			return Lookup<TKey, TSource>.Create(this._source, this._keySelector, this._comparer).GetEnumerator();
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000154D1 File Offset: 0x000144D1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000141 RID: 321
		private readonly IEnumerable<TSource> _source;

		// Token: 0x04000142 RID: 322
		private readonly Func<TSource, TKey> _keySelector;

		// Token: 0x04000143 RID: 323
		private readonly IEqualityComparer<TKey> _comparer;
	}
}
