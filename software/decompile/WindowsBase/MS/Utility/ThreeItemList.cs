using System;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000015 RID: 21
	internal sealed class ThreeItemList<T> : FrugalListBase<T>
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x000256B2 File Offset: 0x00023CB2
		public override int Capacity
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000256B8 File Offset: 0x00023CB8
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

		// Token: 0x060001EA RID: 490 RVA: 0x0002570C File Offset: 0x00023D0C
		public override void Clear()
		{
			this._entry0 = default(T);
			this._entry1 = default(T);
			this._entry2 = default(T);
			this._count = 0;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00025739 File Offset: 0x00023D39
		public override bool Contains(T value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00025748 File Offset: 0x00023D48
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

		// Token: 0x060001ED RID: 493 RVA: 0x000257BC File Offset: 0x00023DBC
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

		// Token: 0x060001EE RID: 494 RVA: 0x00025849 File Offset: 0x00023E49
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

		// Token: 0x060001EF RID: 495 RVA: 0x00025884 File Offset: 0x00023E84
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

		// Token: 0x060001F0 RID: 496 RVA: 0x0002590C File Offset: 0x00023F0C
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

		// Token: 0x060001F1 RID: 497 RVA: 0x0002597A File Offset: 0x00023F7A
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

		// Token: 0x060001F2 RID: 498 RVA: 0x000259B0 File Offset: 0x00023FB0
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

		// Token: 0x060001F3 RID: 499 RVA: 0x00025A7E File Offset: 0x0002407E
		public void Promote(SingleItemList<T> oldList)
		{
			this.SetCount(oldList.Count);
			this.SetAt(0, oldList.EntryAt(0));
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00025A9C File Offset: 0x0002409C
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

		// Token: 0x060001F5 RID: 501 RVA: 0x00025B38 File Offset: 0x00024138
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

		// Token: 0x060001F6 RID: 502 RVA: 0x00025B8B File Offset: 0x0002418B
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

		// Token: 0x060001F7 RID: 503 RVA: 0x00025BCA File Offset: 0x000241CA
		public override object Clone()
		{
			ThreeItemList<T> threeItemList = new ThreeItemList<T>();
			threeItemList.Promote(this);
			return threeItemList;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00025BD8 File Offset: 0x000241D8
		private void SetCount(int value)
		{
			if (value >= 0 && value <= 3)
			{
				this._count = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x040007C7 RID: 1991
		private const int SIZE = 3;

		// Token: 0x040007C8 RID: 1992
		private T _entry0;

		// Token: 0x040007C9 RID: 1993
		private T _entry1;

		// Token: 0x040007CA RID: 1994
		private T _entry2;
	}
}
