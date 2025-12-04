using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200004D RID: 77
	internal sealed class OrderedPartition<TElement> : IPartition<TElement>, IIListProvider<TElement>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06000360 RID: 864 RVA: 0x0001635B File Offset: 0x0001535B
		public OrderedPartition(OrderedEnumerable<TElement> source, int minIdxInclusive, int maxIdxInclusive)
		{
			this._source = source;
			this._minIndexInclusive = minIdxInclusive;
			this._maxIndexInclusive = maxIdxInclusive;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00016378 File Offset: 0x00015378
		public IEnumerator<TElement> GetEnumerator()
		{
			return this._source.GetEnumerator(this._minIndexInclusive, this._maxIndexInclusive);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00016391 File Offset: 0x00015391
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0001639C File Offset: 0x0001539C
		public IPartition<TElement> Skip(int count)
		{
			int num = this._minIndexInclusive + count;
			if (num <= this._maxIndexInclusive)
			{
				return new OrderedPartition<TElement>(this._source, num, this._maxIndexInclusive);
			}
			return EmptyPartition<TElement>.Instance;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000163D8 File Offset: 0x000153D8
		public IPartition<TElement> Take(int count)
		{
			int num = this._minIndexInclusive + count - 1;
			if (num >= this._maxIndexInclusive)
			{
				return this;
			}
			return new OrderedPartition<TElement>(this._source, this._minIndexInclusive, num);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00016410 File Offset: 0x00015410
		public TElement TryGetElementAt(int index, out bool found)
		{
			if (index <= this._maxIndexInclusive - this._minIndexInclusive)
			{
				return this._source.TryGetElementAt(index + this._minIndexInclusive, out found);
			}
			found = false;
			return default(TElement);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0001644E File Offset: 0x0001544E
		public TElement TryGetFirst(out bool found)
		{
			return this._source.TryGetElementAt(this._minIndexInclusive, out found);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00016462 File Offset: 0x00015462
		public TElement TryGetLast(out bool found)
		{
			return this._source.TryGetLast(this._minIndexInclusive, this._maxIndexInclusive, out found);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0001647C File Offset: 0x0001547C
		public TElement[] ToArray()
		{
			return this._source.ToArray(this._minIndexInclusive, this._maxIndexInclusive);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00016495 File Offset: 0x00015495
		public List<TElement> ToList()
		{
			return this._source.ToList(this._minIndexInclusive, this._maxIndexInclusive);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000164AE File Offset: 0x000154AE
		public int GetCount(bool onlyIfCheap)
		{
			return this._source.GetCount(this._minIndexInclusive, this._maxIndexInclusive, onlyIfCheap);
		}

		// Token: 0x04000162 RID: 354
		private readonly OrderedEnumerable<TElement> _source;

		// Token: 0x04000163 RID: 355
		private readonly int _minIndexInclusive;

		// Token: 0x04000164 RID: 356
		private readonly int _maxIndexInclusive;
	}
}
