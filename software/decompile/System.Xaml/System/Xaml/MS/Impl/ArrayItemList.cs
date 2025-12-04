using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xaml.MS.Impl
{
	// Token: 0x0200006E RID: 110
	internal sealed class ArrayItemList<T> : FrugalListBase<T>
	{
		// Token: 0x06000535 RID: 1333 RVA: 0x0002B7BE File Offset: 0x0002A5BE
		public ArrayItemList()
		{
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0002C878 File Offset: 0x0002B678
		public ArrayItemList(int size)
		{
			size += 2;
			size -= size % 3;
			this._entries = new T[size];
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0002C898 File Offset: 0x0002B698
		public ArrayItemList(ICollection collection)
		{
			if (collection != null)
			{
				this._count = collection.Count;
				this._entries = new T[this._count];
				collection.CopyTo(this._entries, 0);
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0002C8CD File Offset: 0x0002B6CD
		public ArrayItemList(ICollection<T> collection)
		{
			if (collection != null)
			{
				this._count = collection.Count;
				this._entries = new T[this._count];
				collection.CopyTo(this._entries, 0);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0002C902 File Offset: 0x0002B702
		public override int Capacity
		{
			get
			{
				if (this._entries != null)
				{
					return this._entries.Length;
				}
				return 0;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0002C918 File Offset: 0x0002B718
		public override FrugalListStoreState Add(T value)
		{
			if (this._entries != null && this._count < this._entries.Length)
			{
				this._entries[this._count] = value;
				this._count++;
			}
			else
			{
				if (this._entries != null)
				{
					int num = this._entries.Length;
					if (num < 18)
					{
						num += 3;
					}
					else
					{
						num += num >> 2;
					}
					T[] array = new T[num];
					Array.Copy(this._entries, 0, array, 0, this._entries.Length);
					this._entries = array;
				}
				else
				{
					this._entries = new T[9];
				}
				this._entries[this._count] = value;
				this._count++;
			}
			return FrugalListStoreState.Success;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0002C9D8 File Offset: 0x0002B7D8
		public override void Clear()
		{
			for (int i = 0; i < this._count; i++)
			{
				this._entries[i] = default(T);
			}
			this._count = 0;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0002B84D File Offset: 0x0002A64D
		public override bool Contains(T value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0002CA14 File Offset: 0x0002B814
		public override int IndexOf(T value)
		{
			for (int i = 0; i < this._count; i++)
			{
				if (this._entries[i].Equals(value))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0002CA58 File Offset: 0x0002B858
		public override void Insert(int index, T value)
		{
			if (this._entries != null && this._count < this._entries.Length)
			{
				Array.Copy(this._entries, index, this._entries, index + 1, this._count - index);
				this._entries[index] = value;
				this._count++;
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0002CAC0 File Offset: 0x0002B8C0
		public override void SetAt(int index, T value)
		{
			this._entries[index] = value;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0002CAD0 File Offset: 0x0002B8D0
		public override bool Remove(T value)
		{
			for (int i = 0; i < this._count; i++)
			{
				if (this._entries[i].Equals(value))
				{
					this.RemoveAt(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0002CB1C File Offset: 0x0002B91C
		public override void RemoveAt(int index)
		{
			int num = this._count - index - 1;
			if (num > 0)
			{
				Array.Copy(this._entries, index + 1, this._entries, index, num);
			}
			this._entries[this._count - 1] = default(T);
			this._count--;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0002CB78 File Offset: 0x0002B978
		public override T EntryAt(int index)
		{
			return this._entries[index];
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0002CB88 File Offset: 0x0002B988
		public override void Promote(FrugalListBase<T> oldList)
		{
			for (int i = 0; i < oldList.Count; i++)
			{
				if (this.Add(oldList.EntryAt(i)) != FrugalListStoreState.Success)
				{
					throw new ArgumentException(SR.Get("FrugalList_TargetMapCannotHoldAllData", new object[]
					{
						oldList.ToString(),
						this.ToString()
					}), "oldList");
				}
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0002CBE4 File Offset: 0x0002B9E4
		public void Promote(SixItemList<T> oldList)
		{
			int count = oldList.Count;
			this.SetCount(oldList.Count);
			switch (count)
			{
			case 0:
				return;
			case 1:
				this.SetAt(0, oldList.EntryAt(0));
				return;
			case 2:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				return;
			case 3:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				return;
			case 4:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				return;
			case 5:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				this.SetAt(4, oldList.EntryAt(4));
				return;
			case 6:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				this.SetAt(4, oldList.EntryAt(4));
				this.SetAt(5, oldList.EntryAt(5));
				return;
			default:
				throw new ArgumentOutOfRangeException("oldList");
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0002CD64 File Offset: 0x0002BB64
		public void Promote(ArrayItemList<T> oldList)
		{
			int count = oldList.Count;
			if (this._entries.Length >= count)
			{
				this.SetCount(oldList.Count);
				for (int i = 0; i < count; i++)
				{
					this.SetAt(i, oldList.EntryAt(i));
				}
				return;
			}
			throw new ArgumentException(SR.Get("FrugalList_TargetMapCannotHoldAllData", new object[]
			{
				oldList.ToString(),
				this.ToString()
			}), "oldList");
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0002CDD8 File Offset: 0x0002BBD8
		public override T[] ToArray()
		{
			T[] array = new T[this._count];
			for (int i = 0; i < this._count; i++)
			{
				array[i] = this._entries[i];
			}
			return array;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0002CE18 File Offset: 0x0002BC18
		public override void CopyTo(T[] array, int index)
		{
			for (int i = 0; i < this._count; i++)
			{
				array[index + i] = this._entries[i];
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0002CE4B File Offset: 0x0002BC4B
		public override object Clone()
		{
			ArrayItemList<T> arrayItemList = new ArrayItemList<T>(this.Capacity);
			arrayItemList.Promote(this);
			return arrayItemList;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0002CE5F File Offset: 0x0002BC5F
		private void SetCount(int value)
		{
			if (value >= 0 && value <= this._entries.Length)
			{
				this._count = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0002CE82 File Offset: 0x0002BC82
		public override FrugalListBase<T>.Compacter NewCompacter(int newCount)
		{
			return new ArrayItemList<T>.ArrayCompacter(this, newCount);
		}

		// Token: 0x0400030C RID: 780
		private const int MINSIZE = 9;

		// Token: 0x0400030D RID: 781
		private const int GROWTH = 3;

		// Token: 0x0400030E RID: 782
		private const int LARGEGROWTH = 18;

		// Token: 0x0400030F RID: 783
		private T[] _entries;

		// Token: 0x0200012F RID: 303
		internal class ArrayCompacter : FrugalListBase<T>.Compacter
		{
			// Token: 0x06000D1D RID: 3357 RVA: 0x00044B1C File Offset: 0x0004391C
			public ArrayCompacter(ArrayItemList<T> store, int newCount) : base(store, newCount)
			{
				this._sourceArray = store._entries;
				int num = Math.Max(newCount + (newCount >> 2), 9);
				if (num + (num >> 2) >= this._sourceArray.Length)
				{
					this._targetStore = store;
				}
				else
				{
					this._targetStore = new ArrayItemList<T>(num);
				}
				this._targetArray = this._targetStore._entries;
			}

			// Token: 0x06000D1E RID: 3358 RVA: 0x00044B80 File Offset: 0x00043980
			protected override void IncludeOverride(int start, int end)
			{
				int num = end - start;
				Array.Copy(this._sourceArray, start, this._targetArray, this._validItemCount, num);
				this._validItemCount += num;
			}

			// Token: 0x06000D1F RID: 3359 RVA: 0x00044BB8 File Offset: 0x000439B8
			public override FrugalListBase<T> Finish()
			{
				T t = default(T);
				if (this._sourceArray == this._targetArray)
				{
					int i = this._validItemCount;
					int count = this._store.Count;
					while (i < count)
					{
						this._sourceArray[i] = t;
						i++;
					}
				}
				this._targetStore._count = this._validItemCount;
				return this._targetStore;
			}

			// Token: 0x0400059B RID: 1435
			private ArrayItemList<T> _targetStore;

			// Token: 0x0400059C RID: 1436
			private T[] _sourceArray;

			// Token: 0x0400059D RID: 1437
			private T[] _targetArray;
		}
	}
}
