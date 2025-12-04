using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000154 RID: 340
	internal class UshortList
	{
		// Token: 0x06001187 RID: 4487 RVA: 0x000B3286 File Offset: 0x000B1886
		internal UshortList(int capacity, int leap)
		{
			Invariant.Assert(capacity >= 0 && leap >= 0, "Invalid parameter");
			this._storage = new UshortArray(capacity, leap);
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x000B32B3 File Offset: 0x000B18B3
		internal UshortList(ushort[] array)
		{
			Invariant.Assert(array != null, "Invalid parameter");
			this._storage = new UshortArray(array);
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x000B32D5 File Offset: 0x000B18D5
		internal UshortList(CheckedUShortPointer unsafeArray, int arrayLength)
		{
			this._storage = new UnsafeUshortArray(unsafeArray, arrayLength);
			this._length = arrayLength;
		}

		// Token: 0x170002A7 RID: 679
		public ushort this[int index]
		{
			get
			{
				Invariant.Assert(index >= 0 && index < this._length, "Index out of range");
				return this._storage[this._index + index];
			}
			set
			{
				Invariant.Assert(index >= 0 && index < this._length, "Index out of range");
				this._storage[this._index + index] = value;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x000B3350 File Offset: 0x000B1950
		// (set) Token: 0x0600118D RID: 4493 RVA: 0x000B3358 File Offset: 0x000B1958
		public int Length
		{
			get
			{
				return this._length;
			}
			set
			{
				this._length = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x000B3361 File Offset: 0x000B1961
		public int Offset
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x000B3369 File Offset: 0x000B1969
		public void SetRange(int index, int length)
		{
			Invariant.Assert(length >= 0 && index + length <= this._storage.Length, "List out of storage");
			this._index = index;
			this._length = length;
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x000B33A0 File Offset: 0x000B19A0
		public void Insert(int index, int count)
		{
			Invariant.Assert(index <= this._length && index >= 0, "Index out of range");
			Invariant.Assert(count > 0, "Invalid argument");
			this._storage.Insert(this._index + index, count, this._index + this._length);
			this._length += count;
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x000B3408 File Offset: 0x000B1A08
		public void Remove(int index, int count)
		{
			Invariant.Assert(index < this._length && index >= 0, "Index out of range");
			Invariant.Assert(count > 0 && index + count <= this._length, "Invalid argument");
			this._storage.Remove(this._index + index, count, this._index + this._length);
			this._length -= count;
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x000B3480 File Offset: 0x000B1A80
		public ushort[] ToArray()
		{
			return this._storage.ToArray();
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x000B348D File Offset: 0x000B1A8D
		public ushort[] GetCopy()
		{
			return this._storage.GetSubsetCopy(this._index, this._length);
		}

		// Token: 0x04000C01 RID: 3073
		private UshortBuffer _storage;

		// Token: 0x04000C02 RID: 3074
		private int _index;

		// Token: 0x04000C03 RID: 3075
		private int _length;
	}
}
