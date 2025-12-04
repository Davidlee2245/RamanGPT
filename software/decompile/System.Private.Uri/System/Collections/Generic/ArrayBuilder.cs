using System;
using System.Reflection;

namespace System.Collections.Generic
{
	// Token: 0x0200002F RID: 47
	[DefaultMember("Item")]
	internal struct ArrayBuilder<T>
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000F09A File Offset: 0x0000E29A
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

		// Token: 0x06000146 RID: 326 RVA: 0x0000F0AA File Offset: 0x0000E2AA
		public void Add(T item)
		{
			if (this._count == this.Capacity)
			{
				this.EnsureCapacity(this._count + 1);
			}
			this.UncheckedAdd(item);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000F0D0 File Offset: 0x0000E2D0
		public T[] ToArray()
		{
			if (this._count == 0)
			{
				return Array.Empty<T>();
			}
			T[] array = this._array;
			if (this._count < array.Length)
			{
				array = new T[this._count];
				Array.Copy(this._array, array, this._count);
			}
			return array;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000F11C File Offset: 0x0000E31C
		public void UncheckedAdd(T item)
		{
			T[] array = this._array;
			int count = this._count;
			this._count = count + 1;
			array[count] = item;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000F148 File Offset: 0x0000E348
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

		// Token: 0x04000107 RID: 263
		private T[] _array;

		// Token: 0x04000108 RID: 264
		private int _count;
	}
}
