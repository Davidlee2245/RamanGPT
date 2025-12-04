using System;
using System.Collections;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000553 RID: 1363
	public sealed class VisualCollection : ICollection, IEnumerable
	{
		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x0600377B RID: 14203 RVA: 0x001481FF File Offset: 0x001467FF
		internal int InternalCount
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x0600377C RID: 14204 RVA: 0x00148207 File Offset: 0x00146807
		internal Visual[] InternalArray
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x0014820F File Offset: 0x0014680F
		public VisualCollection(Visual parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			this._owner = parent;
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x0014822C File Offset: 0x0014682C
		internal void VerifyAPIReadOnly()
		{
			this._owner.VerifyAPIReadOnly();
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x00148239 File Offset: 0x00146839
		internal void VerifyAPIReadOnly(Visual other)
		{
			this._owner.VerifyAPIReadOnly(other);
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x00148247 File Offset: 0x00146847
		internal void VerifyAPIReadWrite()
		{
			this._owner.VerifyAPIReadWrite();
			this.VerifyNotReadOnly();
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x0014825A File Offset: 0x0014685A
		internal void VerifyAPIReadWrite(Visual other)
		{
			this._owner.VerifyAPIReadWrite(other);
			this.VerifyNotReadOnly();
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x0014826E File Offset: 0x0014686E
		internal void VerifyNotReadOnly()
		{
			if (this.IsReadOnlyInternal)
			{
				throw new InvalidOperationException(SR.Get("VisualCollection_ReadOnly"));
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06003783 RID: 14211 RVA: 0x00148288 File Offset: 0x00146888
		public int Count
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this.InternalCount;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06003784 RID: 14212 RVA: 0x00148296 File Offset: 0x00146896
		public bool IsReadOnly
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this.IsReadOnlyInternal;
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06003785 RID: 14213 RVA: 0x001482A4 File Offset: 0x001468A4
		public bool IsSynchronized
		{
			get
			{
				this.VerifyAPIReadOnly();
				return false;
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06003786 RID: 14214 RVA: 0x001482AD File Offset: 0x001468AD
		public object SyncRoot
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this;
			}
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x001482B8 File Offset: 0x001468B8
		public void CopyTo(Array array, int index)
		{
			this.VerifyAPIReadOnly();
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_BadRank"));
			}
			if (index < 0 || array.Length - index < this._size)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			for (int i = 0; i < this._size; i++)
			{
				array.SetValue(this._items[i], i + index);
			}
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x00148334 File Offset: 0x00146934
		public void CopyTo(Visual[] array, int index)
		{
			this.VerifyAPIReadOnly();
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || array.Length - index < this._size)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			for (int i = 0; i < this._size; i++)
			{
				array[i + index] = this._items[i];
			}
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x0014838F File Offset: 0x0014698F
		private void EnsureCapacity(int min)
		{
			if (this.InternalCapacity < min)
			{
				this.InternalCapacity = Math.Max(min, (int)((float)this.InternalCapacity * 1.5f));
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x0600378A RID: 14218 RVA: 0x001483B4 File Offset: 0x001469B4
		// (set) Token: 0x0600378B RID: 14219 RVA: 0x001483C8 File Offset: 0x001469C8
		internal int InternalCapacity
		{
			get
			{
				if (this._items == null)
				{
					return 0;
				}
				return this._items.Length;
			}
			set
			{
				int num = (this._items != null) ? this._items.Length : 0;
				if (value != num)
				{
					if (value < this._size)
					{
						throw new ArgumentOutOfRangeException("value", SR.Get("VisualCollection_NotEnoughCapacity"));
					}
					if (value > 0)
					{
						Visual[] array = new Visual[value];
						if (this._size > 0)
						{
							Array.Copy(this._items, 0, array, 0, this._size);
						}
						this._items = array;
						return;
					}
					this._items = null;
				}
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x0600378C RID: 14220 RVA: 0x00148442 File Offset: 0x00146A42
		// (set) Token: 0x0600378D RID: 14221 RVA: 0x00148450 File Offset: 0x00146A50
		public int Capacity
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this.InternalCapacity;
			}
			set
			{
				this.VerifyAPIReadWrite();
				this.InternalCapacity = value;
			}
		}

		// Token: 0x17000B86 RID: 2950
		public Visual this[int index]
		{
			get
			{
				if (index < 0 || index >= this._size)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._items[index];
			}
			set
			{
				this.VerifyAPIReadWrite(value);
				if (index < 0 || index >= this._size)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				Visual visual = this._items[index];
				if (value == null && visual != null)
				{
					this.DisconnectChild(index);
					return;
				}
				if (value != null)
				{
					if (visual != null)
					{
						throw new ArgumentException(SR.Get("VisualCollection_EntryInUse"));
					}
					if (value._parent != null || value.IsRootElement)
					{
						throw new ArgumentException(SR.Get("VisualCollection_VisualHasParent"));
					}
					this.ConnectChild(index, value);
				}
			}
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x00148508 File Offset: 0x00146B08
		private void ConnectChild(int index, Visual value)
		{
			this._owner.VerifyAccess();
			value.VerifyAccess();
			if (this._owner.IsVisualChildrenIterationInProgress)
			{
				throw new InvalidOperationException(SR.Get("CannotModifyVisualChildrenDuringTreeWalk"));
			}
			value._parentIndex = index;
			this._items[index] = value;
			this.IncrementVersion();
			this._owner.InternalAddVisualChild(value);
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x00148568 File Offset: 0x00146B68
		private void DisconnectChild(int index)
		{
			Visual visual = this._items[index];
			visual.VerifyAccess();
			Visual containingVisual2D = VisualTreeHelper.GetContainingVisual2D(visual._parent);
			int parentIndex = visual._parentIndex;
			if (containingVisual2D.IsVisualChildrenIterationInProgress)
			{
				throw new InvalidOperationException(SR.Get("CannotModifyVisualChildrenDuringTreeWalk"));
			}
			this._items[index] = null;
			this.IncrementVersion();
			this._owner.InternalRemoveVisualChild(visual);
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x001485C8 File Offset: 0x00146BC8
		public int Add(Visual visual)
		{
			this.VerifyAPIReadWrite(visual);
			if (visual != null && (visual._parent != null || visual.IsRootElement))
			{
				throw new ArgumentException(SR.Get("VisualCollection_VisualHasParent"));
			}
			if (this._items == null || this._size == this._items.Length)
			{
				this.EnsureCapacity(this._size + 1);
			}
			int size = this._size;
			this._size = size + 1;
			int num = size;
			if (visual != null)
			{
				this.ConnectChild(num, visual);
			}
			this.IncrementVersion();
			return num;
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x0014864C File Offset: 0x00146C4C
		public int IndexOf(Visual visual)
		{
			this.VerifyAPIReadOnly();
			if (visual == null)
			{
				for (int i = 0; i < this._size; i++)
				{
					if (this._items[i] == null)
					{
						return i;
					}
				}
				return -1;
			}
			if (visual._parent != this._owner)
			{
				return -1;
			}
			return visual._parentIndex;
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x00148697 File Offset: 0x00146C97
		public void Remove(Visual visual)
		{
			this.VerifyAPIReadWrite(visual);
			this.InternalRemove(visual);
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x001486A8 File Offset: 0x00146CA8
		private void InternalRemove(Visual visual)
		{
			int num = -1;
			if (visual != null)
			{
				if (visual._parent != this._owner)
				{
					return;
				}
				num = visual._parentIndex;
				this.DisconnectChild(num);
			}
			else
			{
				for (int i = 0; i < this._size; i++)
				{
					if (this._items[i] == null)
					{
						num = i;
						break;
					}
				}
			}
			if (num != -1)
			{
				this._size--;
				for (int j = num; j < this._size; j++)
				{
					Visual visual2 = this._items[j + 1];
					if (visual2 != null)
					{
						visual2._parentIndex = j;
					}
					this._items[j] = visual2;
				}
				this._items[this._size] = null;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06003796 RID: 14230 RVA: 0x00148747 File Offset: 0x00146D47
		private uint Version
		{
			get
			{
				return this._data >> 1;
			}
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x00148751 File Offset: 0x00146D51
		private void IncrementVersion()
		{
			this._data += 2U;
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06003798 RID: 14232 RVA: 0x00148761 File Offset: 0x00146D61
		private bool IsReadOnlyInternal
		{
			get
			{
				return (this._data & 1U) == 1U;
			}
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x0014876E File Offset: 0x00146D6E
		internal void SetReadOnly()
		{
			this._data |= 1U;
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x00148780 File Offset: 0x00146D80
		public bool Contains(Visual visual)
		{
			this.VerifyAPIReadOnly(visual);
			if (visual == null)
			{
				for (int i = 0; i < this._size; i++)
				{
					if (this._items[i] == null)
					{
						return true;
					}
				}
				return false;
			}
			return visual._parent == this._owner;
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x001487C4 File Offset: 0x00146DC4
		public void Clear()
		{
			this.VerifyAPIReadWrite();
			for (int i = 0; i < this._size; i++)
			{
				if (this._items[i] != null)
				{
					this.DisconnectChild(i);
				}
				this._items[i] = null;
			}
			this._size = 0;
			this.IncrementVersion();
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x00148810 File Offset: 0x00146E10
		public void Insert(int index, Visual visual)
		{
			this.VerifyAPIReadWrite(visual);
			if (index < 0 || index > this._size)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (visual != null && (visual._parent != null || visual.IsRootElement))
			{
				throw new ArgumentException(SR.Get("VisualCollection_VisualHasParent"));
			}
			if (this._items == null || this._size == this._items.Length)
			{
				this.EnsureCapacity(this._size + 1);
			}
			for (int i = this._size - 1; i >= index; i--)
			{
				Visual visual2 = this._items[i];
				if (visual2 != null)
				{
					visual2._parentIndex = i + 1;
				}
				this._items[i + 1] = visual2;
			}
			this._items[index] = null;
			this._size++;
			if (visual != null)
			{
				this.ConnectChild(index, visual);
			}
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x001488DA File Offset: 0x00146EDA
		public void RemoveAt(int index)
		{
			this.VerifyAPIReadWrite();
			if (index < 0 || index >= this._size)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.InternalRemove(this._items[index]);
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x00148908 File Offset: 0x00146F08
		public void RemoveRange(int index, int count)
		{
			this.VerifyAPIReadWrite();
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._size - index < count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count > 0)
			{
				for (int i = index; i < index + count; i++)
				{
					if (this._items[i] != null)
					{
						this.DisconnectChild(i);
						this._items[i] = null;
					}
				}
				this._size -= count;
				for (int j = index; j < this._size; j++)
				{
					Visual visual = this._items[j + count];
					if (visual != null)
					{
						visual._parentIndex = j;
					}
					this._items[j] = visual;
					this._items[j + count] = null;
				}
				this.IncrementVersion();
			}
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x001489CC File Offset: 0x00146FCC
		internal void Move(Visual visual, Visual destination)
		{
			Invariant.Assert(visual != null, "we don't support moving a null visual");
			if (visual._parent == this._owner)
			{
				int parentIndex = visual._parentIndex;
				int num = (destination != null) ? destination._parentIndex : this._size;
				if (parentIndex != num)
				{
					if (parentIndex < num)
					{
						num--;
						for (int i = parentIndex; i < num; i++)
						{
							Visual visual2 = this._items[i + 1];
							if (visual2 != null)
							{
								visual2._parentIndex = i;
							}
							this._items[i] = visual2;
						}
					}
					else
					{
						for (int j = parentIndex; j > num; j--)
						{
							Visual visual3 = this._items[j - 1];
							if (visual3 != null)
							{
								visual3._parentIndex = j;
							}
							this._items[j] = visual3;
						}
					}
					visual._parentIndex = num;
					this._items[num] = visual;
				}
			}
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x00148A8E File Offset: 0x0014708E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x00148A9B File Offset: 0x0014709B
		public VisualCollection.Enumerator GetEnumerator()
		{
			this.VerifyAPIReadOnly();
			return new VisualCollection.Enumerator(this);
		}

		// Token: 0x0400240E RID: 9230
		private Visual[] _items;

		// Token: 0x0400240F RID: 9231
		private int _size;

		// Token: 0x04002410 RID: 9232
		private Visual _owner;

		// Token: 0x04002411 RID: 9233
		private uint _data;

		// Token: 0x04002412 RID: 9234
		private const int c_defaultCapacity = 4;

		// Token: 0x04002413 RID: 9235
		private const float c_growFactor = 1.5f;

		// Token: 0x020006E8 RID: 1768
		public struct Enumerator : IEnumerator
		{
			// Token: 0x06004470 RID: 17520 RVA: 0x0016D85D File Offset: 0x0016BE5D
			internal Enumerator(VisualCollection collection)
			{
				this._collection = collection;
				this._index = -1;
				this._version = this._collection.Version;
				this._currentElement = null;
			}

			// Token: 0x06004471 RID: 17521 RVA: 0x0016D888 File Offset: 0x0016BE88
			public bool MoveNext()
			{
				this._collection.VerifyAPIReadOnly();
				if (this._version != this._collection.Version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._collection.InternalCount - 1)
				{
					this._index++;
					this._currentElement = this._collection[this._index];
					return true;
				}
				this._currentElement = null;
				this._index = -2;
				return false;
			}

			// Token: 0x17000EC8 RID: 3784
			// (get) Token: 0x06004472 RID: 17522 RVA: 0x0016D919 File Offset: 0x0016BF19
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000EC9 RID: 3785
			// (get) Token: 0x06004473 RID: 17523 RVA: 0x0016D921 File Offset: 0x0016BF21
			public Visual Current
			{
				get
				{
					if (this._index >= 0)
					{
						return this._currentElement;
					}
					if (this._index == -1)
					{
						throw new InvalidOperationException(SR.Get("Enumerator_NotStarted"));
					}
					throw new InvalidOperationException(SR.Get("Enumerator_ReachedEnd"));
				}
			}

			// Token: 0x06004474 RID: 17524 RVA: 0x0016D95B File Offset: 0x0016BF5B
			public void Reset()
			{
				this._collection.VerifyAPIReadOnly();
				if (this._version != this._collection.Version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				this._index = -1;
			}

			// Token: 0x04002B99 RID: 11161
			private VisualCollection _collection;

			// Token: 0x04002B9A RID: 11162
			private int _index;

			// Token: 0x04002B9B RID: 11163
			private uint _version;

			// Token: 0x04002B9C RID: 11164
			private Visual _currentElement;
		}
	}
}
