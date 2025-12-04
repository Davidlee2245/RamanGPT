using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000EB RID: 235
	internal struct PartialArray<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x06000985 RID: 2437 RVA: 0x0009BC31 File Offset: 0x0009A231
		public PartialArray(T[] array, int initialIndex, int count)
		{
			this._array = array;
			this._initialIndex = initialIndex;
			this._count = count;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0009BC48 File Offset: 0x0009A248
		public PartialArray(T[] array)
		{
			this = new PartialArray<T>(array, 0, array.Length);
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0009BC55 File Offset: 0x0009A255
		public bool Contains(T item)
		{
			return this.IndexOf(item) >= 0;
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0009BC64 File Offset: 0x0009A264
		public bool Remove(T item)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void RemoveAt(int index)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void Add(T item)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0009BC64 File Offset: 0x0009A264
		public void Insert(int index, T item)
		{
			throw new NotSupportedException(SR.Get("CollectionIsFixedSize"));
		}

		// Token: 0x1700014B RID: 331
		public T this[int index]
		{
			get
			{
				return this._array[index + this._initialIndex];
			}
			set
			{
				this._array[index + this._initialIndex] = value;
			}
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0009BCA0 File Offset: 0x0009A2A0
		public int IndexOf(T item)
		{
			int num = Array.IndexOf<T>(this._array, item, this._initialIndex, this._count);
			if (num >= 0)
			{
				return num - this._initialIndex;
			}
			return -1;
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0009BCD4 File Offset: 0x0009A2D4
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0009BCDC File Offset: 0x0009A2DC
		public void CopyTo(T[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_ArrayCannotBeMultidimensional"), "array");
			}
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			if (arrayIndex >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"arrayIndex",
					"array"
				}), "arrayIndex");
			}
			if (array.Length - this.Count - arrayIndex < 0)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
				{
					"arrayIndex",
					"array"
				}));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array[arrayIndex + i] = this[i];
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0009BDAB File Offset: 0x0009A3AB
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			int num;
			for (int i = 0; i < this.Count; i = num + 1)
			{
				yield return this[i];
				num = i;
			}
			yield break;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0009BDBF File Offset: 0x0009A3BF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<!0>)this).GetEnumerator();
		}

		// Token: 0x04000695 RID: 1685
		private T[] _array;

		// Token: 0x04000696 RID: 1686
		private int _initialIndex;

		// Token: 0x04000697 RID: 1687
		private int _count;
	}
}
