using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000019 RID: 25
	[FriendAccessAllowed]
	internal struct FrugalStructList<T>
	{
		// Token: 0x06000234 RID: 564 RVA: 0x00027172 File Offset: 0x00025772
		public FrugalStructList(int size)
		{
			this._listStore = null;
			this.Capacity = size;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00027184 File Offset: 0x00025784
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

		// Token: 0x06000236 RID: 566 RVA: 0x00027204 File Offset: 0x00025804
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000237 RID: 567 RVA: 0x00027278 File Offset: 0x00025878
		// (set) Token: 0x06000238 RID: 568 RVA: 0x00027290 File Offset: 0x00025890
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000239 RID: 569 RVA: 0x000272FD File Offset: 0x000258FD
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

		// Token: 0x17000013 RID: 19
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

		// Token: 0x0600023C RID: 572 RVA: 0x0002737C File Offset: 0x0002597C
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

		// Token: 0x0600023D RID: 573 RVA: 0x0002745C File Offset: 0x00025A5C
		public void Clear()
		{
			if (this._listStore != null)
			{
				this._listStore.Clear();
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00027471 File Offset: 0x00025A71
		public bool Contains(T value)
		{
			return this._listStore != null && this._listStore.Count > 0 && this._listStore.Contains(value);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00027497 File Offset: 0x00025A97
		public int IndexOf(T value)
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				return this._listStore.IndexOf(value);
			}
			return -1;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000274C0 File Offset: 0x00025AC0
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

		// Token: 0x06000241 RID: 577 RVA: 0x00027534 File Offset: 0x00025B34
		public bool Remove(T value)
		{
			return this._listStore != null && this._listStore.Count > 0 && this._listStore.Remove(value);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0002755A File Offset: 0x00025B5A
		public void RemoveAt(int index)
		{
			if (this._listStore != null && index < this._listStore.Count && index >= 0)
			{
				this._listStore.RemoveAt(index);
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00027590 File Offset: 0x00025B90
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

		// Token: 0x06000244 RID: 580 RVA: 0x000275E5 File Offset: 0x00025BE5
		public T[] ToArray()
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				return this._listStore.ToArray();
			}
			return null;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0002760A File Offset: 0x00025C0A
		public void CopyTo(T[] array, int index)
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				this._listStore.CopyTo(array, index);
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00027630 File Offset: 0x00025C30
		public FrugalStructList<T> Clone()
		{
			FrugalStructList<T> result = default(FrugalStructList<T>);
			if (this._listStore != null)
			{
				result._listStore = (FrugalListBase<T>)this._listStore.Clone();
			}
			return result;
		}

		// Token: 0x040007D7 RID: 2007
		internal FrugalListBase<T> _listStore;
	}
}
