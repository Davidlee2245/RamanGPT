using System;
using System.Collections;
using System.Collections.Generic;

namespace MS.Internal
{
	// Token: 0x020000BF RID: 191
	internal class PartialList<T> : IList<T>, ICollection<T>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0008F046 File Offset: 0x0008D646
		public PartialList(IList<T> list)
		{
			this._list = list;
			this._initialIndex = 0;
			this._count = list.Count;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0008F068 File Offset: 0x0008D668
		public PartialList(IList<T> list, int initialIndex, int count)
		{
			this._list = list;
			this._initialIndex = initialIndex;
			this._count = count;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Insert(int index, T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000088 RID: 136
		public T this[int index]
		{
			get
			{
				return this._list[index + this._initialIndex];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0008F09C File Offset: 0x0008D69C
		public int IndexOf(T item)
		{
			int num = this._list.IndexOf(item);
			if (num == -1 || num < this._initialIndex || num - this._initialIndex >= this._count)
			{
				return -1;
			}
			return num - this._initialIndex;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Add(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0008F0DD File Offset: 0x0008D6DD
		public bool Contains(T item)
		{
			return this.IndexOf(item) != -1;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00087AF7 File Offset: 0x000860F7
		public bool Remove(T item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0008F0EC File Offset: 0x0008D6EC
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0008F0F4 File Offset: 0x0008D6F4
		public void CopyTo(T[] array, int arrayIndex)
		{
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			for (int i = 0; i < this._count; i++)
			{
				array[arrayIndex + i] = this[i];
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0008F131 File Offset: 0x0008D731
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			int num;
			for (int i = this._initialIndex; i < this._initialIndex + this._count; i = num)
			{
				yield return this._list[i];
				num = i + 1;
			}
			yield break;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0008F140 File Offset: 0x0008D740
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<!0>)this).GetEnumerator();
		}

		// Token: 0x040004A9 RID: 1193
		private IList<T> _list;

		// Token: 0x040004AA RID: 1194
		private int _initialIndex;

		// Token: 0x040004AB RID: 1195
		private int _count;
	}
}
