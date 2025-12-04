using System;

namespace System.Xaml.MS.Impl
{
	// Token: 0x0200006B RID: 107
	internal sealed class SingleItemList<T> : FrugalListBase<T>
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0001AAB5 File Offset: 0x000198B5
		public override int Capacity
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0002B5EB File Offset: 0x0002A3EB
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

		// Token: 0x06000502 RID: 1282 RVA: 0x0002B60D File Offset: 0x0002A40D
		public override void Clear()
		{
			this._loneEntry = default(T);
			this._count = 0;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0002B622 File Offset: 0x0002A422
		public override bool Contains(T value)
		{
			return this._loneEntry.Equals(value);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0002B63B File Offset: 0x0002A43B
		public override int IndexOf(T value)
		{
			if (this._loneEntry.Equals(value))
			{
				return 0;
			}
			return -1;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0002B659 File Offset: 0x0002A459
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

		// Token: 0x06000506 RID: 1286 RVA: 0x0002B688 File Offset: 0x0002A488
		public override void SetAt(int index, T value)
		{
			this._loneEntry = value;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0002B691 File Offset: 0x0002A491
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

		// Token: 0x06000508 RID: 1288 RVA: 0x0002B6C9 File Offset: 0x0002A4C9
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

		// Token: 0x06000509 RID: 1289 RVA: 0x0002B6F3 File Offset: 0x0002A4F3
		public override T EntryAt(int index)
		{
			return this._loneEntry;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0002B6FC File Offset: 0x0002A4FC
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

		// Token: 0x0600050B RID: 1291 RVA: 0x0002B754 File Offset: 0x0002A554
		public void Promote(SingleItemList<T> oldList)
		{
			this.SetCount(oldList.Count);
			this.SetAt(0, oldList.EntryAt(0));
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0002B770 File Offset: 0x0002A570
		public override T[] ToArray()
		{
			return new T[]
			{
				this._loneEntry
			};
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0002B785 File Offset: 0x0002A585
		public override void CopyTo(T[] array, int index)
		{
			array[index] = this._loneEntry;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0002B794 File Offset: 0x0002A594
		public override object Clone()
		{
			SingleItemList<T> singleItemList = new SingleItemList<T>();
			singleItemList.Promote(this);
			return singleItemList;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0002B7A2 File Offset: 0x0002A5A2
		private void SetCount(int value)
		{
			if (value >= 0 && value <= 1)
			{
				this._count = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x040002FF RID: 767
		private const int SIZE = 1;

		// Token: 0x04000300 RID: 768
		private T _loneEntry;
	}
}
