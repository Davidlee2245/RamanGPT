using System;

namespace System.Xaml.MS.Impl
{
	// Token: 0x0200006C RID: 108
	internal sealed class ThreeItemList<T> : FrugalListBase<T>
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0002B7C6 File Offset: 0x0002A5C6
		public override int Capacity
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0002B7CC File Offset: 0x0002A5CC
		public override FrugalListStoreState Add(T value)
		{
			switch (this._count)
			{
			case 0:
				this._entry0 = value;
				break;
			case 1:
				this._entry1 = value;
				break;
			case 2:
				this._entry2 = value;
				break;
			default:
				return FrugalListStoreState.SixItemList;
			}
			this._count++;
			return FrugalListStoreState.Success;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0002B820 File Offset: 0x0002A620
		public override void Clear()
		{
			this._entry0 = default(T);
			this._entry1 = default(T);
			this._entry2 = default(T);
			this._count = 0;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0002B84D File Offset: 0x0002A64D
		public override bool Contains(T value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0002B85C File Offset: 0x0002A65C
		public override int IndexOf(T value)
		{
			if (this._entry0.Equals(value))
			{
				return 0;
			}
			if (this._count > 1)
			{
				if (this._entry1.Equals(value))
				{
					return 1;
				}
				if (3 == this._count && this._entry2.Equals(value))
				{
					return 2;
				}
			}
			return -1;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0002B8D0 File Offset: 0x0002A6D0
		public override void Insert(int index, T value)
		{
			if (this._count < 3)
			{
				switch (index)
				{
				case 0:
					this._entry2 = this._entry1;
					this._entry1 = this._entry0;
					this._entry0 = value;
					break;
				case 1:
					this._entry2 = this._entry1;
					this._entry1 = value;
					break;
				case 2:
					this._entry2 = value;
					break;
				default:
					throw new ArgumentOutOfRangeException("index");
				}
				this._count++;
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0002B95D File Offset: 0x0002A75D
		public override void SetAt(int index, T value)
		{
			switch (index)
			{
			case 0:
				this._entry0 = value;
				return;
			case 1:
				this._entry1 = value;
				return;
			case 2:
				this._entry2 = value;
				return;
			default:
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0002B998 File Offset: 0x0002A798
		public override bool Remove(T value)
		{
			if (this._entry0.Equals(value))
			{
				this.RemoveAt(0);
				return true;
			}
			if (this._count > 1)
			{
				if (this._entry1.Equals(value))
				{
					this.RemoveAt(1);
					return true;
				}
				if (3 == this._count && this._entry2.Equals(value))
				{
					this.RemoveAt(2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0002BA20 File Offset: 0x0002A820
		public override void RemoveAt(int index)
		{
			switch (index)
			{
			case 0:
				this._entry0 = this._entry1;
				this._entry1 = this._entry2;
				break;
			case 1:
				this._entry1 = this._entry2;
				break;
			case 2:
				break;
			default:
				throw new ArgumentOutOfRangeException("index");
			}
			this._entry2 = default(T);
			this._count--;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0002BA8E File Offset: 0x0002A88E
		public override T EntryAt(int index)
		{
			switch (index)
			{
			case 0:
				return this._entry0;
			case 1:
				return this._entry1;
			case 2:
				return this._entry2;
			default:
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0002BAC4 File Offset: 0x0002A8C4
		public override void Promote(FrugalListBase<T> oldList)
		{
			int count = oldList.Count;
			if (3 < count)
			{
				throw new ArgumentException(SR.Get("FrugalList_TargetMapCannotHoldAllData", new object[]
				{
					oldList.ToString(),
					this.ToString()
				}), "oldList");
			}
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
			default:
				throw new ArgumentOutOfRangeException("oldList");
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0002BB92 File Offset: 0x0002A992
		public void Promote(SingleItemList<T> oldList)
		{
			this.SetCount(oldList.Count);
			this.SetAt(0, oldList.EntryAt(0));
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0002BBB0 File Offset: 0x0002A9B0
		public void Promote(ThreeItemList<T> oldList)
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
			default:
				throw new ArgumentOutOfRangeException("oldList");
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0002BC4C File Offset: 0x0002AA4C
		public override T[] ToArray()
		{
			T[] array = new T[this._count];
			array[0] = this._entry0;
			if (this._count >= 2)
			{
				array[1] = this._entry1;
				if (this._count == 3)
				{
					array[2] = this._entry2;
				}
			}
			return array;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0002BC9F File Offset: 0x0002AA9F
		public override void CopyTo(T[] array, int index)
		{
			array[index] = this._entry0;
			if (this._count >= 2)
			{
				array[index + 1] = this._entry1;
				if (this._count == 3)
				{
					array[index + 2] = this._entry2;
				}
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0002BCDE File Offset: 0x0002AADE
		public override object Clone()
		{
			ThreeItemList<T> threeItemList = new ThreeItemList<T>();
			threeItemList.Promote(this);
			return threeItemList;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0002BCEC File Offset: 0x0002AAEC
		private void SetCount(int value)
		{
			if (value >= 0 && value <= 3)
			{
				this._count = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x04000301 RID: 769
		private const int SIZE = 3;

		// Token: 0x04000302 RID: 770
		private T _entry0;

		// Token: 0x04000303 RID: 771
		private T _entry1;

		// Token: 0x04000304 RID: 772
		private T _entry2;
	}
}
