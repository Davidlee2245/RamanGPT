using System;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000018 RID: 24
	[FriendAccessAllowed]
	internal class FrugalObjectList<T>
	{
		// Token: 0x06000222 RID: 546 RVA: 0x00022FCE File Offset: 0x000215CE
		public FrugalObjectList()
		{
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00026D77 File Offset: 0x00025377
		public FrugalObjectList(int size)
		{
			this.Capacity = size;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00026D86 File Offset: 0x00025386
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00026DA0 File Offset: 0x000253A0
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00026E0D File Offset: 0x0002540D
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

		// Token: 0x17000010 RID: 16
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

		// Token: 0x06000229 RID: 553 RVA: 0x00026E8C File Offset: 0x0002548C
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

		// Token: 0x0600022A RID: 554 RVA: 0x00026F6C File Offset: 0x0002556C
		public void Clear()
		{
			if (this._listStore != null)
			{
				this._listStore.Clear();
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00026F81 File Offset: 0x00025581
		public bool Contains(T value)
		{
			return this._listStore != null && this._listStore.Count > 0 && this._listStore.Contains(value);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00026FA7 File Offset: 0x000255A7
		public int IndexOf(T value)
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				return this._listStore.IndexOf(value);
			}
			return -1;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00026FD0 File Offset: 0x000255D0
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

		// Token: 0x0600022E RID: 558 RVA: 0x00027044 File Offset: 0x00025644
		public bool Remove(T value)
		{
			return this._listStore != null && this._listStore.Count > 0 && this._listStore.Remove(value);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0002706A File Offset: 0x0002566A
		public void RemoveAt(int index)
		{
			if (this._listStore != null && index < this._listStore.Count && index >= 0)
			{
				this._listStore.RemoveAt(index);
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06000230 RID: 560 RVA: 0x000270A0 File Offset: 0x000256A0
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

		// Token: 0x06000231 RID: 561 RVA: 0x000270F5 File Offset: 0x000256F5
		public T[] ToArray()
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				return this._listStore.ToArray();
			}
			return null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0002711A File Offset: 0x0002571A
		public void CopyTo(T[] array, int index)
		{
			if (this._listStore != null && this._listStore.Count > 0)
			{
				this._listStore.CopyTo(array, index);
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00027140 File Offset: 0x00025740
		public FrugalObjectList<T> Clone()
		{
			FrugalObjectList<T> frugalObjectList = new FrugalObjectList<T>();
			if (this._listStore != null)
			{
				frugalObjectList._listStore = (FrugalListBase<T>)this._listStore.Clone();
			}
			return frugalObjectList;
		}

		// Token: 0x040007D6 RID: 2006
		internal FrugalListBase<T> _listStore;

		// Token: 0x020002C0 RID: 704
		protected class Compacter
		{
			// Token: 0x06001511 RID: 5393 RVA: 0x0005FAEC File Offset: 0x0005E0EC
			public Compacter(FrugalObjectList<T> list, int newCount)
			{
				this._list = list;
				FrugalListBase<T> listStore = this._list._listStore;
				this._storeCompacter = ((listStore != null) ? listStore.NewCompacter(newCount) : null);
			}

			// Token: 0x06001512 RID: 5394 RVA: 0x0005FB25 File Offset: 0x0005E125
			public void Include(int start, int end)
			{
				this._storeCompacter.Include(start, end);
			}

			// Token: 0x06001513 RID: 5395 RVA: 0x0005FB34 File Offset: 0x0005E134
			public void Finish()
			{
				if (this._storeCompacter != null)
				{
					this._list._listStore = this._storeCompacter.Finish();
				}
			}

			// Token: 0x040017DC RID: 6108
			private FrugalObjectList<T> _list;

			// Token: 0x040017DD RID: 6109
			private FrugalListBase<T>.Compacter _storeCompacter;
		}
	}
}
