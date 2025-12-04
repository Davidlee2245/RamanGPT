using System;

namespace System.Xaml.MS.Impl
{
	// Token: 0x0200006F RID: 111
	internal class FrugalObjectList<T>
	{
		// Token: 0x0600054B RID: 1355 RVA: 0x0001A070 File Offset: 0x00018E70
		public FrugalObjectList()
		{
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0002CE8B File Offset: 0x0002BC8B
		public FrugalObjectList(int size)
		{
			this.Capacity = size;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0002CE9A File Offset: 0x0002BC9A
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x0002CEB4 File Offset: 0x0002BCB4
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

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0002CF21 File Offset: 0x0002BD21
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

		// Token: 0x17000185 RID: 389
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

		// Token: 0x06000552 RID: 1362 RVA: 0x0002CFA0 File Offset: 0x0002BDA0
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

		// Token: 0x06000553 RID: 1363 RVA: 0x0002D080 File Offset: 0x0002BE80
		public void Clear()
		{
			if (this._listStore != null)
			{
				this._listStore.Clear();
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0002D095 File Offset: 0x0002BE95
		public bool Contains(T value)
		{
			return this._listStore != null && this._listStore.Count > 0 && this._listStore.Contains(value);
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0002D0BB File Offset: 0x0002BEBB
		public int IndexOf(T value)
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				return this._listStore.IndexOf(value);
			}
			return -1;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0002D0E4 File Offset: 0x0002BEE4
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

		// Token: 0x06000557 RID: 1367 RVA: 0x0002D158 File Offset: 0x0002BF58
		public bool Remove(T value)
		{
			return this._listStore != null && this._listStore.Count > 0 && this._listStore.Remove(value);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0002D17E File Offset: 0x0002BF7E
		public void RemoveAt(int index)
		{
			if (this._listStore != null && index < this._listStore.Count && index >= 0)
			{
				this._listStore.RemoveAt(index);
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0002D1B4 File Offset: 0x0002BFB4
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

		// Token: 0x0600055A RID: 1370 RVA: 0x0002D209 File Offset: 0x0002C009
		public T[] ToArray()
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				return this._listStore.ToArray();
			}
			return null;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0002D22E File Offset: 0x0002C02E
		public void CopyTo(T[] array, int index)
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				this._listStore.CopyTo(array, index);
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0002D254 File Offset: 0x0002C054
		public FrugalObjectList<T> Clone()
		{
			FrugalObjectList<T> frugalObjectList = new FrugalObjectList<T>();
			if (this._listStore != null)
			{
				frugalObjectList._listStore = (FrugalListBase<T>)this._listStore.Clone();
			}
			return frugalObjectList;
		}

		// Token: 0x04000310 RID: 784
		internal FrugalListBase<T> _listStore;

		// Token: 0x02000130 RID: 304
		protected class Compacter
		{
			// Token: 0x06000D20 RID: 3360 RVA: 0x00044C1C File Offset: 0x00043A1C
			public Compacter(FrugalObjectList<T> list, int newCount)
			{
				this._list = list;
				FrugalListBase<T> listStore = this._list._listStore;
				this._storeCompacter = ((listStore != null) ? listStore.NewCompacter(newCount) : null);
			}

			// Token: 0x06000D21 RID: 3361 RVA: 0x00044C55 File Offset: 0x00043A55
			public void Include(int start, int end)
			{
				this._storeCompacter.Include(start, end);
			}

			// Token: 0x06000D22 RID: 3362 RVA: 0x00044C64 File Offset: 0x00043A64
			public void Finish()
			{
				if (this._storeCompacter != null)
				{
					this._list._listStore = this._storeCompacter.Finish();
				}
			}

			// Token: 0x0400059E RID: 1438
			private FrugalObjectList<T> _list;

			// Token: 0x0400059F RID: 1439
			private FrugalListBase<T>.Compacter _storeCompacter;
		}
	}
}
