using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200013F RID: 319
	public sealed class FamilyTypefaceCollection : IList<FamilyTypeface>, ICollection<FamilyTypeface>, IEnumerable<FamilyTypeface>, IEnumerable, IList, ICollection
	{
		// Token: 0x0600108C RID: 4236 RVA: 0x000B06B1 File Offset: 0x000AECB1
		internal FamilyTypefaceCollection()
		{
			this._innerList = null;
			this._items = null;
			this._count = 0;
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x000B06CE File Offset: 0x000AECCE
		internal FamilyTypefaceCollection(ICollection<Typeface> innerList)
		{
			this._innerList = innerList;
			this._items = null;
			this._count = innerList.Count;
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x000B06F0 File Offset: 0x000AECF0
		public IEnumerator<FamilyTypeface> GetEnumerator()
		{
			return new FamilyTypefaceCollection.Enumerator(this);
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x000B06F0 File Offset: 0x000AECF0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new FamilyTypefaceCollection.Enumerator(this);
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x000B06F8 File Offset: 0x000AECF8
		public void Add(FamilyTypeface item)
		{
			this.InsertItem(this._count, item);
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x000B0708 File Offset: 0x000AED08
		public void Clear()
		{
			this.ClearItems();
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x000B0710 File Offset: 0x000AED10
		public bool Contains(FamilyTypeface item)
		{
			return this.FindItem(item) >= 0;
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x000B071F File Offset: 0x000AED1F
		public void CopyTo(FamilyTypeface[] array, int index)
		{
			this.CopyItems(array, index);
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x000B071F File Offset: 0x000AED1F
		void ICollection.CopyTo(Array array, int index)
		{
			this.CopyItems(array, index);
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x000B072C File Offset: 0x000AED2C
		public bool Remove(FamilyTypeface item)
		{
			this.VerifyChangeable();
			int num = this.FindItem(item);
			if (num >= 0)
			{
				this.RemoveAt(num);
				return true;
			}
			return false;
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x000B0755 File Offset: 0x000AED55
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x000B075D File Offset: 0x000AED5D
		public bool IsReadOnly
		{
			get
			{
				return this._innerList != null;
			}
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x000B0768 File Offset: 0x000AED68
		public int IndexOf(FamilyTypeface item)
		{
			return this.FindItem(item);
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x000B0771 File Offset: 0x000AED71
		public void Insert(int index, FamilyTypeface item)
		{
			this.InsertItem(index, item);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x000B077C File Offset: 0x000AED7C
		public void RemoveAt(int index)
		{
			this.RemoveItem(index);
		}

		// Token: 0x17000245 RID: 581
		public FamilyTypeface this[int index]
		{
			get
			{
				return this.GetItem(index);
			}
			set
			{
				this.SetItem(index, value);
			}
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x000B0798 File Offset: 0x000AED98
		int IList.Add(object value)
		{
			return this.InsertItem(this._count, this.ConvertValue(value));
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x000B07AD File Offset: 0x000AEDAD
		bool IList.Contains(object value)
		{
			return this.FindItem(value as FamilyTypeface) >= 0;
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x000B07C1 File Offset: 0x000AEDC1
		int IList.IndexOf(object value)
		{
			return this.FindItem(value as FamilyTypeface);
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x000B07CF File Offset: 0x000AEDCF
		void IList.Insert(int index, object item)
		{
			this.InsertItem(index, this.ConvertValue(item));
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x000B07E0 File Offset: 0x000AEDE0
		void IList.Remove(object value)
		{
			this.VerifyChangeable();
			int num = this.FindItem(value as FamilyTypeface);
			if (num >= 0)
			{
				this.RemoveItem(num);
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x000B080B File Offset: 0x000AEE0B
		bool IList.IsFixedSize
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		// Token: 0x17000247 RID: 583
		object IList.this[int index]
		{
			get
			{
				return this.GetItem(index);
			}
			set
			{
				this.SetItem(index, this.ConvertValue(value));
			}
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x000B0824 File Offset: 0x000AEE24
		private int InsertItem(int index, FamilyTypeface item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.VerifyChangeable();
			if (index < 0 || index > this.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this.FindItem(item) >= 0)
			{
				throw new ArgumentException(SR.Get("CompositeFont_DuplicateTypeface"));
			}
			if (this._items == null)
			{
				this._items = new FamilyTypeface[2];
			}
			else if (this._count == this._items.Length)
			{
				FamilyTypeface[] array = new FamilyTypeface[this._count * 2];
				for (int i = 0; i < index; i++)
				{
					array[i] = this._items[i];
				}
				for (int j = index; j < this._count; j++)
				{
					array[j + 1] = this._items[j];
				}
				this._items = array;
			}
			else if (index < this._count)
			{
				for (int k = this._count - 1; k >= index; k--)
				{
					this._items[k + 1] = this._items[k];
				}
			}
			this._items[index] = item;
			this._count++;
			return index;
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x000B0934 File Offset: 0x000AEF34
		private void InitializeItemsFromInnerList()
		{
			if (this._innerList != null && this._items == null)
			{
				FamilyTypeface[] array = new FamilyTypeface[this._count];
				int num = 0;
				foreach (Typeface face in this._innerList)
				{
					array[num++] = new FamilyTypeface(face);
				}
				this._items = array;
			}
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x000B09AC File Offset: 0x000AEFAC
		private FamilyTypeface GetItem(int index)
		{
			this.RangeCheck(index);
			this.InitializeItemsFromInnerList();
			return this._items[index];
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x000B09C3 File Offset: 0x000AEFC3
		private void SetItem(int index, FamilyTypeface item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.VerifyChangeable();
			this.RangeCheck(index);
			this._items[index] = item;
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x000B09E9 File Offset: 0x000AEFE9
		private void ClearItems()
		{
			this.VerifyChangeable();
			this._count = 0;
			this._items = null;
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x000B0A00 File Offset: 0x000AF000
		private void RemoveItem(int index)
		{
			this.VerifyChangeable();
			this.RangeCheck(index);
			this._count--;
			for (int i = index; i < this._count; i++)
			{
				this._items[i] = this._items[i + 1];
			}
			this._items[this._count] = null;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x000B0A5C File Offset: 0x000AF05C
		private int FindItem(FamilyTypeface item)
		{
			this.InitializeItemsFromInnerList();
			if (this._count != 0 && item != null)
			{
				for (int i = 0; i < this._count; i++)
				{
					if (this.GetItem(i).Equals(item))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x000B0A9D File Offset: 0x000AF09D
		private void RangeCheck(int index)
		{
			if (index < 0 || index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x000B0AB7 File Offset: 0x000AF0B7
		private void VerifyChangeable()
		{
			if (this._innerList != null)
			{
				throw new NotSupportedException(SR.Get("General_ObjectIsReadOnly"));
			}
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x000B0AD4 File Offset: 0x000AF0D4
		private FamilyTypeface ConvertValue(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			FamilyTypeface familyTypeface = obj as FamilyTypeface;
			if (familyTypeface == null)
			{
				throw new ArgumentException(SR.Get("CannotConvertType", new object[]
				{
					obj.GetType(),
					typeof(FamilyTypeface)
				}));
			}
			return familyTypeface;
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x000B0B28 File Offset: 0x000AF128
		private void CopyItems(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_ArrayCannotBeMultidimensional"));
			}
			Type elementType = array.GetType().GetElementType();
			if (!elementType.IsAssignableFrom(typeof(FamilyTypeface)))
			{
				throw new ArgumentException(SR.Get("CannotConvertType", new object[]
				{
					typeof(FamilyTypeface[]),
					elementType
				}));
			}
			if (index >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"index",
					"array"
				}));
			}
			if (this._count > array.Length - index)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
				{
					index,
					"array"
				}));
			}
			if (this._count != 0)
			{
				this.InitializeItemsFromInnerList();
				Array.Copy(this._items, 0, array, index, this._count);
			}
		}

		// Token: 0x04000B87 RID: 2951
		private const int InitialCapacity = 2;

		// Token: 0x04000B88 RID: 2952
		private ICollection<Typeface> _innerList;

		// Token: 0x04000B89 RID: 2953
		private FamilyTypeface[] _items;

		// Token: 0x04000B8A RID: 2954
		private int _count;

		// Token: 0x0200063A RID: 1594
		private class Enumerator : IEnumerator<FamilyTypeface>, IEnumerator, IDisposable
		{
			// Token: 0x06003F7F RID: 16255 RVA: 0x0015F299 File Offset: 0x0015D899
			internal Enumerator(FamilyTypefaceCollection list)
			{
				this._list = list;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06003F80 RID: 16256 RVA: 0x0015F2B8 File Offset: 0x0015D8B8
			public bool MoveNext()
			{
				int count = this._list.Count;
				if (this._index < count)
				{
					this._index++;
					if (this._index < count)
					{
						this._current = this._list[this._index];
						return true;
					}
				}
				this._current = null;
				return false;
			}

			// Token: 0x06003F81 RID: 16257 RVA: 0x0015F312 File Offset: 0x0015D912
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x17000DD9 RID: 3545
			// (get) Token: 0x06003F82 RID: 16258 RVA: 0x0015F31B File Offset: 0x0015D91B
			public FamilyTypeface Current
			{
				get
				{
					return this._current;
				}
			}

			// Token: 0x17000DDA RID: 3546
			// (get) Token: 0x06003F83 RID: 16259 RVA: 0x0015F323 File Offset: 0x0015D923
			object IEnumerator.Current
			{
				get
				{
					if (this._current == null)
					{
						throw new InvalidOperationException(SR.Get("Enumerator_VerifyContext"));
					}
					return this._current;
				}
			}

			// Token: 0x06003F84 RID: 16260 RVA: 0x00087B63 File Offset: 0x00086163
			public void Dispose()
			{
			}

			// Token: 0x040028A5 RID: 10405
			private FamilyTypefaceCollection _list;

			// Token: 0x040028A6 RID: 10406
			private int _index;

			// Token: 0x040028A7 RID: 10407
			private FamilyTypeface _current;
		}
	}
}
