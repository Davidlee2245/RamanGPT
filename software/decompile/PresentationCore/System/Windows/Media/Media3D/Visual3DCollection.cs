using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200041A RID: 1050
	public sealed class Visual3DCollection : IList, ICollection, IEnumerable, IList<Visual3D>, ICollection<Visual3D>, IEnumerable<Visual3D>
	{
		// Token: 0x06002CA1 RID: 11425 RVA: 0x001212F0 File Offset: 0x0011F8F0
		internal Visual3DCollection(IVisual3DContainer owner)
		{
			this._owner = owner;
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x00121300 File Offset: 0x0011F900
		public void Add(Visual3D value)
		{
			this.VerifyAPIForAdd(value);
			int internalCount = this.InternalCount;
			this._collection.Add(value);
			this.InvalidateEnumerators();
			this.ConnectChild(internalCount, value);
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x00121336 File Offset: 0x0011F936
		private void ConnectChild(int index, Visual3D value)
		{
			value.ParentIndex = index;
			this._owner.AddChild(value);
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x0012134B File Offset: 0x0011F94B
		public void Insert(int index, Visual3D value)
		{
			this.VerifyAPIForAdd(value);
			this.InternalInsert(index, value);
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x0012135C File Offset: 0x0011F95C
		public bool Remove(Visual3D value)
		{
			this.VerifyAPIReadWrite(value);
			if (!this._collection.Contains(value))
			{
				return false;
			}
			this.InternalRemoveAt(value.ParentIndex);
			return true;
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x00121382 File Offset: 0x0011F982
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.InternalCount)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.VerifyAPIReadWrite(this._collection[index]);
			this.InternalRemoveAt(index);
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x001213B8 File Offset: 0x0011F9B8
		public void Clear()
		{
			this.VerifyAPIReadWrite();
			FrugalStructList<Visual3D> collection = this._collection;
			this._collection = default(FrugalStructList<Visual3D>);
			this.InvalidateEnumerators();
			for (int i = collection.Count - 1; i >= 0; i--)
			{
				this._owner.RemoveChild(collection[i]);
			}
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x0012140C File Offset: 0x0011FA0C
		public void CopyTo(Visual3D[] array, int index)
		{
			this.VerifyAPIReadOnly();
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index >= array.Length || index + this._collection.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this._collection.CopyTo(array, index);
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x00121464 File Offset: 0x0011FA64
		void ICollection.CopyTo(Array array, int index)
		{
			this.VerifyAPIReadOnly();
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index >= array.Length || index + this._collection.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_BadRank"));
			}
			try
			{
				int count = this._collection.Count;
				for (int i = 0; i < count; i++)
				{
					array.SetValue(this._collection[i], index + i);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new ArgumentException(SR.Get("Collection_BadDestArray", new object[]
				{
					"Visual3DCollection"
				}), innerException);
			}
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x0012152C File Offset: 0x0011FB2C
		public bool Contains(Visual3D value)
		{
			this.VerifyAPIReadOnly(value);
			return value != null && value.InternalVisualParent == this._owner;
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x00121548 File Offset: 0x0011FB48
		public int IndexOf(Visual3D value)
		{
			this.VerifyAPIReadOnly(value);
			if (value == null || value.InternalVisualParent != this._owner)
			{
				return -1;
			}
			return value.ParentIndex;
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x0012156A File Offset: 0x0011FB6A
		public Visual3DCollection.Enumerator GetEnumerator()
		{
			this.VerifyAPIReadOnly();
			return new Visual3DCollection.Enumerator(this);
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x00121578 File Offset: 0x0011FB78
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x00121578 File Offset: 0x0011FB78
		IEnumerator<Visual3D> IEnumerable<Visual3D>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700088A RID: 2186
		public Visual3D this[int index]
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this.InternalGetItem(index);
			}
			set
			{
				if (index < 0 || index >= this.InternalCount)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this.VerifyAPIForAdd(value);
				this.InternalRemoveAt(index);
				this.InternalInsert(index, value);
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x001215C4 File Offset: 0x0011FBC4
		public int Count
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this.InternalCount;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06002CB2 RID: 11442 RVA: 0x001215D2 File Offset: 0x0011FBD2
		bool ICollection.IsSynchronized
		{
			get
			{
				this.VerifyAPIReadOnly();
				return true;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06002CB3 RID: 11443 RVA: 0x001215DB File Offset: 0x0011FBDB
		object ICollection.SyncRoot
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this._owner;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x001215E9 File Offset: 0x0011FBE9
		bool ICollection<Visual3D>.IsReadOnly
		{
			get
			{
				this.VerifyAPIReadOnly();
				return false;
			}
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x001215F2 File Offset: 0x0011FBF2
		int IList.Add(object value)
		{
			this.Add(this.Cast(value));
			return this.InternalCount - 1;
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x00121609 File Offset: 0x0011FC09
		bool IList.Contains(object value)
		{
			return this.Contains(value as Visual3D);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x00121617 File Offset: 0x0011FC17
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as Visual3D);
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x00121625 File Offset: 0x0011FC25
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06002CBA RID: 11450 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x00121635 File Offset: 0x0011FC35
		void IList.Remove(object value)
		{
			this.Remove(value as Visual3D);
		}

		// Token: 0x17000891 RID: 2193
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = this.Cast(value);
			}
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x0012165D File Offset: 0x0011FC5D
		internal Visual3D InternalGetItem(int index)
		{
			return this._collection[index];
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06002CBF RID: 11455 RVA: 0x0012166B File Offset: 0x0011FC6B
		internal int InternalCount
		{
			get
			{
				return this._collection.Count;
			}
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x00121678 File Offset: 0x0011FC78
		private void VerifyAPIReadOnly()
		{
			this._owner.VerifyAPIReadOnly();
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x00121685 File Offset: 0x0011FC85
		private void VerifyAPIReadOnly(Visual3D other)
		{
			this._owner.VerifyAPIReadOnly(other);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x00121693 File Offset: 0x0011FC93
		private void VerifyAPIReadWrite()
		{
			this._owner.VerifyAPIReadWrite();
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x001216A0 File Offset: 0x0011FCA0
		private void VerifyAPIReadWrite(Visual3D other)
		{
			this._owner.VerifyAPIReadWrite(other);
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x001216B0 File Offset: 0x0011FCB0
		private Visual3D Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Visual3D))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Visual3D"
				}));
			}
			return (Visual3D)value;
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x00121713 File Offset: 0x0011FD13
		private void VerifyAPIForAdd(Visual3D value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			this.VerifyAPIReadWrite(value);
			if (value.InternalVisualParent != null)
			{
				throw new ArgumentException(SR.Get("VisualCollection_VisualHasParent"));
			}
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x00121748 File Offset: 0x0011FD48
		private void InternalInsert(int index, Visual3D value)
		{
			this._collection.Insert(index, value);
			int i = index + 1;
			int internalCount = this.InternalCount;
			while (i < internalCount)
			{
				this.InternalGetItem(i).ParentIndex = i;
				i++;
			}
			this.InvalidateEnumerators();
			this.ConnectChild(index, value);
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x00121794 File Offset: 0x0011FD94
		private void InternalRemoveAt(int index)
		{
			Visual3D child = this._collection[index];
			this._collection.RemoveAt(index);
			for (int i = index; i < this.InternalCount; i++)
			{
				this.InternalGetItem(i).ParentIndex = i;
			}
			this.InvalidateEnumerators();
			this._owner.RemoveChild(child);
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x001217EA File Offset: 0x0011FDEA
		private void InvalidateEnumerators()
		{
			this._version++;
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x001217FC File Offset: 0x0011FDFC
		[Conditional("DEBUG")]
		private void Debug_ICC()
		{
			Dictionary<Visual3D, string> dictionary = new Dictionary<Visual3D, string>();
			for (int i = 0; i < this._collection.Count; i++)
			{
				Visual3D key = this._collection[i];
				dictionary.Add(key, string.Empty);
			}
		}

		// Token: 0x04001E2C RID: 7724
		private IVisual3DContainer _owner;

		// Token: 0x04001E2D RID: 7725
		private FrugalStructList<Visual3D> _collection;

		// Token: 0x04001E2E RID: 7726
		private int _version;

		// Token: 0x0200073B RID: 1851
		public struct Enumerator : IEnumerator<Visual3D>, IEnumerator, IDisposable
		{
			// Token: 0x060047F4 RID: 18420 RVA: 0x00177861 File Offset: 0x00175E61
			internal Enumerator(Visual3DCollection list)
			{
				this._list = list;
				this._index = -1;
				this._version = this._list._version;
			}

			// Token: 0x060047F5 RID: 18421 RVA: 0x00177884 File Offset: 0x00175E84
			public bool MoveNext()
			{
				if (this._list._version != this._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				int count = this._list.Count;
				if (this._index < count)
				{
					this._index++;
				}
				return this._index < count;
			}

			// Token: 0x060047F6 RID: 18422 RVA: 0x001778E0 File Offset: 0x00175EE0
			public void Reset()
			{
				if (this._list._version != this._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				this._index = -1;
			}

			// Token: 0x060047F7 RID: 18423 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x17000F62 RID: 3938
			// (get) Token: 0x060047F8 RID: 18424 RVA: 0x0017790C File Offset: 0x00175F0C
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000F63 RID: 3939
			// (get) Token: 0x060047F9 RID: 18425 RVA: 0x00177914 File Offset: 0x00175F14
			public Visual3D Current
			{
				get
				{
					if (this._index < 0 || this._index >= this._list.Count)
					{
						throw new InvalidOperationException(SR.Get("Enumerator_VerifyContext"));
					}
					return this._list[this._index];
				}
			}

			// Token: 0x04002D18 RID: 11544
			private Visual3DCollection _list;

			// Token: 0x04002D19 RID: 11545
			private int _index;

			// Token: 0x04002D1A RID: 11546
			private int _version;
		}
	}
}
