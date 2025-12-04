using System;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000014 RID: 20
	internal sealed class SingleItemList<T> : FrugalListBase<T>
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0002537C File Offset: 0x0002397C
		public override int Capacity
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000254D7 File Offset: 0x00023AD7
		public override FrugalListStoreState Add(T value)
		{
			if (this._count == 0)
			{
				this._loneEntry = value;
				this._count++;
				return FrugalListStoreState.Success;
			}
			return FrugalListStoreState.ThreeItemList;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000254F9 File Offset: 0x00023AF9
		public override void Clear()
		{
			this._loneEntry = default(T);
			this._count = 0;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0002550E File Offset: 0x00023B0E
		public override bool Contains(T value)
		{
			return this._loneEntry.Equals(value);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00025527 File Offset: 0x00023B27
		public override int IndexOf(T value)
		{
			if (this._loneEntry.Equals(value))
			{
				return 0;
			}
			return -1;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00025545 File Offset: 0x00023B45
		public override void Insert(int index, T value)
		{
			if (this._count < 1 && index < 1)
			{
				this._loneEntry = value;
				this._count++;
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00025574 File Offset: 0x00023B74
		public override void SetAt(int index, T value)
		{
			this._loneEntry = value;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0002557D File Offset: 0x00023B7D
		public override bool Remove(T value)
		{
			if (this._loneEntry.Equals(value))
			{
				this._loneEntry = default(T);
				this._count--;
				return true;
			}
			return false;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000255B5 File Offset: 0x00023BB5
		public override void RemoveAt(int index)
		{
			if (index == 0)
			{
				this._loneEntry = default(T);
				this._count--;
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000255DF File Offset: 0x00023BDF
		public override T EntryAt(int index)
		{
			return this._loneEntry;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000255E8 File Offset: 0x00023BE8
		public override void Promote(FrugalListBase<T> oldList)
		{
			if (1 == oldList.Count)
			{
				this.SetCount(1);
				this.SetAt(0, oldList.EntryAt(0));
				return;
			}
			throw new ArgumentException(SR.Get("FrugalList_TargetMapCannotHoldAllData", new object[]
			{
				oldList.ToString(),
				this.ToString()
			}), "oldList");
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00025640 File Offset: 0x00023C40
		public void Promote(SingleItemList<T> oldList)
		{
			this.SetCount(oldList.Count);
			this.SetAt(0, oldList.EntryAt(0));
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0002565C File Offset: 0x00023C5C
		public override T[] ToArray()
		{
			return new T[]
			{
				this._loneEntry
			};
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00025671 File Offset: 0x00023C71
		public override void CopyTo(T[] array, int index)
		{
			array[index] = this._loneEntry;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00025680 File Offset: 0x00023C80
		public override object Clone()
		{
			SingleItemList<T> singleItemList = new SingleItemList<T>();
			singleItemList.Promote(this);
			return singleItemList;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0002568E File Offset: 0x00023C8E
		private void SetCount(int value)
		{
			if (value >= 0 && value <= 1)
			{
				this._count = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x040007C5 RID: 1989
		private const int SIZE = 1;

		// Token: 0x040007C6 RID: 1990
		private T _loneEntry;
	}
}
