using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.Collections;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000732 RID: 1842
	public sealed class Transform3DCollection : Animatable, IList, ICollection, IEnumerable, IList<Transform3D>, ICollection<Transform3D>, IEnumerable<Transform3D>
	{
		// Token: 0x06004793 RID: 18323 RVA: 0x00176811 File Offset: 0x00174E11
		public new Transform3DCollection Clone()
		{
			return (Transform3DCollection)base.Clone();
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x0017681E File Offset: 0x00174E1E
		public new Transform3DCollection CloneCurrentValue()
		{
			return (Transform3DCollection)base.CloneCurrentValue();
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x0017682B File Offset: 0x00174E2B
		public void Add(Transform3D value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x00176838 File Offset: 0x00174E38
		public void Clear()
		{
			base.WritePreamble();
			FrugalStructList<Transform3D> collection = this._collection;
			this._collection = new FrugalStructList<Transform3D>(this._collection.Capacity);
			for (int i = collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(collection[i], null);
				this.OnRemove(collection[i]);
			}
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06004797 RID: 18327 RVA: 0x001768AD File Offset: 0x00174EAD
		public bool Contains(Transform3D value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x001768C1 File Offset: 0x00174EC1
		public int IndexOf(Transform3D value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06004799 RID: 18329 RVA: 0x001768D8 File Offset: 0x00174ED8
		public void Insert(int index, Transform3D value)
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

		// Token: 0x0600479A RID: 18330 RVA: 0x00176930 File Offset: 0x00174F30
		public bool Remove(Transform3D value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				Transform3D oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this.OnRemove(oldValue);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x0017698E File Offset: 0x00174F8E
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x0600479C RID: 18332 RVA: 0x001769A0 File Offset: 0x00174FA0
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			Transform3D oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this.OnRemove(oldValue);
			this._version += 1U;
		}

		// Token: 0x17000F53 RID: 3923
		public Transform3D this[int index]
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
					Transform3D oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
					this.OnSet(oldValue, value);
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x0600479F RID: 18335 RVA: 0x00176A73 File Offset: 0x00175073
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x060047A0 RID: 18336 RVA: 0x00176A88 File Offset: 0x00175088
		public void CopyTo(Transform3D[] array, int index)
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

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x060047A1 RID: 18337 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Transform3D>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x060047A2 RID: 18338 RVA: 0x00176AD7 File Offset: 0x001750D7
		public Transform3DCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new Transform3DCollection.Enumerator(this);
		}

		// Token: 0x060047A3 RID: 18339 RVA: 0x00176AE5 File Offset: 0x001750E5
		IEnumerator<Transform3D> IEnumerable<Transform3D>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x060047A4 RID: 18340 RVA: 0x00176AF2 File Offset: 0x001750F2
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Transform3D>)this).IsReadOnly;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x060047A5 RID: 18341 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000F58 RID: 3928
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

		// Token: 0x060047A8 RID: 18344 RVA: 0x00176B13 File Offset: 0x00175113
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x060047A9 RID: 18345 RVA: 0x00176B22 File Offset: 0x00175122
		bool IList.Contains(object value)
		{
			return this.Contains(value as Transform3D);
		}

		// Token: 0x060047AA RID: 18346 RVA: 0x00176B30 File Offset: 0x00175130
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as Transform3D);
		}

		// Token: 0x060047AB RID: 18347 RVA: 0x00176B3E File Offset: 0x0017513E
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x060047AC RID: 18348 RVA: 0x00176B4E File Offset: 0x0017514E
		void IList.Remove(object value)
		{
			this.Remove(value as Transform3D);
		}

		// Token: 0x060047AD RID: 18349 RVA: 0x00176B60 File Offset: 0x00175160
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

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x060047AE RID: 18350 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x060047AF RID: 18351 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x060047B0 RID: 18352 RVA: 0x00176AE5 File Offset: 0x001750E5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x060047B1 RID: 18353 RVA: 0x00176C24 File Offset: 0x00175224
		internal static Transform3DCollection Empty
		{
			get
			{
				if (Transform3DCollection.s_empty == null)
				{
					Transform3DCollection transform3DCollection = new Transform3DCollection();
					transform3DCollection.Freeze();
					Transform3DCollection.s_empty = transform3DCollection;
				}
				return Transform3DCollection.s_empty;
			}
		}

		// Token: 0x060047B2 RID: 18354 RVA: 0x00176C42 File Offset: 0x00175242
		internal Transform3D Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x060047B3 RID: 18355 RVA: 0x00176C50 File Offset: 0x00175250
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

		// Token: 0x060047B4 RID: 18356 RVA: 0x00176C98 File Offset: 0x00175298
		private Transform3D Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Transform3D))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Transform3D"
				}));
			}
			return (Transform3D)value;
		}

		// Token: 0x060047B5 RID: 18357 RVA: 0x00176CFB File Offset: 0x001752FB
		private int AddHelper(Transform3D value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x060047B6 RID: 18358 RVA: 0x00176D0C File Offset: 0x0017530C
		internal int AddWithoutFiringPublicEvents(Transform3D value)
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

		// Token: 0x140001CE RID: 462
		// (add) Token: 0x060047B7 RID: 18359 RVA: 0x00176D60 File Offset: 0x00175360
		// (remove) Token: 0x060047B8 RID: 18360 RVA: 0x00176D98 File Offset: 0x00175398
		internal event ItemInsertedHandler ItemInserted;

		// Token: 0x140001CF RID: 463
		// (add) Token: 0x060047B9 RID: 18361 RVA: 0x00176DD0 File Offset: 0x001753D0
		// (remove) Token: 0x060047BA RID: 18362 RVA: 0x00176E08 File Offset: 0x00175408
		internal event ItemRemovedHandler ItemRemoved;

		// Token: 0x060047BB RID: 18363 RVA: 0x00176E3D File Offset: 0x0017543D
		private void OnInsert(object item)
		{
			if (this.ItemInserted != null)
			{
				this.ItemInserted(this, item);
			}
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x00176E54 File Offset: 0x00175454
		private void OnRemove(object oldValue)
		{
			if (this.ItemRemoved != null)
			{
				this.ItemRemoved(this, oldValue);
			}
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x00176E6B File Offset: 0x0017546B
		private void OnSet(object oldValue, object newValue)
		{
			this.OnInsert(newValue);
			this.OnRemove(oldValue);
		}

		// Token: 0x060047BE RID: 18366 RVA: 0x00176E7B File Offset: 0x0017547B
		protected override Freezable CreateInstanceCore()
		{
			return new Transform3DCollection();
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x00176E84 File Offset: 0x00175484
		protected override void CloneCore(Freezable source)
		{
			Transform3DCollection transform3DCollection = (Transform3DCollection)source;
			base.CloneCore(source);
			int count = transform3DCollection._collection.Count;
			this._collection = new FrugalStructList<Transform3D>(count);
			for (int i = 0; i < count; i++)
			{
				Transform3D transform3D = transform3DCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, transform3D);
				this._collection.Add(transform3D);
				this.OnInsert(transform3D);
			}
		}

		// Token: 0x060047C0 RID: 18368 RVA: 0x00176EF4 File Offset: 0x001754F4
		protected override void CloneCurrentValueCore(Freezable source)
		{
			Transform3DCollection transform3DCollection = (Transform3DCollection)source;
			base.CloneCurrentValueCore(source);
			int count = transform3DCollection._collection.Count;
			this._collection = new FrugalStructList<Transform3D>(count);
			for (int i = 0; i < count; i++)
			{
				Transform3D transform3D = transform3DCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, transform3D);
				this._collection.Add(transform3D);
				this.OnInsert(transform3D);
			}
		}

		// Token: 0x060047C1 RID: 18369 RVA: 0x00176F64 File Offset: 0x00175564
		protected override void GetAsFrozenCore(Freezable source)
		{
			Transform3DCollection transform3DCollection = (Transform3DCollection)source;
			base.GetAsFrozenCore(source);
			int count = transform3DCollection._collection.Count;
			this._collection = new FrugalStructList<Transform3D>(count);
			for (int i = 0; i < count; i++)
			{
				Transform3D transform3D = (Transform3D)transform3DCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, transform3D);
				this._collection.Add(transform3D);
				this.OnInsert(transform3D);
			}
		}

		// Token: 0x060047C2 RID: 18370 RVA: 0x00176FD8 File Offset: 0x001755D8
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			Transform3DCollection transform3DCollection = (Transform3DCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = transform3DCollection._collection.Count;
			this._collection = new FrugalStructList<Transform3D>(count);
			for (int i = 0; i < count; i++)
			{
				Transform3D transform3D = (Transform3D)transform3DCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, transform3D);
				this._collection.Add(transform3D);
				this.OnInsert(transform3D);
			}
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x0017704C File Offset: 0x0017564C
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

		// Token: 0x060047C4 RID: 18372 RVA: 0x00177093 File Offset: 0x00175693
		public Transform3DCollection()
		{
			this._collection = default(FrugalStructList<Transform3D>);
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x001770A7 File Offset: 0x001756A7
		public Transform3DCollection(int capacity)
		{
			this._collection = new FrugalStructList<Transform3D>(capacity);
		}

		// Token: 0x060047C6 RID: 18374 RVA: 0x001770BC File Offset: 0x001756BC
		public Transform3DCollection(IEnumerable<Transform3D> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<Transform3D> collection2 = collection as ICollection<Transform3D>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Transform3D>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Transform3D>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Transform3D>);
						foreach (Transform3D transform3D in collection)
						{
							if (transform3D == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							Transform3D transform3D2 = transform3D;
							base.OnFreezablePropertyChanged(null, transform3D2);
							this._collection.Add(transform3D2);
							this.OnInsert(transform3D2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (Transform3D transform3D3 in collection)
					{
						if (transform3D3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, transform3D3);
						this.OnInsert(transform3D3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04002CFA RID: 11514
		private static Transform3DCollection s_empty;

		// Token: 0x04002CFB RID: 11515
		internal FrugalStructList<Transform3D> _collection;

		// Token: 0x04002CFC RID: 11516
		internal uint _version;

		// Token: 0x02000746 RID: 1862
		public struct Enumerator : IEnumerator, IEnumerator<Transform3D>, IDisposable
		{
			// Token: 0x0600482F RID: 18479 RVA: 0x00178096 File Offset: 0x00176696
			internal Enumerator(Transform3DCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06004830 RID: 18480 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06004831 RID: 18481 RVA: 0x001780BC File Offset: 0x001766BC
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					Transform3DCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x06004832 RID: 18482 RVA: 0x0017814D File Offset: 0x0017674D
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

			// Token: 0x17000F6A RID: 3946
			// (get) Token: 0x06004833 RID: 18483 RVA: 0x00178184 File Offset: 0x00176784
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000F6B RID: 3947
			// (get) Token: 0x06004834 RID: 18484 RVA: 0x0017818C File Offset: 0x0017678C
			public Transform3D Current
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

			// Token: 0x04002D27 RID: 11559
			private Transform3D _current;

			// Token: 0x04002D28 RID: 11560
			private Transform3DCollection _list;

			// Token: 0x04002D29 RID: 11561
			private uint _version;

			// Token: 0x04002D2A RID: 11562
			private int _index;
		}
	}
}
