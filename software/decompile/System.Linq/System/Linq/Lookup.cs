using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Linq
{
	// Token: 0x02000046 RID: 70
	[Nullable(0)]
	[NullableContext(1)]
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(SystemLinq_LookupDebugView<, >))]
	public class Lookup<[Nullable(2)] TKey, [Nullable(2)] TElement> : IIListProvider<IGrouping<TKey, TElement>>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable, ILookup<TKey, TElement>
	{
		// Token: 0x0600030A RID: 778 RVA: 0x000154DC File Offset: 0x000144DC
		IGrouping<TKey, TElement>[] IIListProvider<IGrouping<!0, !1>>.ToArray()
		{
			IGrouping<TKey, TElement>[] array = new IGrouping<TKey, TElement>[this._count];
			int num = 0;
			Grouping<TKey, TElement> grouping = this._lastGrouping;
			if (grouping != null)
			{
				do
				{
					grouping = grouping._next;
					array[num] = grouping;
					num++;
				}
				while (grouping != this._lastGrouping);
			}
			return array;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0001551C File Offset: 0x0001451C
		internal TResult[] ToArray<TResult>(Func<TKey, IEnumerable<TElement>, TResult> resultSelector)
		{
			TResult[] array = new TResult[this._count];
			int num = 0;
			Grouping<TKey, TElement> grouping = this._lastGrouping;
			if (grouping != null)
			{
				do
				{
					grouping = grouping._next;
					grouping.Trim();
					array[num] = resultSelector(grouping._key, grouping._elements);
					num++;
				}
				while (grouping != this._lastGrouping);
			}
			return array;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00015578 File Offset: 0x00014578
		List<IGrouping<TKey, TElement>> IIListProvider<IGrouping<!0, !1>>.ToList()
		{
			List<IGrouping<TKey, TElement>> list = new List<IGrouping<TKey, TElement>>(this._count);
			Grouping<TKey, TElement> grouping = this._lastGrouping;
			if (grouping != null)
			{
				do
				{
					grouping = grouping._next;
					list.Add(grouping);
				}
				while (grouping != this._lastGrouping);
			}
			return list;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000155B3 File Offset: 0x000145B3
		int IIListProvider<IGrouping<!0, !1>>.GetCount(bool onlyIfCheap)
		{
			return this._count;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000155BC File Offset: 0x000145BC
		internal static Lookup<TKey, TElement> Create<TSource>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			Lookup<TKey, TElement> lookup = new Lookup<TKey, TElement>(comparer);
			foreach (TSource arg in source)
			{
				lookup.GetGrouping(keySelector(arg), true).Add(elementSelector(arg));
			}
			return lookup;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00015620 File Offset: 0x00014620
		internal static Lookup<TKey, TElement> Create(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			Lookup<TKey, TElement> lookup = new Lookup<TKey, TElement>(comparer);
			foreach (TElement telement in source)
			{
				lookup.GetGrouping(keySelector(telement), true).Add(telement);
			}
			return lookup;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00015680 File Offset: 0x00014680
		internal static Lookup<TKey, TElement> CreateForJoin(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			Lookup<TKey, TElement> lookup = new Lookup<TKey, TElement>(comparer);
			foreach (TElement telement in source)
			{
				TKey tkey = keySelector(telement);
				if (tkey != null)
				{
					lookup.GetGrouping(tkey, true).Add(telement);
				}
			}
			return lookup;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000156E8 File Offset: 0x000146E8
		private Lookup(IEqualityComparer<TKey> comparer)
		{
			this._comparer = (comparer ?? EqualityComparer<TKey>.Default);
			this._groupings = new Grouping<TKey, TElement>[7];
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000312 RID: 786 RVA: 0x000155B3 File Offset: 0x000145B3
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x17000046 RID: 70
		public IEnumerable<TElement> this[TKey key]
		{
			get
			{
				Grouping<TKey, TElement> grouping = this.GetGrouping(key, false);
				IEnumerable<TElement> enumerable = grouping;
				return enumerable ?? Enumerable.Empty<TElement>();
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0001572E File Offset: 0x0001472E
		public bool Contains(TKey key)
		{
			return this.GetGrouping(key, false) != null;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0001573B File Offset: 0x0001473B
		public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
		{
			Grouping<TKey, TElement> g = this._lastGrouping;
			if (g != null)
			{
				do
				{
					g = g._next;
					yield return g;
				}
				while (g != this._lastGrouping);
			}
			yield break;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0001574C File Offset: 0x0001474C
		internal List<TResult> ToList<TResult>(Func<TKey, IEnumerable<TElement>, TResult> resultSelector)
		{
			List<TResult> list = new List<TResult>(this._count);
			Grouping<TKey, TElement> grouping = this._lastGrouping;
			if (grouping != null)
			{
				do
				{
					grouping = grouping._next;
					grouping.Trim();
					list.Add(resultSelector(grouping._key, grouping._elements));
				}
				while (grouping != this._lastGrouping);
			}
			return list;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0001579E File Offset: 0x0001479E
		public IEnumerable<TResult> ApplyResultSelector<[Nullable(2)] TResult>(Func<TKey, IEnumerable<TElement>, TResult> resultSelector)
		{
			Grouping<TKey, TElement> g = this._lastGrouping;
			if (g != null)
			{
				do
				{
					g = g._next;
					g.Trim();
					yield return resultSelector(g._key, g._elements);
				}
				while (g != this._lastGrouping);
			}
			yield break;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x000157B5 File Offset: 0x000147B5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000157BD File Offset: 0x000147BD
		private int InternalGetHashCode(TKey key)
		{
			if (key != null)
			{
				return this._comparer.GetHashCode(key) & int.MaxValue;
			}
			return 0;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000157DC File Offset: 0x000147DC
		internal Grouping<TKey, TElement> GetGrouping(TKey key, bool create)
		{
			int num = this.InternalGetHashCode(key);
			for (Grouping<TKey, TElement> grouping = this._groupings[num % this._groupings.Length]; grouping != null; grouping = grouping._hashNext)
			{
				if (grouping._hashCode == num && this._comparer.Equals(grouping._key, key))
				{
					return grouping;
				}
			}
			if (create)
			{
				if (this._count == this._groupings.Length)
				{
					this.Resize();
				}
				int num2 = num % this._groupings.Length;
				Grouping<TKey, TElement> grouping2 = new Grouping<TKey, TElement>(key, num);
				grouping2._hashNext = this._groupings[num2];
				this._groupings[num2] = grouping2;
				if (this._lastGrouping == null)
				{
					grouping2._next = grouping2;
				}
				else
				{
					grouping2._next = this._lastGrouping._next;
					this._lastGrouping._next = grouping2;
				}
				this._lastGrouping = grouping2;
				this._count++;
				return grouping2;
			}
			return null;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000158BC File Offset: 0x000148BC
		private void Resize()
		{
			int num = checked(this._count * 2 + 1);
			Grouping<TKey, TElement>[] array = new Grouping<TKey, TElement>[num];
			Grouping<TKey, TElement> grouping = this._lastGrouping;
			do
			{
				grouping = grouping._next;
				int num2 = grouping._hashCode % num;
				grouping._hashNext = array[num2];
				array[num2] = grouping;
			}
			while (grouping != this._lastGrouping);
			this._groupings = array;
		}

		// Token: 0x04000144 RID: 324
		private readonly IEqualityComparer<TKey> _comparer;

		// Token: 0x04000145 RID: 325
		private Grouping<TKey, TElement>[] _groupings;

		// Token: 0x04000146 RID: 326
		private Grouping<TKey, TElement> _lastGrouping;

		// Token: 0x04000147 RID: 327
		private int _count;
	}
}
