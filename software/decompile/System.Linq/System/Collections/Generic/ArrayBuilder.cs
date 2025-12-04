using System;

namespace System.Collections.Generic
{
	// Token: 0x0200000A RID: 10
	internal struct ArrayBuilder<T>
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000098E3 File Offset: 0x000088E3
		public int Capacity
		{
			get
			{
				T[] array = this._array;
				if (array == null)
				{
					return 0;
				}
				return array.Length;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000098F3 File Offset: 0x000088F3
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x1700000A RID: 10
		public T this[int index]
		{
			get
			{
				return this._array[index];
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00009909 File Offset: 0x00008909
		public void Add(T item)
		{
			if (this._count == this.Capacity)
			{
				this.EnsureCapacity(this._count + 1);
			}
			this.UncheckedAdd(item);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000992E File Offset: 0x0000892E
		public T First()
		{
			return this._array[0];
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000993C File Offset: 0x0000893C
		public T Last()
		{
			return this._array[this._count - 1];
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00009954 File Offset: 0x00008954
		public void UncheckedAdd(T item)
		{
			T[] array = this._array;
			int count = this._count;
			this._count = count + 1;
			array[count] = item;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00009980 File Offset: 0x00008980
		private void EnsureCapacity(int minimum)
		{
			int capacity = this.Capacity;
			int num = (capacity == 0) ? 4 : (2 * capacity);
			if (num > 2146435071)
			{
				num = Math.Max(capacity + 1, 2146435071);
			}
			num = Math.Max(num, minimum);
			T[] array = new T[num];
			if (this._count > 0)
			{
				Array.Copy(this._array, array, this._count);
			}
			this._array = array;
		}

		// Token: 0x0400000F RID: 15
		private T[] _array;

		// Token: 0x04000010 RID: 16
		private int _count;
	}
}
