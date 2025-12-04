using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000514 RID: 1300
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class XmlQuerySequence<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
	{
		// Token: 0x06003358 RID: 13144 RVA: 0x001736FB File Offset: 0x001722FB
		public static XmlQuerySequence<T> CreateOrReuse(XmlQuerySequence<T> seq)
		{
			if (seq != null)
			{
				seq.Clear();
				return seq;
			}
			return new XmlQuerySequence<T>();
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x0017370D File Offset: 0x0017230D
		public static XmlQuerySequence<T> CreateOrReuse(XmlQuerySequence<T> seq, T item)
		{
			if (seq != null)
			{
				seq.Clear();
				seq.Add(item);
				return seq;
			}
			return new XmlQuerySequence<T>(item);
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x00173727 File Offset: 0x00172327
		public XmlQuerySequence()
		{
			this._items = new T[16];
		}

		// Token: 0x0600335B RID: 13147 RVA: 0x0017373C File Offset: 0x0017233C
		public XmlQuerySequence(int capacity)
		{
			this._items = new T[capacity];
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x00173750 File Offset: 0x00172350
		public XmlQuerySequence(T[] array, int size)
		{
			this._items = array;
			this._size = size;
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x00173766 File Offset: 0x00172366
		public XmlQuerySequence(T value)
		{
			this._items = new T[1];
			this._items[0] = value;
			this._size = 1;
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x001411AB File Offset: 0x0013FDAB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new IListEnumerator<T>(this);
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x001411AB File Offset: 0x0013FDAB
		public IEnumerator<T> GetEnumerator()
		{
			return new IListEnumerator<T>(this);
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06003360 RID: 13152 RVA: 0x0017378E File Offset: 0x0017238E
		public int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06003361 RID: 13153 RVA: 0x00070238 File Offset: 0x0006EE38
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003362 RID: 13154 RVA: 0x0007140D File Offset: 0x0007000D
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x00173796 File Offset: 0x00172396
		void ICollection.CopyTo(Array array, int index)
		{
			if (this._size == 0)
			{
				return;
			}
			Array.Copy(this._items, 0, array, index, this._size);
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003364 RID: 13156 RVA: 0x0007108E File Offset: 0x0006FC8E
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x0007F49A File Offset: 0x0007E09A
		void ICollection<!0>.Add(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x0007F49A File Offset: 0x0007E09A
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x001737B5 File Offset: 0x001723B5
		public bool Contains(T value)
		{
			return this.IndexOf(value) != -1;
		}

		// Token: 0x06003368 RID: 13160 RVA: 0x001737C4 File Offset: 0x001723C4
		public void CopyTo(T[] array, int index)
		{
			for (int i = 0; i < this.Count; i++)
			{
				array[index + i] = this[i];
			}
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x0007F49A File Offset: 0x0007E09A
		bool ICollection<!0>.Remove(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x0600336A RID: 13162 RVA: 0x0007108E File Offset: 0x0006FC8E
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x0007108E File Offset: 0x0006FC8E
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000DBA RID: 3514
		object IList.this[int index]
		{
			get
			{
				if (index >= this._size)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._items[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x0007F49A File Offset: 0x0007E09A
		int IList.Add(object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x0007F49A File Offset: 0x0007E09A
		void IList.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x00173819 File Offset: 0x00172419
		bool IList.Contains(object value)
		{
			return this.Contains((T)((object)value));
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x00173827 File Offset: 0x00172427
		int IList.IndexOf(object value)
		{
			return this.IndexOf((T)((object)value));
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x0007F49A File Offset: 0x0007E09A
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x0007F49A File Offset: 0x0007E09A
		void IList.Remove(object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x0007F49A File Offset: 0x0007E09A
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000DBB RID: 3515
		public T this[int index]
		{
			get
			{
				if (index >= this._size)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._items[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x00173858 File Offset: 0x00172458
		public int IndexOf(T value)
		{
			int num = Array.IndexOf<T>(this._items, value);
			if (num >= this._size)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x0007F49A File Offset: 0x0007E09A
		void IList<!0>.Insert(int index, T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x0007F49A File Offset: 0x0007E09A
		void IList<!0>.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x0017387E File Offset: 0x0017247E
		public void Clear()
		{
			this._size = 0;
			this.OnItemsChanged();
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x00173890 File Offset: 0x00172490
		public void Add(T value)
		{
			this.EnsureCache();
			T[] items = this._items;
			int size = this._size;
			this._size = size + 1;
			items[size] = value;
			this.OnItemsChanged();
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x001738C6 File Offset: 0x001724C6
		public void SortByKeys(Array keys)
		{
			if (this._size <= 1)
			{
				return;
			}
			Array.Sort(keys, this._items, 0, this._size);
			this.OnItemsChanged();
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x001738EC File Offset: 0x001724EC
		private void EnsureCache()
		{
			if (this._size >= this._items.Length)
			{
				T[] array = new T[this._size * 2];
				this.CopyTo(array, 0);
				this._items = array;
			}
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x00070D8A File Offset: 0x0006F98A
		protected virtual void OnItemsChanged()
		{
		}

		// Token: 0x04001CF6 RID: 7414
		public static readonly XmlQuerySequence<T> Empty = new XmlQuerySequence<T>();

		// Token: 0x04001CF7 RID: 7415
		private T[] _items;

		// Token: 0x04001CF8 RID: 7416
		private int _size;
	}
}
