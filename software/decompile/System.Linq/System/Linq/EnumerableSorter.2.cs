using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000060 RID: 96
	internal sealed class EnumerableSorter<TElement, TKey> : EnumerableSorter<TElement>
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x00016B29 File Offset: 0x00015B29
		internal EnumerableSorter(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, EnumerableSorter<TElement> next)
		{
			this._keySelector = keySelector;
			this._comparer = comparer;
			this._descending = descending;
			this._next = next;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00016B50 File Offset: 0x00015B50
		internal override void ComputeKeys(TElement[] elements, int count)
		{
			this._keys = new TKey[count];
			for (int i = 0; i < count; i++)
			{
				this._keys[i] = this._keySelector(elements[i]);
			}
			EnumerableSorter<TElement> next = this._next;
			if (next == null)
			{
				return;
			}
			next.ComputeKeys(elements, count);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00016BA8 File Offset: 0x00015BA8
		internal override int CompareAnyKeys(int index1, int index2)
		{
			int num = this._comparer.Compare(this._keys[index1], this._keys[index2]);
			if (num == 0)
			{
				if (this._next == null)
				{
					return index1 - index2;
				}
				return this._next.CompareAnyKeys(index1, index2);
			}
			else
			{
				if (this._descending == num > 0)
				{
					return -1;
				}
				return 1;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00016C05 File Offset: 0x00015C05
		private int CompareKeys(int index1, int index2)
		{
			if (index1 != index2)
			{
				return this.CompareAnyKeys(index1, index2);
			}
			return 0;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00016C15 File Offset: 0x00015C15
		protected override void QuickSort(int[] keys, int lo, int hi)
		{
			new Span<int>(keys, lo, hi - lo + 1).Sort(new Comparison<int>(this.CompareAnyKeys));
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00016C38 File Offset: 0x00015C38
		protected override void PartialQuickSort(int[] map, int left, int right, int minIdx, int maxIdx)
		{
			do
			{
				int num = left;
				int num2 = right;
				int index = map[num + (num2 - num >> 1)];
				do
				{
					if (num < map.Length)
					{
						if (this.CompareKeys(index, map[num]) > 0)
						{
							num++;
							continue;
						}
					}
					while (num2 >= 0 && this.CompareKeys(index, map[num2]) < 0)
					{
						num2--;
					}
					if (num > num2)
					{
						break;
					}
					if (num < num2)
					{
						int num3 = map[num];
						map[num] = map[num2];
						map[num2] = num3;
					}
					num++;
					num2--;
				}
				while (num <= num2);
				if (minIdx >= num)
				{
					left = num + 1;
				}
				else if (maxIdx <= num2)
				{
					right = num2 - 1;
				}
				if (num2 - left <= right - num)
				{
					if (left < num2)
					{
						this.PartialQuickSort(map, left, num2, minIdx, maxIdx);
					}
					left = num;
				}
				else
				{
					if (num < right)
					{
						this.PartialQuickSort(map, num, right, minIdx, maxIdx);
					}
					right = num2;
				}
			}
			while (left < right);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00016CF4 File Offset: 0x00015CF4
		protected override int QuickSelect(int[] map, int right, int idx)
		{
			int num = 0;
			do
			{
				int num2 = num;
				int num3 = right;
				int index = map[num2 + (num3 - num2 >> 1)];
				do
				{
					if (num2 < map.Length)
					{
						if (this.CompareKeys(index, map[num2]) > 0)
						{
							num2++;
							continue;
						}
					}
					while (num3 >= 0 && this.CompareKeys(index, map[num3]) < 0)
					{
						num3--;
					}
					if (num2 > num3)
					{
						break;
					}
					if (num2 < num3)
					{
						int num4 = map[num2];
						map[num2] = map[num3];
						map[num3] = num4;
					}
					num2++;
					num3--;
				}
				while (num2 <= num3);
				if (num2 <= idx)
				{
					num = num2 + 1;
				}
				else
				{
					right = num3 - 1;
				}
				if (num3 - num <= right - num2)
				{
					if (num < num3)
					{
						right = num3;
					}
					num = num2;
				}
				else
				{
					if (num2 < right)
					{
						num = num2;
					}
					right = num3;
				}
			}
			while (num < right);
			return map[idx];
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00016D9C File Offset: 0x00015D9C
		protected override int Min(int[] map, int count)
		{
			int num = 0;
			for (int i = 1; i < count; i++)
			{
				if (this.CompareKeys(map[i], map[num]) < 0)
				{
					num = i;
				}
			}
			return map[num];
		}

		// Token: 0x04000180 RID: 384
		private readonly Func<TElement, TKey> _keySelector;

		// Token: 0x04000181 RID: 385
		private readonly IComparer<TKey> _comparer;

		// Token: 0x04000182 RID: 386
		private readonly bool _descending;

		// Token: 0x04000183 RID: 387
		private readonly EnumerableSorter<TElement> _next;

		// Token: 0x04000184 RID: 388
		private TKey[] _keys;
	}
}
