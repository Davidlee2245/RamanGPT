using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000043 RID: 67
	internal sealed class GroupedResultEnumerable<TSource, TKey, TResult> : IIListProvider<TResult>, IEnumerable<!2>, IEnumerable
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x00015200 File Offset: 0x00014200
		public TResult[] ToArray()
		{
			return Lookup<TKey, TSource>.Create(this._source, this._keySelector, this._comparer).ToArray<TResult>(this._resultSelector);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00015224 File Offset: 0x00014224
		public List<TResult> ToList()
		{
			return Lookup<TKey, TSource>.Create(this._source, this._keySelector, this._comparer).ToList<TResult>(this._resultSelector);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00015248 File Offset: 0x00014248
		public int GetCount(bool onlyIfCheap)
		{
			if (!onlyIfCheap)
			{
				return Lookup<TKey, TSource>.Create(this._source, this._keySelector, this._comparer).Count;
			}
			return -1;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0001526C File Offset: 0x0001426C
		public GroupedResultEnumerable(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TKey, IEnumerable<TSource>, TResult> resultSelector, IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (keySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.keySelector);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			this._source = source;
			this._keySelector = keySelector;
			this._resultSelector = resultSelector;
			this._comparer = comparer;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x000152BC File Offset: 0x000142BC
		public IEnumerator<TResult> GetEnumerator()
		{
			Lookup<TKey, TSource> lookup = Lookup<TKey, TSource>.Create(this._source, this._keySelector, this._comparer);
			return lookup.ApplyResultSelector<TResult>(this._resultSelector).GetEnumerator();
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000152F2 File Offset: 0x000142F2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000139 RID: 313
		private readonly IEnumerable<TSource> _source;

		// Token: 0x0400013A RID: 314
		private readonly Func<TSource, TKey> _keySelector;

		// Token: 0x0400013B RID: 315
		private readonly IEqualityComparer<TKey> _comparer;

		// Token: 0x0400013C RID: 316
		private readonly Func<TKey, IEnumerable<TSource>, TResult> _resultSelector;
	}
}
