using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000017 RID: 23
	internal sealed class ArrayItemList<T> : FrugalListBase<T>
	{
		// Token: 0x0600020C RID: 524 RVA: 0x000256AA File Offset: 0x00023CAA
		public ArrayItemList()
		{
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00026764 File Offset: 0x00024D64
		public ArrayItemList(int size)
		{
			size += 2;
			size -= size % 3;
			this._entries = new T[size];
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00026784 File Offset: 0x00024D84
		public ArrayItemList(ICollection collection)
		{
			if (collection != null)
			{
				this._count = collection.Count;
				this._entries = new T[this._count];
				collection.CopyTo(this._entries, 0);
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000267B9 File Offset: 0x00024DB9
		public ArrayItemList(ICollection<T> collection)
		{
			if (collection != null)
			{
				this._count = collection.Count;
				this._entries = new T[this._count];
				collection.CopyTo(this._entries, 0);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000210 RID: 528 RVA: 0x000267EE File Offset: 0x00024DEE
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

		// Token: 0x06000211 RID: 529 RVA: 0x00026804 File Offset: 0x00024E04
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

		// Token: 0x06000212 RID: 530 RVA: 0x000268C4 File Offset: 0x00024EC4
		public override void Clear()
		{
			for (int i = 0; i < this._count; i++)
			{
				this._entries[i] = default(T);
			}
			this._count = 0;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00025739 File Offset: 0x00023D39
		public override bool Contains(T value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00026900 File Offset: 0x00024F00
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

		// Token: 0x06000215 RID: 533 RVA: 0x00026944 File Offset: 0x00024F44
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

		// Token: 0x06000216 RID: 534 RVA: 0x000269AC File Offset: 0x00024FAC
		public override void SetAt(int index, T value)
		{
			this._entries[index] = value;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000269BC File Offset: 0x00024FBC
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

		// Token: 0x06000218 RID: 536 RVA: 0x00026A08 File Offset: 0x00025008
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

		// Token: 0x06000219 RID: 537 RVA: 0x00026A64 File Offset: 0x00025064
		public override T EntryAt(int index)
		{
			return this._entries[index];
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00026A74 File Offset: 0x00025074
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

		// Token: 0x0600021B RID: 539 RVA: 0x00026AD0 File Offset: 0x000250D0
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

		// Token: 0x0600021C RID: 540 RVA: 0x00026C50 File Offset: 0x00025250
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

		// Token: 0x0600021D RID: 541 RVA: 0x00026CC4 File Offset: 0x000252C4
		public override T[] ToArray()
		{
			T[] array = new T[this._count];
			for (int i = 0; i < this._count; i++)
			{
				array[i] = this._entries[i];
			}
			return array;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00026D04 File Offset: 0x00025304
		public override void CopyTo(T[] array, int index)
		{
			for (int i = 0; i < this._count; i++)
			{
				array[index + i] = this._entries[i];
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00026D37 File Offset: 0x00025337
		public override object Clone()
		{
			ArrayItemList<T> arrayItemList = new ArrayItemList<T>(this.Capacity);
			arrayItemList.Promote(this);
			return arrayItemList;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00026D4B File Offset: 0x0002534B
		private void SetCount(int value)
		{
			if (value >= 0 && value <= this._entries.Length)
			{
				this._count = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00026D6E File Offset: 0x0002536E
		public override FrugalListBase<T>.Compacter NewCompacter(int newCount)
		{
			return new ArrayItemList<T>.ArrayCompacter(this, newCount);
		}

		// Token: 0x040007D2 RID: 2002
		private const int MINSIZE = 9;

		// Token: 0x040007D3 RID: 2003
		private const int GROWTH = 3;

		// Token: 0x040007D4 RID: 2004
		private const int LARGEGROWTH = 18;

		// Token: 0x040007D5 RID: 2005
		private T[] _entries;

		// Token: 0x020002BF RID: 703
		internal class ArrayCompacter : FrugalListBase<T>.Compacter
		{
			// Token: 0x0600150E RID: 5390 RVA: 0x0005F9EC File Offset: 0x0005DFEC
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

			// Token: 0x0600150F RID: 5391 RVA: 0x0005FA50 File Offset: 0x0005E050
			protected override void IncludeOverride(int start, int end)
			{
				int num = end - start;
				Array.Copy(this._sourceArray, start, this._targetArray, this._validItemCount, num);
				this._validItemCount += num;
			}

			// Token: 0x06001510 RID: 5392 RVA: 0x0005FA88 File Offset: 0x0005E088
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

			// Token: 0x040017D9 RID: 6105
			private ArrayItemList<T> _targetStore;

			// Token: 0x040017DA RID: 6106
			private T[] _sourceArray;

			// Token: 0x040017DB RID: 6107
			private T[] _targetArray;
		}
	}
}
