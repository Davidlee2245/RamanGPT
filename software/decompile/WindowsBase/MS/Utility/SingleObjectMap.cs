using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x0200001C RID: 28
	internal sealed class SingleObjectMap : FrugalMapBase
	{
		// Token: 0x06000250 RID: 592 RVA: 0x00027665 File Offset: 0x00025C65
		public SingleObjectMap()
		{
			this._loneEntry.Key = int.MaxValue;
			this._loneEntry.Value = DependencyProperty.UnsetValue;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0002768D File Offset: 0x00025C8D
		public override FrugalMapStoreState InsertEntry(int key, object value)
		{
			if (2147483647 == this._loneEntry.Key || key == this._loneEntry.Key)
			{
				this._loneEntry.Key = key;
				this._loneEntry.Value = value;
				return FrugalMapStoreState.Success;
			}
			return FrugalMapStoreState.ThreeObjectMap;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000276CA File Offset: 0x00025CCA
		public override void RemoveEntry(int key)
		{
			if (key == this._loneEntry.Key)
			{
				this._loneEntry.Key = int.MaxValue;
				this._loneEntry.Value = DependencyProperty.UnsetValue;
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000276FA File Offset: 0x00025CFA
		public override object Search(int key)
		{
			if (key == this._loneEntry.Key)
			{
				return this._loneEntry.Value;
			}
			return DependencyProperty.UnsetValue;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0002771B File Offset: 0x00025D1B
		public override void Sort()
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0002771D File Offset: 0x00025D1D
		public override void GetKeyValuePair(int index, out int key, out object value)
		{
			if (index == 0)
			{
				value = this._loneEntry.Value;
				key = this._loneEntry.Key;
				return;
			}
			value = DependencyProperty.UnsetValue;
			key = int.MaxValue;
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00027755 File Offset: 0x00025D55
		public override void Iterate(ArrayList list, FrugalMapIterationCallback callback)
		{
			if (this.Count == 1)
			{
				callback(list, this._loneEntry.Key, this._loneEntry.Value);
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00027780 File Offset: 0x00025D80
		public override void Promote(FrugalMapBase newMap)
		{
			if (newMap.InsertEntry(this._loneEntry.Key, this._loneEntry.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000258 RID: 600 RVA: 0x000277D8 File Offset: 0x00025DD8
		public override int Count
		{
			get
			{
				if (2147483647 != this._loneEntry.Key)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x040007E0 RID: 2016
		private FrugalMapBase.Entry _loneEntry;
	}
}
