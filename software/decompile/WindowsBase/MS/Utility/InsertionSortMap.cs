using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000024 RID: 36
	internal struct InsertionSortMap
	{
		// Token: 0x1700001E RID: 30
		public object this[int key]
		{
			get
			{
				if (this._mapStore != null)
				{
					return this._mapStore.Search(key);
				}
				return DependencyProperty.UnsetValue;
			}
			set
			{
				if (value == DependencyProperty.UnsetValue)
				{
					if (this._mapStore != null)
					{
						this._mapStore.RemoveEntry(key);
						if (this._mapStore.Count == 0)
						{
							this._mapStore = null;
						}
					}
					return;
				}
				if (this._mapStore == null)
				{
					this._mapStore = new LargeSortedObjectMap();
				}
				FrugalMapStoreState frugalMapStoreState = this._mapStore.InsertEntry(key, value);
				if (frugalMapStoreState == FrugalMapStoreState.Success)
				{
					return;
				}
				if (FrugalMapStoreState.SortedArray == frugalMapStoreState)
				{
					LargeSortedObjectMap largeSortedObjectMap = new LargeSortedObjectMap();
					this._mapStore.Promote(largeSortedObjectMap);
					this._mapStore = largeSortedObjectMap;
					this._mapStore.InsertEntry(key, value);
					return;
				}
				throw new InvalidOperationException(SR.Get("FrugalMap_CannotPromoteBeyondHashtable"));
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00029CEC File Offset: 0x000282EC
		public void Sort()
		{
			if (this._mapStore != null)
			{
				this._mapStore.Sort();
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00029D01 File Offset: 0x00028301
		public void GetKeyValuePair(int index, out int key, out object value)
		{
			if (this._mapStore != null)
			{
				this._mapStore.GetKeyValuePair(index, out key, out value);
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00029D24 File Offset: 0x00028324
		public void Iterate(ArrayList list, FrugalMapIterationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (this._mapStore != null)
			{
				this._mapStore.Iterate(list, callback);
				return;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00029D58 File Offset: 0x00028358
		public int Count
		{
			get
			{
				if (this._mapStore != null)
				{
					return this._mapStore.Count;
				}
				return 0;
			}
		}

		// Token: 0x04000804 RID: 2052
		internal LargeSortedObjectMap _mapStore;
	}
}
