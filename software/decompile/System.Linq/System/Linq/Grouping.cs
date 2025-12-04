using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Linq
{
	// Token: 0x02000055 RID: 85
	[Nullable(0)]
	[NullableContext(1)]
	[DebuggerDisplay("Key = {Key}")]
	[DebuggerTypeProxy(typeof(SystemLinq_GroupingDebugView<, >))]
	public class Grouping<[Nullable(2)] TKey, [Nullable(2)] TElement> : IGrouping<TKey, TElement>, IEnumerable<!1>, IEnumerable, IList<TElement>, ICollection<TElement>
	{
		// Token: 0x06000378 RID: 888 RVA: 0x00016663 File Offset: 0x00015663
		internal Grouping(TKey key, int hashCode)
		{
			this._key = key;
			this._hashCode = hashCode;
			this._elements = new TElement[1];
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00016688 File Offset: 0x00015688
		internal void Add(TElement element)
		{
			if (this._elements.Length == this._count)
			{
				Array.Resize<TElement>(ref this._elements, checked(this._count * 2));
			}
			this._elements[this._count] = element;
			this._count++;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000166D8 File Offset: 0x000156D8
		internal void Trim()
		{
			if (this._elements.Length != this._count)
			{
				Array.Resize<TElement>(ref this._elements, this._count);
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000166FB File Offset: 0x000156FB
		public IEnumerator<TElement> GetEnumerator()
		{
			int num;
			for (int i = 0; i < this._count; i = num + 1)
			{
				yield return this._elements[i];
				num = i;
			}
			yield break;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0001670A File Offset: 0x0001570A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00016712 File Offset: 0x00015712
		public TKey Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600037E RID: 894 RVA: 0x0001671A File Offset: 0x0001571A
		int ICollection<!1>.Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00016722 File Offset: 0x00015722
		bool ICollection<!1>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00012BDF File Offset: 0x00011BDF
		void ICollection<!1>.Add(TElement item)
		{
			ThrowHelper.ThrowNotSupportedException();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00012BDF File Offset: 0x00011BDF
		void ICollection<!1>.Clear()
		{
			ThrowHelper.ThrowNotSupportedException();
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00016725 File Offset: 0x00015725
		bool ICollection<!1>.Contains(TElement item)
		{
			return Array.IndexOf<TElement>(this._elements, item, 0, this._count) >= 0;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00016740 File Offset: 0x00015740
		void ICollection<!1>.CopyTo(TElement[] array, int arrayIndex)
		{
			Array.Copy(this._elements, 0, array, arrayIndex, this._count);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00016756 File Offset: 0x00015756
		bool ICollection<!1>.Remove(TElement item)
		{
			ThrowHelper.ThrowNotSupportedException();
			return false;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0001675E File Offset: 0x0001575E
		int IList<!1>.IndexOf(TElement item)
		{
			return Array.IndexOf<TElement>(this._elements, item, 0, this._count);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00012BDF File Offset: 0x00011BDF
		void IList<!1>.Insert(int index, TElement item)
		{
			ThrowHelper.ThrowNotSupportedException();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00012BDF File Offset: 0x00011BDF
		void IList<!1>.RemoveAt(int index)
		{
			ThrowHelper.ThrowNotSupportedException();
		}

		// Token: 0x1700005B RID: 91
		TElement IList<!1>.this[int index]
		{
			get
			{
				if (index < 0 || index >= this._count)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index);
				}
				return this._elements[index];
			}
			set
			{
				ThrowHelper.ThrowNotSupportedException();
			}
		}

		// Token: 0x0400016D RID: 365
		internal readonly TKey _key;

		// Token: 0x0400016E RID: 366
		internal readonly int _hashCode;

		// Token: 0x0400016F RID: 367
		internal TElement[] _elements;

		// Token: 0x04000170 RID: 368
		internal int _count;

		// Token: 0x04000171 RID: 369
		internal Grouping<TKey, TElement> _hashNext;

		// Token: 0x04000172 RID: 370
		internal Grouping<TKey, TElement> _next;
	}
}
