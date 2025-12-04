using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x0200001D RID: 29
	internal sealed class ThreeObjectMap : FrugalMapBase
	{
		// Token: 0x06000259 RID: 601 RVA: 0x000277F0 File Offset: 0x00025DF0
		public override FrugalMapStoreState InsertEntry(int key, object value)
		{
			switch (this._count)
			{
			case 1:
				if (this._entry0.Key == key)
				{
					this._entry0.Value = value;
					return FrugalMapStoreState.Success;
				}
				break;
			case 2:
				if (this._entry0.Key == key)
				{
					this._entry0.Value = value;
					return FrugalMapStoreState.Success;
				}
				if (this._entry1.Key == key)
				{
					this._entry1.Value = value;
					return FrugalMapStoreState.Success;
				}
				break;
			case 3:
				if (this._entry0.Key == key)
				{
					this._entry0.Value = value;
					return FrugalMapStoreState.Success;
				}
				if (this._entry1.Key == key)
				{
					this._entry1.Value = value;
					return FrugalMapStoreState.Success;
				}
				if (this._entry2.Key == key)
				{
					this._entry2.Value = value;
					return FrugalMapStoreState.Success;
				}
				break;
			}
			if (3 > this._count)
			{
				switch (this._count)
				{
				case 0:
					this._entry0.Key = key;
					this._entry0.Value = value;
					this._sorted = true;
					break;
				case 1:
					this._entry1.Key = key;
					this._entry1.Value = value;
					this._sorted = false;
					break;
				case 2:
					this._entry2.Key = key;
					this._entry2.Value = value;
					this._sorted = false;
					break;
				}
				this._count += 1;
				return FrugalMapStoreState.Success;
			}
			return FrugalMapStoreState.SixObjectMap;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00027964 File Offset: 0x00025F64
		public override void RemoveEntry(int key)
		{
			switch (this._count)
			{
			case 1:
				if (this._entry0.Key == key)
				{
					this._entry0.Key = int.MaxValue;
					this._entry0.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				break;
			case 2:
				if (this._entry0.Key == key)
				{
					this._entry0 = this._entry1;
					this._entry1.Key = int.MaxValue;
					this._entry1.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry1.Key == key)
				{
					this._entry1.Key = int.MaxValue;
					this._entry1.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				break;
			case 3:
				if (this._entry0.Key == key)
				{
					this._entry0 = this._entry1;
					this._entry1 = this._entry2;
					this._entry2.Key = int.MaxValue;
					this._entry2.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry1.Key == key)
				{
					this._entry1 = this._entry2;
					this._entry2.Key = int.MaxValue;
					this._entry2.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry2.Key == key)
				{
					this._entry2.Key = int.MaxValue;
					this._entry2.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00027B38 File Offset: 0x00026138
		public override object Search(int key)
		{
			if (this._count > 0)
			{
				if (this._entry0.Key == key)
				{
					return this._entry0.Value;
				}
				if (this._count > 1)
				{
					if (this._entry1.Key == key)
					{
						return this._entry1.Value;
					}
					if (this._count > 2 && this._entry2.Key == key)
					{
						return this._entry2.Value;
					}
				}
			}
			return DependencyProperty.UnsetValue;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00027BB4 File Offset: 0x000261B4
		public override void Sort()
		{
			if (!this._sorted && this._count > 1)
			{
				if (this._entry0.Key > this._entry1.Key)
				{
					FrugalMapBase.Entry entry = this._entry0;
					this._entry0 = this._entry1;
					this._entry1 = entry;
				}
				if (this._count > 2 && this._entry1.Key > this._entry2.Key)
				{
					FrugalMapBase.Entry entry = this._entry1;
					this._entry1 = this._entry2;
					this._entry2 = entry;
					if (this._entry0.Key > this._entry1.Key)
					{
						entry = this._entry0;
						this._entry0 = this._entry1;
						this._entry1 = entry;
					}
				}
				this._sorted = true;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00027C80 File Offset: 0x00026280
		public override void GetKeyValuePair(int index, out int key, out object value)
		{
			if (index >= (int)this._count)
			{
				key = int.MaxValue;
				value = DependencyProperty.UnsetValue;
				throw new ArgumentOutOfRangeException("index");
			}
			switch (index)
			{
			case 0:
				key = this._entry0.Key;
				value = this._entry0.Value;
				return;
			case 1:
				key = this._entry1.Key;
				value = this._entry1.Value;
				return;
			case 2:
				key = this._entry2.Key;
				value = this._entry2.Value;
				return;
			default:
				key = int.MaxValue;
				value = DependencyProperty.UnsetValue;
				return;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00027D24 File Offset: 0x00026324
		public override void Iterate(ArrayList list, FrugalMapIterationCallback callback)
		{
			if (this._count > 0)
			{
				if (this._count >= 1)
				{
					callback(list, this._entry0.Key, this._entry0.Value);
				}
				if (this._count >= 2)
				{
					callback(list, this._entry1.Key, this._entry1.Value);
				}
				if (this._count == 3)
				{
					callback(list, this._entry2.Key, this._entry2.Value);
				}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00027DAC File Offset: 0x000263AC
		public override void Promote(FrugalMapBase newMap)
		{
			if (newMap.InsertEntry(this._entry0.Key, this._entry0.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
			if (newMap.InsertEntry(this._entry1.Key, this._entry1.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
			if (newMap.InsertEntry(this._entry2.Key, this._entry2.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00027E9A File Offset: 0x0002649A
		public override int Count
		{
			get
			{
				return (int)this._count;
			}
		}

		// Token: 0x040007E1 RID: 2017
		private const int SIZE = 3;

		// Token: 0x040007E2 RID: 2018
		private ushort _count;

		// Token: 0x040007E3 RID: 2019
		private bool _sorted;

		// Token: 0x040007E4 RID: 2020
		private FrugalMapBase.Entry _entry0;

		// Token: 0x040007E5 RID: 2021
		private FrugalMapBase.Entry _entry1;

		// Token: 0x040007E6 RID: 2022
		private FrugalMapBase.Entry _entry2;
	}
}
