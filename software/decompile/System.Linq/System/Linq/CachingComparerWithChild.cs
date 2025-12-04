using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200005E RID: 94
	internal sealed class CachingComparerWithChild<TElement, TKey> : CachingComparer<TElement, TKey>
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x000169D4 File Offset: 0x000159D4
		public CachingComparerWithChild(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, CachingComparer<TElement> child) : base(keySelector, comparer, descending)
		{
			this._child = child;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000169E8 File Offset: 0x000159E8
		internal override int Compare(TElement element, bool cacheLower)
		{
			TKey tkey = this._keySelector(element);
			int num = this._descending ? this._comparer.Compare(this._lastKey, tkey) : this._comparer.Compare(tkey, this._lastKey);
			if (num == 0)
			{
				return this._child.Compare(element, cacheLower);
			}
			if (cacheLower == num < 0)
			{
				this._lastKey = tkey;
				this._child.SetElement(element);
			}
			return num;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00016A5D File Offset: 0x00015A5D
		internal override void SetElement(TElement element)
		{
			base.SetElement(element);
			this._child.SetElement(element);
		}

		// Token: 0x0400017F RID: 383
		private readonly CachingComparer<TElement> _child;
	}
}
