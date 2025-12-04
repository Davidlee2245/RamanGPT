using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.Collections;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x02000620 RID: 1568
	public sealed class DrawingCollection : Animatable, IList, ICollection, IEnumerable, IList<Drawing>, ICollection<Drawing>, IEnumerable<Drawing>
	{
		// Token: 0x06003DEB RID: 15851 RVA: 0x0015A18C File Offset: 0x0015878C
		internal void TransactionalAppend(DrawingCollection collectionToAppend)
		{
			int count = collectionToAppend.Count;
			for (int i = 0; i < count; i++)
			{
				this.AddWithoutFiringPublicEvents(collectionToAppend.Internal_GetItem(i));
			}
			try
			{
				base.FireChanged();
			}
			catch (Exception)
			{
				int num = this.Count - count;
				for (int j = this.Count - 1; j >= num; j--)
				{
					this.RemoveAtWithoutFiringPublicEvents(j);
				}
				throw;
			}
		}

		// Token: 0x06003DEC RID: 15852 RVA: 0x0015A1FC File Offset: 0x001587FC
		public new DrawingCollection Clone()
		{
			return (DrawingCollection)base.Clone();
		}

		// Token: 0x06003DED RID: 15853 RVA: 0x0015A209 File Offset: 0x00158809
		public new DrawingCollection CloneCurrentValue()
		{
			return (DrawingCollection)base.CloneCurrentValue();
		}

		// Token: 0x06003DEE RID: 15854 RVA: 0x0015A216 File Offset: 0x00158816
		public void Add(Drawing value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06003DEF RID: 15855 RVA: 0x0015A220 File Offset: 0x00158820
		public void Clear()
		{
			base.WritePreamble();
			FrugalStructList<Drawing> collection = this._collection;
			this._collection = new FrugalStructList<Drawing>(this._collection.Capacity);
			for (int i = collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(collection[i], null);
				this.OnRemove(collection[i]);
			}
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x0015A295 File Offset: 0x00158895
		public bool Contains(Drawing value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06003DF1 RID: 15857 RVA: 0x0015A2A9 File Offset: 0x001588A9
		public int IndexOf(Drawing value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06003DF2 RID: 15858 RVA: 0x0015A2C0 File Offset: 0x001588C0
		public void Insert(int index, Drawing value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			this._collection.Insert(index, value);
			this.OnInsert(value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06003DF3 RID: 15859 RVA: 0x0015A318 File Offset: 0x00158918
		public bool Remove(Drawing value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				Drawing oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this.OnRemove(oldValue);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06003DF4 RID: 15860 RVA: 0x0015A376 File Offset: 0x00158976
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06003DF5 RID: 15861 RVA: 0x0015A388 File Offset: 0x00158988
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			Drawing oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this.OnRemove(oldValue);
			this._version += 1U;
		}

		// Token: 0x17000D9E RID: 3486
		public Drawing this[int index]
		{
			get
			{
				base.ReadPreamble();
				return this._collection[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException(SR.Get("Collection_NoNull"));
				}
				base.WritePreamble();
				if (this._collection[index] != value)
				{
					Drawing oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
					this.OnSet(oldValue, value);
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06003DF8 RID: 15864 RVA: 0x0015A45B File Offset: 0x00158A5B
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06003DF9 RID: 15865 RVA: 0x0015A470 File Offset: 0x00158A70
		public void CopyTo(Drawing[] array, int index)
		{
			base.ReadPreamble();
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index + this._collection.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this._collection.CopyTo(array, index);
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06003DFA RID: 15866 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Drawing>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06003DFB RID: 15867 RVA: 0x0015A4BF File Offset: 0x00158ABF
		public DrawingCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new DrawingCollection.Enumerator(this);
		}

		// Token: 0x06003DFC RID: 15868 RVA: 0x0015A4CD File Offset: 0x00158ACD
		IEnumerator<Drawing> IEnumerable<Drawing>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06003DFD RID: 15869 RVA: 0x0015A4DA File Offset: 0x00158ADA
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Drawing>)this).IsReadOnly;
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003DFE RID: 15870 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000DA3 RID: 3491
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

		// Token: 0x06003E01 RID: 15873 RVA: 0x0015A4FB File Offset: 0x00158AFB
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06003E02 RID: 15874 RVA: 0x0015A50A File Offset: 0x00158B0A
		bool IList.Contains(object value)
		{
			return this.Contains(value as Drawing);
		}

		// Token: 0x06003E03 RID: 15875 RVA: 0x0015A518 File Offset: 0x00158B18
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as Drawing);
		}

		// Token: 0x06003E04 RID: 15876 RVA: 0x0015A526 File Offset: 0x00158B26
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06003E05 RID: 15877 RVA: 0x0015A536 File Offset: 0x00158B36
		void IList.Remove(object value)
		{
			this.Remove(value as Drawing);
		}

		// Token: 0x06003E06 RID: 15878 RVA: 0x0015A548 File Offset: 0x00158B48
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index + this._collection.Count > array.Length)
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
					base.GetType().Name
				}), innerException);
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06003E07 RID: 15879 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003E08 RID: 15880 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06003E09 RID: 15881 RVA: 0x0015A4CD File Offset: 0x00158ACD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06003E0A RID: 15882 RVA: 0x0015A60C File Offset: 0x00158C0C
		internal static DrawingCollection Empty
		{
			get
			{
				if (DrawingCollection.s_empty == null)
				{
					DrawingCollection drawingCollection = new DrawingCollection();
					drawingCollection.Freeze();
					DrawingCollection.s_empty = drawingCollection;
				}
				return DrawingCollection.s_empty;
			}
		}

		// Token: 0x06003E0B RID: 15883 RVA: 0x0015A62A File Offset: 0x00158C2A
		internal Drawing Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06003E0C RID: 15884 RVA: 0x0015A638 File Offset: 0x00158C38
		internal override void OnInheritanceContextChangedCore(EventArgs args)
		{
			base.OnInheritanceContextChangedCore(args);
			for (int i = 0; i < this.Count; i++)
			{
				DependencyObject dependencyObject = this._collection[i];
				if (dependencyObject != null && dependencyObject.InheritanceContext == this)
				{
					dependencyObject.OnInheritanceContextChanged(args);
				}
			}
		}

		// Token: 0x06003E0D RID: 15885 RVA: 0x0015A680 File Offset: 0x00158C80
		private Drawing Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Drawing))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Drawing"
				}));
			}
			return (Drawing)value;
		}

		// Token: 0x06003E0E RID: 15886 RVA: 0x0015A6E3 File Offset: 0x00158CE3
		private int AddHelper(Drawing value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06003E0F RID: 15887 RVA: 0x0015A6F4 File Offset: 0x00158CF4
		internal int AddWithoutFiringPublicEvents(Drawing value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			int result = this._collection.Add(value);
			this.OnInsert(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x140001A4 RID: 420
		// (add) Token: 0x06003E10 RID: 15888 RVA: 0x0015A748 File Offset: 0x00158D48
		// (remove) Token: 0x06003E11 RID: 15889 RVA: 0x0015A780 File Offset: 0x00158D80
		internal event ItemInsertedHandler ItemInserted;

		// Token: 0x140001A5 RID: 421
		// (add) Token: 0x06003E12 RID: 15890 RVA: 0x0015A7B8 File Offset: 0x00158DB8
		// (remove) Token: 0x06003E13 RID: 15891 RVA: 0x0015A7F0 File Offset: 0x00158DF0
		internal event ItemRemovedHandler ItemRemoved;

		// Token: 0x06003E14 RID: 15892 RVA: 0x0015A825 File Offset: 0x00158E25
		private void OnInsert(object item)
		{
			if (this.ItemInserted != null)
			{
				this.ItemInserted(this, item);
			}
		}

		// Token: 0x06003E15 RID: 15893 RVA: 0x0015A83C File Offset: 0x00158E3C
		private void OnRemove(object oldValue)
		{
			if (this.ItemRemoved != null)
			{
				this.ItemRemoved(this, oldValue);
			}
		}

		// Token: 0x06003E16 RID: 15894 RVA: 0x0015A853 File Offset: 0x00158E53
		private void OnSet(object oldValue, object newValue)
		{
			this.OnInsert(newValue);
			this.OnRemove(oldValue);
		}

		// Token: 0x06003E17 RID: 15895 RVA: 0x0015A863 File Offset: 0x00158E63
		protected override Freezable CreateInstanceCore()
		{
			return new DrawingCollection();
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x0015A86C File Offset: 0x00158E6C
		protected override void CloneCore(Freezable source)
		{
			DrawingCollection drawingCollection = (DrawingCollection)source;
			base.CloneCore(source);
			int count = drawingCollection._collection.Count;
			this._collection = new FrugalStructList<Drawing>(count);
			for (int i = 0; i < count; i++)
			{
				Drawing drawing = drawingCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, drawing);
				this._collection.Add(drawing);
				this.OnInsert(drawing);
			}
		}

		// Token: 0x06003E19 RID: 15897 RVA: 0x0015A8DC File Offset: 0x00158EDC
		protected override void CloneCurrentValueCore(Freezable source)
		{
			DrawingCollection drawingCollection = (DrawingCollection)source;
			base.CloneCurrentValueCore(source);
			int count = drawingCollection._collection.Count;
			this._collection = new FrugalStructList<Drawing>(count);
			for (int i = 0; i < count; i++)
			{
				Drawing drawing = drawingCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, drawing);
				this._collection.Add(drawing);
				this.OnInsert(drawing);
			}
		}

		// Token: 0x06003E1A RID: 15898 RVA: 0x0015A94C File Offset: 0x00158F4C
		protected override void GetAsFrozenCore(Freezable source)
		{
			DrawingCollection drawingCollection = (DrawingCollection)source;
			base.GetAsFrozenCore(source);
			int count = drawingCollection._collection.Count;
			this._collection = new FrugalStructList<Drawing>(count);
			for (int i = 0; i < count; i++)
			{
				Drawing drawing = (Drawing)drawingCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, drawing);
				this._collection.Add(drawing);
				this.OnInsert(drawing);
			}
		}

		// Token: 0x06003E1B RID: 15899 RVA: 0x0015A9C0 File Offset: 0x00158FC0
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			DrawingCollection drawingCollection = (DrawingCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = drawingCollection._collection.Count;
			this._collection = new FrugalStructList<Drawing>(count);
			for (int i = 0; i < count; i++)
			{
				Drawing drawing = (Drawing)drawingCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, drawing);
				this._collection.Add(drawing);
				this.OnInsert(drawing);
			}
		}

		// Token: 0x06003E1C RID: 15900 RVA: 0x0015AA34 File Offset: 0x00159034
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking);
			int count = this._collection.Count;
			int num = 0;
			while (num < count && flag)
			{
				flag &= Freezable.Freeze(this._collection[num], isChecking);
				num++;
			}
			return flag;
		}

		// Token: 0x06003E1D RID: 15901 RVA: 0x0015AA7B File Offset: 0x0015907B
		public DrawingCollection()
		{
			this._collection = default(FrugalStructList<Drawing>);
		}

		// Token: 0x06003E1E RID: 15902 RVA: 0x0015AA8F File Offset: 0x0015908F
		public DrawingCollection(int capacity)
		{
			this._collection = new FrugalStructList<Drawing>(capacity);
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x0015AAA4 File Offset: 0x001590A4
		public DrawingCollection(IEnumerable<Drawing> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<Drawing> collection2 = collection as ICollection<Drawing>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Drawing>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Drawing>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Drawing>);
						foreach (Drawing drawing in collection)
						{
							if (drawing == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							Drawing drawing2 = drawing;
							base.OnFreezablePropertyChanged(null, drawing2);
							this._collection.Add(drawing2);
							this.OnInsert(drawing2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (Drawing drawing3 in collection)
					{
						if (drawing3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, drawing3);
						this.OnInsert(drawing3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04002846 RID: 10310
		private static DrawingCollection s_empty;

		// Token: 0x04002847 RID: 10311
		internal FrugalStructList<Drawing> _collection;

		// Token: 0x04002848 RID: 10312
		internal uint _version;

		// Token: 0x02000621 RID: 1569
		public struct Enumerator : IEnumerator, IEnumerator<Drawing>, IDisposable
		{
			// Token: 0x06003E20 RID: 15904 RVA: 0x0015ABD4 File Offset: 0x001591D4
			internal Enumerator(DrawingCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06003E21 RID: 15905 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06003E22 RID: 15906 RVA: 0x0015ABF8 File Offset: 0x001591F8
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					DrawingCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x06003E23 RID: 15907 RVA: 0x0015AC89 File Offset: 0x00159289
			public void Reset()
			{
				this._list.ReadPreamble();
				if (this._version == this._list._version)
				{
					this._index = -1;
					return;
				}
				throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
			}

			// Token: 0x17000DA7 RID: 3495
			// (get) Token: 0x06003E24 RID: 15908 RVA: 0x0015ACC0 File Offset: 0x001592C0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000DA8 RID: 3496
			// (get) Token: 0x06003E25 RID: 15909 RVA: 0x0015ACC8 File Offset: 0x001592C8
			public Drawing Current
			{
				get
				{
					if (this._index > -1)
					{
						return this._current;
					}
					if (this._index == -1)
					{
						throw new InvalidOperationException(SR.Get("Enumerator_NotStarted"));
					}
					throw new InvalidOperationException(SR.Get("Enumerator_ReachedEnd"));
				}
			}

			// Token: 0x04002849 RID: 10313
			private Drawing _current;

			// Token: 0x0400284A RID: 10314
			private DrawingCollection _list;

			// Token: 0x0400284B RID: 10315
			private uint _version;

			// Token: 0x0400284C RID: 10316
			private int _index;
		}
	}
}
