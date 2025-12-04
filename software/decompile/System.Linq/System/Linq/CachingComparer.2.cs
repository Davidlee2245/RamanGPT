using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200005D RID: 93
	internal class CachingComparer<TElement, TKey> : CachingComparer<TElement>
	{
		// Token: 0x060003A2 RID: 930 RVA: 0x00016948 File Offset: 0x00015948
		public CachingComparer(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
		{
			this._keySelector = keySelector;
			this._comparer = comparer;
			this._descending = descending;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00016968 File Offset: 0x00015968
		internal override int Compare(TElement element, bool cacheLower)
		{
			TKey tkey = this._keySelector(element);
			int num = this._descending ? this._comparer.Compare(this._lastKey, tkey) : this._comparer.Compare(tkey, this._lastKey);
			if (cacheLower == num < 0)
			{
				this._lastKey = tkey;
			}
			return num;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000169C0 File Offset: 0x000159C0
		internal override void SetElement(TElement element)
		{
			this._lastKey = this._keySelector(element);
		}

		// Token: 0x0400017B RID: 379
		protected readonly Func<TElement, TKey> _keySelector;

		// Token: 0x0400017C RID: 380
		protected readonly IComparer<TKey> _comparer;

		// Token: 0x0400017D RID: 381
		protected readonly bool _descending;

		// Token: 0x0400017E RID: 382
		protected TKey _lastKey;
	}
}
