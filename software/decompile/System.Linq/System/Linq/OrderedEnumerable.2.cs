using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200005B RID: 91
	internal sealed class OrderedEnumerable<TElement, TKey> : OrderedEnumerable<TElement>
	{
		// Token: 0x0600039C RID: 924 RVA: 0x00016834 File Offset: 0x00015834
		internal OrderedEnumerable(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, OrderedEnumerable<TElement> parent) : base(source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (keySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.keySelector);
			}
			this._parent = parent;
			this._keySelector = keySelector;
			this._comparer = (comparer ?? Comparer<TKey>.Default);
			this._descending = descending;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00016884 File Offset: 0x00015884
		internal override EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next)
		{
			IComparer<TKey> comparer = this._comparer;
			if (typeof(TKey) == typeof(string) && comparer == Comparer<string>.Default)
			{
				comparer = (IComparer<TKey>)StringComparer.CurrentCulture;
			}
			EnumerableSorter<TElement> enumerableSorter = new EnumerableSorter<TElement, TKey>(this._keySelector, comparer, this._descending, next);
			if (this._parent != null)
			{
				enumerableSorter = this._parent.GetEnumerableSorter(enumerableSorter);
			}
			return enumerableSorter;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000168F0 File Offset: 0x000158F0
		internal override CachingComparer<TElement> GetComparer(CachingComparer<TElement> childComparer)
		{
			CachingComparer<TElement> cachingComparer = (childComparer == null) ? new CachingComparer<TElement, TKey>(this._keySelector, this._comparer, this._descending) : new CachingComparerWithChild<TElement, TKey>(this._keySelector, this._comparer, this._descending, childComparer);
			if (this._parent == null)
			{
				return cachingComparer;
			}
			return this._parent.GetComparer(cachingComparer);
		}

		// Token: 0x04000177 RID: 375
		private readonly OrderedEnumerable<TElement> _parent;

		// Token: 0x04000178 RID: 376
		private readonly Func<TElement, TKey> _keySelector;

		// Token: 0x04000179 RID: 377
		private readonly IComparer<TKey> _comparer;

		// Token: 0x0400017A RID: 378
		private readonly bool _descending;
	}
}
