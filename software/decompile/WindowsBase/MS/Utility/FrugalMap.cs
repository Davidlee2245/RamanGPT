using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000022 RID: 34
	[FriendAccessAllowed]
	internal struct FrugalMap
	{
		// Token: 0x1700001B RID: 27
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
					this._mapStore = new SingleObjectMap();
				}
				FrugalMapStoreState frugalMapStoreState = this._mapStore.InsertEntry(key, value);
				if (frugalMapStoreState == FrugalMapStoreState.Success)
				{
					return;
				}
				FrugalMapBase frugalMapBase;
				if (FrugalMapStoreState.ThreeObjectMap == frugalMapStoreState)
				{
					frugalMapBase = new ThreeObjectMap();
				}
				else if (FrugalMapStoreState.SixObjectMap == frugalMapStoreState)
				{
					frugalMapBase = new SixObjectMap();
				}
				else if (FrugalMapStoreState.Array == frugalMapStoreState)
				{
					frugalMapBase = new ArrayObjectMap();
				}
				else if (FrugalMapStoreState.SortedArray == frugalMapStoreState)
				{
					frugalMapBase = new SortedObjectMap();
				}
				else
				{
					if (FrugalMapStoreState.Hashtable != frugalMapStoreState)
					{
						throw new InvalidOperationException(SR.Get("FrugalMap_CannotPromoteBeyondHashtable"));
					}
					frugalMapBase = new HashObjectMap();
				}
				this._mapStore.Promote(frugalMapBase);
				this._mapStore = frugalMapBase;
				this._mapStore.InsertEntry(key, value);
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0002981F File Offset: 0x00027E1F
		public void Sort()
		{
			if (this._mapStore != null)
			{
				this._mapStore.Sort();
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00029834 File Offset: 0x00027E34
		public void GetKeyValuePair(int index, out int key, out object value)
		{
			if (this._mapStore != null)
			{
				this._mapStore.GetKeyValuePair(index, out key, out value);
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00029857 File Offset: 0x00027E57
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0002988B File Offset: 0x00027E8B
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

		// Token: 0x040007FF RID: 2047
		internal FrugalMapBase _mapStore;
	}
}
