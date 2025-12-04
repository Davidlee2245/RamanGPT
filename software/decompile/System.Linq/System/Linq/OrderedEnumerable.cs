using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000049 RID: 73
	internal abstract class OrderedEnumerable<TElement> : IPartition<TElement>, IIListProvider<TElement>, IEnumerable<!0>, IEnumerable, IOrderedEnumerable<TElement>
	{
		// Token: 0x0600032A RID: 810 RVA: 0x00015AD0 File Offset: 0x00014AD0
		public TElement[] ToArray()
		{
			Buffer<TElement> buffer = new Buffer<TElement>(this._source);
			int count = buffer._count;
			if (count == 0)
			{
				return buffer._items;
			}
			TElement[] array = new TElement[count];
			int[] array2 = this.SortedMap(buffer);
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = buffer._items[array2[num]];
			}
			return array;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00015B34 File Offset: 0x00014B34
		public List<TElement> ToList()
		{
			Buffer<TElement> buffer = new Buffer<TElement>(this._source);
			int count = buffer._count;
			List<TElement> list = new List<TElement>(count);
			if (count > 0)
			{
				int[] array = this.SortedMap(buffer);
				for (int num = 0; num != count; num++)
				{
					list.Add(buffer._items[array[num]]);
				}
			}
			return list;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00015B90 File Offset: 0x00014B90
		public int GetCount(bool onlyIfCheap)
		{
			IIListProvider<TElement> iilistProvider = this._source as IIListProvider<TElement>;
			if (iilistProvider != null)
			{
				return iilistProvider.GetCount(onlyIfCheap);
			}
			if (onlyIfCheap && !(this._source is ICollection<TElement>) && !(this._source is ICollection))
			{
				return -1;
			}
			return this._source.Count<TElement>();
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00015BE0 File Offset: 0x00014BE0
		internal TElement[] ToArray(int minIdx, int maxIdx)
		{
			Buffer<TElement> buffer = new Buffer<TElement>(this._source);
			int count = buffer._count;
			if (count <= minIdx)
			{
				return Array.Empty<TElement>();
			}
			if (count <= maxIdx)
			{
				maxIdx = count - 1;
			}
			if (minIdx == maxIdx)
			{
				return new TElement[]
				{
					this.GetEnumerableSorter().ElementAt(buffer._items, count, minIdx)
				};
			}
			int[] array = this.SortedMap(buffer, minIdx, maxIdx);
			TElement[] array2 = new TElement[maxIdx - minIdx + 1];
			int num = 0;
			while (minIdx <= maxIdx)
			{
				array2[num] = buffer._items[array[minIdx]];
				num++;
				minIdx++;
			}
			return array2;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00015C7C File Offset: 0x00014C7C
		internal List<TElement> ToList(int minIdx, int maxIdx)
		{
			Buffer<TElement> buffer = new Buffer<TElement>(this._source);
			int count = buffer._count;
			if (count <= minIdx)
			{
				return new List<TElement>();
			}
			if (count <= maxIdx)
			{
				maxIdx = count - 1;
			}
			if (minIdx == maxIdx)
			{
				return new List<TElement>(1)
				{
					this.GetEnumerableSorter().ElementAt(buffer._items, count, minIdx)
				};
			}
			int[] array = this.SortedMap(buffer, minIdx, maxIdx);
			List<TElement> list = new List<TElement>(maxIdx - minIdx + 1);
			while (minIdx <= maxIdx)
			{
				list.Add(buffer._items[array[minIdx]]);
				minIdx++;
			}
			return list;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00015D0C File Offset: 0x00014D0C
		internal int GetCount(int minIdx, int maxIdx, bool onlyIfCheap)
		{
			int count = this.GetCount(onlyIfCheap);
			if (count <= 0)
			{
				return count;
			}
			if (count <= minIdx)
			{
				return 0;
			}
			return ((count <= maxIdx) ? count : (maxIdx + 1)) - minIdx;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00015D39 File Offset: 0x00014D39
		public IPartition<TElement> Skip(int count)
		{
			return new OrderedPartition<TElement>(this, count, int.MaxValue);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00015D47 File Offset: 0x00014D47
		public IPartition<TElement> Take(int count)
		{
			return new OrderedPartition<TElement>(this, 0, count - 1);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00015D54 File Offset: 0x00014D54
		public TElement TryGetElementAt(int index, out bool found)
		{
			if (index == 0)
			{
				return this.TryGetFirst(out found);
			}
			if (index > 0)
			{
				Buffer<TElement> buffer = new Buffer<TElement>(this._source);
				int count = buffer._count;
				if (index < count)
				{
					found = true;
					return this.GetEnumerableSorter().ElementAt(buffer._items, count, index);
				}
			}
			found = false;
			return default(TElement);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00015DAC File Offset: 0x00014DAC
		public TElement TryGetFirst(out bool found)
		{
			CachingComparer<TElement> comparer = this.GetComparer();
			TElement telement;
			using (IEnumerator<TElement> enumerator = this._source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					found = false;
					telement = default(TElement);
					telement = telement;
				}
				else
				{
					TElement telement2 = enumerator.Current;
					comparer.SetElement(telement2);
					while (enumerator.MoveNext())
					{
						TElement telement3 = enumerator.Current;
						if (comparer.Compare(telement3, true) < 0)
						{
							telement2 = telement3;
						}
					}
					found = true;
					telement = telement2;
				}
			}
			return telement;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00015E34 File Offset: 0x00014E34
		public TElement TryGetLast(out bool found)
		{
			TElement telement;
			using (IEnumerator<TElement> enumerator = this._source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					found = false;
					telement = default(TElement);
					telement = telement;
				}
				else
				{
					CachingComparer<TElement> comparer = this.GetComparer();
					TElement telement2 = enumerator.Current;
					comparer.SetElement(telement2);
					while (enumerator.MoveNext())
					{
						TElement telement3 = enumerator.Current;
						if (comparer.Compare(telement3, false) >= 0)
						{
							telement2 = telement3;
						}
					}
					found = true;
					telement = telement2;
				}
			}
			return telement;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00015EBC File Offset: 0x00014EBC
		public TElement TryGetLast(int minIdx, int maxIdx, out bool found)
		{
			Buffer<TElement> buffer = new Buffer<TElement>(this._source);
			int count = buffer._count;
			if (minIdx >= count)
			{
				found = false;
				return default(TElement);
			}
			found = true;
			if (maxIdx >= count - 1)
			{
				return this.Last(buffer);
			}
			return this.GetEnumerableSorter().ElementAt(buffer._items, count, maxIdx);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00015F14 File Offset: 0x00014F14
		private TElement Last(Buffer<TElement> buffer)
		{
			CachingComparer<TElement> comparer = this.GetComparer();
			TElement[] items = buffer._items;
			int count = buffer._count;
			TElement telement = items[0];
			comparer.SetElement(telement);
			for (int num = 1; num != count; num++)
			{
				TElement telement2 = items[num];
				if (comparer.Compare(telement2, false) >= 0)
				{
					telement = telement2;
				}
			}
			return telement;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00015F6F File Offset: 0x00014F6F
		protected OrderedEnumerable(IEnumerable<TElement> source)
		{
			this._source = source;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00015F7E File Offset: 0x00014F7E
		private int[] SortedMap(Buffer<TElement> buffer)
		{
			return this.GetEnumerableSorter().Sort(buffer._items, buffer._count);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00015F97 File Offset: 0x00014F97
		private int[] SortedMap(Buffer<TElement> buffer, int minIdx, int maxIdx)
		{
			return this.GetEnumerableSorter().Sort(buffer._items, buffer._count, minIdx, maxIdx);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00015FB2 File Offset: 0x00014FB2
		public IEnumerator<TElement> GetEnumerator()
		{
			Buffer<TElement> buffer = new Buffer<TElement>(this._source);
			if (buffer._count > 0)
			{
				int[] map = this.SortedMap(buffer);
				int num;
				for (int i = 0; i < buffer._count; i = num + 1)
				{
					yield return buffer._items[map[i]];
					num = i;
				}
				map = null;
			}
			yield break;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00015FC1 File Offset: 0x00014FC1
		internal IEnumerator<TElement> GetEnumerator(int minIdx, int maxIdx)
		{
			Buffer<TElement> buffer = new Buffer<TElement>(this._source);
			int count = buffer._count;
			if (count > minIdx)
			{
				if (count <= maxIdx)
				{
					maxIdx = count - 1;
				}
				if (minIdx == maxIdx)
				{
					yield return this.GetEnumerableSorter().ElementAt(buffer._items, count, minIdx);
				}
				else
				{
					int[] map = this.SortedMap(buffer, minIdx, maxIdx);
					while (minIdx <= maxIdx)
					{
						yield return buffer._items[map[minIdx]];
						int num = minIdx + 1;
						minIdx = num;
					}
					map = null;
				}
			}
			yield break;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00015FDE File Offset: 0x00014FDE
		private EnumerableSorter<TElement> GetEnumerableSorter()
		{
			return this.GetEnumerableSorter(null);
		}

		// Token: 0x0600033D RID: 829
		internal abstract EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next);

		// Token: 0x0600033E RID: 830 RVA: 0x00015FE7 File Offset: 0x00014FE7
		private CachingComparer<TElement> GetComparer()
		{
			return this.GetComparer(null);
		}

		// Token: 0x0600033F RID: 831
		internal abstract CachingComparer<TElement> GetComparer(CachingComparer<TElement> childComparer);

		// Token: 0x06000340 RID: 832 RVA: 0x00015FF0 File Offset: 0x00014FF0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00015FF8 File Offset: 0x00014FF8
		IOrderedEnumerable<TElement> IOrderedEnumerable<!0>.CreateOrderedEnumerable<TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
		{
			return new OrderedEnumerable<TElement, TKey>(this._source, keySelector, comparer, descending, this);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0001600C File Offset: 0x0001500C
		public TElement TryGetLast(Func<TElement, bool> predicate, out bool found)
		{
			CachingComparer<TElement> comparer = this.GetComparer();
			TElement telement3;
			using (IEnumerator<TElement> enumerator = this._source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TElement telement = enumerator.Current;
					if (predicate(telement))
					{
						comparer.SetElement(telement);
						while (enumerator.MoveNext())
						{
							TElement telement2 = enumerator.Current;
							if (predicate(telement2) && comparer.Compare(telement2, false) >= 0)
							{
								telement = telement2;
							}
						}
						found = true;
						return telement;
					}
				}
				found = false;
				telement3 = default(TElement);
				telement3 = telement3;
			}
			return telement3;
		}

		// Token: 0x04000153 RID: 339
		internal IEnumerable<TElement> _source;
	}
}
