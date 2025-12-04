using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000042 RID: 66
	internal sealed class GroupedResultEnumerable<TSource, TKey, TElement, TResult> : IIListProvider<TResult>, IEnumerable<!3>, IEnumerable
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x000150DF File Offset: 0x000140DF
		public TResult[] ToArray()
		{
			return Lookup<TKey, TElement>.Create<TSource>(this._source, this._keySelector, this._elementSelector, this._comparer).ToArray<TResult>(this._resultSelector);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00015109 File Offset: 0x00014109
		public List<TResult> ToList()
		{
			return Lookup<TKey, TElement>.Create<TSource>(this._source, this._keySelector, this._elementSelector, this._comparer).ToList<TResult>(this._resultSelector);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00015133 File Offset: 0x00014133
		public int GetCount(bool onlyIfCheap)
		{
			if (!onlyIfCheap)
			{
				return Lookup<TKey, TElement>.Create<TSource>(this._source, this._keySelector, this._elementSelector, this._comparer).Count;
			}
			return -1;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0001515C File Offset: 0x0001415C
		public GroupedResultEnumerable(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, Func<TKey, IEnumerable<TElement>, TResult> resultSelector, IEqualityComparer<TKey> comparer)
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
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			this._source = source;
			this._keySelector = keySelector;
			this._elementSelector = elementSelector;
			this._comparer = comparer;
			this._resultSelector = resultSelector;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000151BC File Offset: 0x000141BC
		public IEnumerator<TResult> GetEnumerator()
		{
			Lookup<TKey, TElement> lookup = Lookup<TKey, TElement>.Create<TSource>(this._source, this._keySelector, this._elementSelector, this._comparer);
			return lookup.ApplyResultSelector<TResult>(this._resultSelector).GetEnumerator();
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x000151F8 File Offset: 0x000141F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000134 RID: 308
		private readonly IEnumerable<TSource> _source;

		// Token: 0x04000135 RID: 309
		private readonly Func<TSource, TKey> _keySelector;

		// Token: 0x04000136 RID: 310
		private readonly Func<TSource, TElement> _elementSelector;

		// Token: 0x04000137 RID: 311
		private readonly IEqualityComparer<TKey> _comparer;

		// Token: 0x04000138 RID: 312
		private readonly Func<TKey, IEnumerable<TElement>, TResult> _resultSelector;
	}
}
