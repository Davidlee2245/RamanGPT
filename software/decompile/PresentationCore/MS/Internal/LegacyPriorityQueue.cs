using System;
using System.Collections.Generic;

namespace MS.Internal
{
	// Token: 0x020000C1 RID: 193
	internal class LegacyPriorityQueue<T>
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x0008F1F3 File Offset: 0x0008D7F3
		internal LegacyPriorityQueue(int capacity, IComparer<T> comparer)
		{
			this._heap = new T[(capacity > 0) ? capacity : 6];
			this._count = 0;
			this._comparer = comparer;
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0008F21C File Offset: 0x0008D81C
		internal int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0008F224 File Offset: 0x0008D824
		internal T Top
		{
			get
			{
				return this._heap[0];
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0008F234 File Offset: 0x0008D834
		internal void Push(T value)
		{
			if (this._count == this._heap.Length)
			{
				T[] array = new T[this._count * 2];
				for (int i = 0; i < this._count; i++)
				{
					array[i] = this._heap[i];
				}
				this._heap = array;
			}
			int j;
			int num;
			for (j = this._count; j > 0; j = num)
			{
				num = LegacyPriorityQueue<T>.HeapParent(j);
				if (this._comparer.Compare(value, this._heap[num]) >= 0)
				{
					break;
				}
				this._heap[j] = this._heap[num];
			}
			this._heap[j] = value;
			this._count++;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0008F2F0 File Offset: 0x0008D8F0
		internal void Pop()
		{
			if (this._count > 1)
			{
				int num = 0;
				for (int i = LegacyPriorityQueue<T>.HeapLeftChild(num); i < this._count; i = LegacyPriorityQueue<T>.HeapLeftChild(num))
				{
					int num2 = LegacyPriorityQueue<T>.HeapRightFromLeft(i);
					int num3 = (num2 < this._count && this._comparer.Compare(this._heap[num2], this._heap[i]) < 0) ? num2 : i;
					this._heap[num] = this._heap[num3];
					num = num3;
				}
				this._heap[num] = this._heap[this._count - 1];
			}
			this._count--;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0008F3A6 File Offset: 0x0008D9A6
		private static int HeapParent(int i)
		{
			return (i - 1) / 2;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0008F3AD File Offset: 0x0008D9AD
		private static int HeapLeftChild(int i)
		{
			return i * 2 + 1;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0008F3B4 File Offset: 0x0008D9B4
		private static int HeapRightFromLeft(int i)
		{
			return i + 1;
		}

		// Token: 0x040004B0 RID: 1200
		private T[] _heap;

		// Token: 0x040004B1 RID: 1201
		private int _count;

		// Token: 0x040004B2 RID: 1202
		private IComparer<T> _comparer;

		// Token: 0x040004B3 RID: 1203
		private const int DefaultCapacity = 6;
	}
}
