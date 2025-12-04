using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xaml.MS.Impl
{
	// Token: 0x02000070 RID: 112
	internal struct FrugalStructList<T>
	{
		// Token: 0x0600055D RID: 1373 RVA: 0x0002D286 File Offset: 0x0002C086
		public FrugalStructList(int size)
		{
			this._listStore = null;
			this.Capacity = size;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0002D298 File Offset: 0x0002C098
		public FrugalStructList(ICollection collection)
		{
			if (collection.Count > 6)
			{
				this._listStore = new ArrayItemList<T>(collection);
				return;
			}
			this._listStore = null;
			this.Capacity = collection.Count;
			foreach (object obj in collection)
			{
				T value = (T)((object)obj);
				this.Add(value);
			}
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0002D318 File Offset: 0x0002C118
		public FrugalStructList(ICollection<T> collection)
		{
			if (collection.Count > 6)
			{
				this._listStore = new ArrayItemList<T>(collection);
				return;
			}
			this._listStore = null;
			this.Capacity = collection.Count;
			foreach (T value in collection)
			{
				this.Add(value);
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0002D38C File Offset: 0x0002C18C
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x0002D3A4 File Offset: 0x0002C1A4
		public int Capacity
		{
			get
			{
				if (this._listStore != null)
				{
					return this._listStore.Capacity;
				}
				return 0;
			}
			set
			{
				int num = 0;
				if (this._listStore != null)
				{
					num = this._listStore.Capacity;
				}
				if (num < value)
				{
					FrugalListBase<T> frugalListBase;
					if (value == 1)
					{
						frugalListBase = new SingleItemList<T>();
					}
					else if (value <= 3)
					{
						frugalListBase = new ThreeItemList<T>();
					}
					else if (value <= 6)
					{
						frugalListBase = new SixItemList<T>();
					}
					else
					{
						frugalListBase = new ArrayItemList<T>(value);
					}
					if (this._listStore != null)
					{
						frugalListBase.Promote(this._listStore);
					}
					this._listStore = frugalListBase;
				}
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0002D411 File Offset: 0x0002C211
		public int Count
		{
			get
			{
				if (this._listStore != null)
				{
					return this._listStore.Count;
				}
				return 0;
			}
		}

		// Token: 0x17000188 RID: 392
		public T this[int index]
		{
			get
			{
				if (this._listStore != null && index < this._listStore.Count && index >= 0)
				{
					return this._listStore.EntryAt(index);
				}
				throw new ArgumentOutOfRangeException("index");
			}
			set
			{
				if (this._listStore != null && index < this._listStore.Count && index >= 0)
				{
					this._listStore.SetAt(index, value);
					return;
				}
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0002D490 File Offset: 0x0002C290
		public int Add(T value)
		{
			if (this._listStore == null)
			{
				this._listStore = new SingleItemList<T>();
			}
			FrugalListStoreState frugalListStoreState = this._listStore.Add(value);
			if (frugalListStoreState != FrugalListStoreState.Success)
			{
				if (FrugalListStoreState.ThreeItemList == frugalListStoreState)
				{
					ThreeItemList<T> threeItemList = new ThreeItemList<T>();
					threeItemList.Promote(this._listStore);
					threeItemList.Add(value);
					this._listStore = threeItemList;
				}
				else if (FrugalListStoreState.SixItemList == frugalListStoreState)
				{
					SixItemList<T> sixItemList = new SixItemList<T>();
					sixItemList.Promote(this._listStore);
					this._listStore = sixItemList;
					sixItemList.Add(value);
					this._listStore = sixItemList;
				}
				else
				{
					if (FrugalListStoreState.Array != frugalListStoreState)
					{
						throw new InvalidOperationException(SR.Get("FrugalList_CannotPromoteBeyondArray"));
					}
					ArrayItemList<T> arrayItemList = new ArrayItemList<T>(this._listStore.Count + 1);
					arrayItemList.Promote(this._listStore);
					this._listStore = arrayItemList;
					arrayItemList.Add(value);
					this._listStore = arrayItemList;
				}
			}
			return this._listStore.Count - 1;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0002D570 File Offset: 0x0002C370
		public void Clear()
		{
			if (this._listStore != null)
			{
				this._listStore.Clear();
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0002D585 File Offset: 0x0002C385
		public bool Contains(T value)
		{
			return this._listStore != null && this._listStore.Count > 0 && this._listStore.Contains(value);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0002D5AB File Offset: 0x0002C3AB
		public int IndexOf(T value)
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				return this._listStore.IndexOf(value);
			}
			return -1;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0002D5D4 File Offset: 0x0002C3D4
		public void Insert(int index, T value)
		{
			if (index == 0 || (this._listStore != null && index <= this._listStore.Count && index >= 0))
			{
				int capacity = 1;
				if (this._listStore != null && this._listStore.Count == this._listStore.Capacity)
				{
					capacity = this.Capacity + 1;
				}
				this.Capacity = capacity;
				this._listStore.Insert(index, value);
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0002D648 File Offset: 0x0002C448
		public bool Remove(T value)
		{
			return this._listStore != null && this._listStore.Count > 0 && this._listStore.Remove(value);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002D66E File Offset: 0x0002C46E
		public void RemoveAt(int index)
		{
			if (this._listStore != null && index < this._listStore.Count && index >= 0)
			{
				this._listStore.RemoveAt(index);
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0002D6A4 File Offset: 0x0002C4A4
		public void EnsureIndex(int index)
		{
			if (index >= 0)
			{
				int num = index + 1 - this.Count;
				if (num > 0)
				{
					this.Capacity = index + 1;
					T value = default(T);
					for (int i = 0; i < num; i++)
					{
						this._listStore.Add(value);
					}
				}
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0002D6F9 File Offset: 0x0002C4F9
		public T[] ToArray()
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				return this._listStore.ToArray();
			}
			return null;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0002D71E File Offset: 0x0002C51E
		public void CopyTo(T[] array, int index)
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				this._listStore.CopyTo(array, index);
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0002D744 File Offset: 0x0002C544
		public FrugalStructList<T> Clone()
		{
			FrugalStructList<T> result = default(FrugalStructList<T>);
			if (this._listStore != null)
			{
				result._listStore = (FrugalListBase<T>)this._listStore.Clone();
			}
			return result;
		}

		// Token: 0x04000311 RID: 785
		internal FrugalListBase<T> _listStore;
	}
}
