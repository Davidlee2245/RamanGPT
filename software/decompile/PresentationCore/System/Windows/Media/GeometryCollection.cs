using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.Collections;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x02000648 RID: 1608
	public sealed class GeometryCollection : Animatable, IList, ICollection, IEnumerable, IList<Geometry>, ICollection<Geometry>, IEnumerable<Geometry>
	{
		// Token: 0x06003FE6 RID: 16358 RVA: 0x0016081B File Offset: 0x0015EE1B
		public new GeometryCollection Clone()
		{
			return (GeometryCollection)base.Clone();
		}

		// Token: 0x06003FE7 RID: 16359 RVA: 0x00160828 File Offset: 0x0015EE28
		public new GeometryCollection CloneCurrentValue()
		{
			return (GeometryCollection)base.CloneCurrentValue();
		}

		// Token: 0x06003FE8 RID: 16360 RVA: 0x00160835 File Offset: 0x0015EE35
		public void Add(Geometry value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06003FE9 RID: 16361 RVA: 0x00160840 File Offset: 0x0015EE40
		public void Clear()
		{
			base.WritePreamble();
			FrugalStructList<Geometry> collection = this._collection;
			this._collection = new FrugalStructList<Geometry>(this._collection.Capacity);
			for (int i = collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(collection[i], null);
				this.OnRemove(collection[i]);
			}
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06003FEA RID: 16362 RVA: 0x001608B5 File Offset: 0x0015EEB5
		public bool Contains(Geometry value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06003FEB RID: 16363 RVA: 0x001608C9 File Offset: 0x0015EEC9
		public int IndexOf(Geometry value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06003FEC RID: 16364 RVA: 0x001608E0 File Offset: 0x0015EEE0
		public void Insert(int index, Geometry value)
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

		// Token: 0x06003FED RID: 16365 RVA: 0x00160938 File Offset: 0x0015EF38
		public bool Remove(Geometry value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				Geometry oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this.OnRemove(oldValue);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x00160996 File Offset: 0x0015EF96
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x001609A8 File Offset: 0x0015EFA8
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			Geometry oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this.OnRemove(oldValue);
			this._version += 1U;
		}

		// Token: 0x17000DF0 RID: 3568
		public Geometry this[int index]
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
					Geometry oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
					this.OnSet(oldValue, value);
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06003FF2 RID: 16370 RVA: 0x00160A7B File Offset: 0x0015F07B
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x00160A90 File Offset: 0x0015F090
		public void CopyTo(Geometry[] array, int index)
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

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003FF4 RID: 16372 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Geometry>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06003FF5 RID: 16373 RVA: 0x00160ADF File Offset: 0x0015F0DF
		public GeometryCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new GeometryCollection.Enumerator(this);
		}

		// Token: 0x06003FF6 RID: 16374 RVA: 0x00160AED File Offset: 0x0015F0ED
		IEnumerator<Geometry> IEnumerable<Geometry>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003FF7 RID: 16375 RVA: 0x00160AFA File Offset: 0x0015F0FA
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Geometry>)this).IsReadOnly;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003FF8 RID: 16376 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000DF5 RID: 3573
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

		// Token: 0x06003FFB RID: 16379 RVA: 0x00160B1B File Offset: 0x0015F11B
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06003FFC RID: 16380 RVA: 0x00160B2A File Offset: 0x0015F12A
		bool IList.Contains(object value)
		{
			return this.Contains(value as Geometry);
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x00160B38 File Offset: 0x0015F138
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as Geometry);
		}

		// Token: 0x06003FFE RID: 16382 RVA: 0x00160B46 File Offset: 0x0015F146
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06003FFF RID: 16383 RVA: 0x00160B56 File Offset: 0x0015F156
		void IList.Remove(object value)
		{
			this.Remove(value as Geometry);
		}

		// Token: 0x06004000 RID: 16384 RVA: 0x00160B68 File Offset: 0x0015F168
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

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06004001 RID: 16385 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06004002 RID: 16386 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x00160AED File Offset: 0x0015F0ED
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06004004 RID: 16388 RVA: 0x00160C2C File Offset: 0x0015F22C
		internal static GeometryCollection Empty
		{
			get
			{
				if (GeometryCollection.s_empty == null)
				{
					GeometryCollection geometryCollection = new GeometryCollection();
					geometryCollection.Freeze();
					GeometryCollection.s_empty = geometryCollection;
				}
				return GeometryCollection.s_empty;
			}
		}

		// Token: 0x06004005 RID: 16389 RVA: 0x00160C4A File Offset: 0x0015F24A
		internal Geometry Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06004006 RID: 16390 RVA: 0x00160C58 File Offset: 0x0015F258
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

		// Token: 0x06004007 RID: 16391 RVA: 0x00160CA0 File Offset: 0x0015F2A0
		private Geometry Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Geometry))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Geometry"
				}));
			}
			return (Geometry)value;
		}

		// Token: 0x06004008 RID: 16392 RVA: 0x00160D03 File Offset: 0x0015F303
		private int AddHelper(Geometry value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x00160D14 File Offset: 0x0015F314
		internal int AddWithoutFiringPublicEvents(Geometry value)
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

		// Token: 0x140001A6 RID: 422
		// (add) Token: 0x0600400A RID: 16394 RVA: 0x00160D68 File Offset: 0x0015F368
		// (remove) Token: 0x0600400B RID: 16395 RVA: 0x00160DA0 File Offset: 0x0015F3A0
		internal event ItemInsertedHandler ItemInserted;

		// Token: 0x140001A7 RID: 423
		// (add) Token: 0x0600400C RID: 16396 RVA: 0x00160DD8 File Offset: 0x0015F3D8
		// (remove) Token: 0x0600400D RID: 16397 RVA: 0x00160E10 File Offset: 0x0015F410
		internal event ItemRemovedHandler ItemRemoved;

		// Token: 0x0600400E RID: 16398 RVA: 0x00160E45 File Offset: 0x0015F445
		private void OnInsert(object item)
		{
			if (this.ItemInserted != null)
			{
				this.ItemInserted(this, item);
			}
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x00160E5C File Offset: 0x0015F45C
		private void OnRemove(object oldValue)
		{
			if (this.ItemRemoved != null)
			{
				this.ItemRemoved(this, oldValue);
			}
		}

		// Token: 0x06004010 RID: 16400 RVA: 0x00160E73 File Offset: 0x0015F473
		private void OnSet(object oldValue, object newValue)
		{
			this.OnInsert(newValue);
			this.OnRemove(oldValue);
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x00160E83 File Offset: 0x0015F483
		protected override Freezable CreateInstanceCore()
		{
			return new GeometryCollection();
		}

		// Token: 0x06004012 RID: 16402 RVA: 0x00160E8C File Offset: 0x0015F48C
		protected override void CloneCore(Freezable source)
		{
			GeometryCollection geometryCollection = (GeometryCollection)source;
			base.CloneCore(source);
			int count = geometryCollection._collection.Count;
			this._collection = new FrugalStructList<Geometry>(count);
			for (int i = 0; i < count; i++)
			{
				Geometry geometry = geometryCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, geometry);
				this._collection.Add(geometry);
				this.OnInsert(geometry);
			}
		}

		// Token: 0x06004013 RID: 16403 RVA: 0x00160EFC File Offset: 0x0015F4FC
		protected override void CloneCurrentValueCore(Freezable source)
		{
			GeometryCollection geometryCollection = (GeometryCollection)source;
			base.CloneCurrentValueCore(source);
			int count = geometryCollection._collection.Count;
			this._collection = new FrugalStructList<Geometry>(count);
			for (int i = 0; i < count; i++)
			{
				Geometry geometry = geometryCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, geometry);
				this._collection.Add(geometry);
				this.OnInsert(geometry);
			}
		}

		// Token: 0x06004014 RID: 16404 RVA: 0x00160F6C File Offset: 0x0015F56C
		protected override void GetAsFrozenCore(Freezable source)
		{
			GeometryCollection geometryCollection = (GeometryCollection)source;
			base.GetAsFrozenCore(source);
			int count = geometryCollection._collection.Count;
			this._collection = new FrugalStructList<Geometry>(count);
			for (int i = 0; i < count; i++)
			{
				Geometry geometry = (Geometry)geometryCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, geometry);
				this._collection.Add(geometry);
				this.OnInsert(geometry);
			}
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x00160FE0 File Offset: 0x0015F5E0
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			GeometryCollection geometryCollection = (GeometryCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = geometryCollection._collection.Count;
			this._collection = new FrugalStructList<Geometry>(count);
			for (int i = 0; i < count; i++)
			{
				Geometry geometry = (Geometry)geometryCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, geometry);
				this._collection.Add(geometry);
				this.OnInsert(geometry);
			}
		}

		// Token: 0x06004016 RID: 16406 RVA: 0x00161054 File Offset: 0x0015F654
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

		// Token: 0x06004017 RID: 16407 RVA: 0x0016109B File Offset: 0x0015F69B
		public GeometryCollection()
		{
			this._collection = default(FrugalStructList<Geometry>);
		}

		// Token: 0x06004018 RID: 16408 RVA: 0x001610AF File Offset: 0x0015F6AF
		public GeometryCollection(int capacity)
		{
			this._collection = new FrugalStructList<Geometry>(capacity);
		}

		// Token: 0x06004019 RID: 16409 RVA: 0x001610C4 File Offset: 0x0015F6C4
		public GeometryCollection(IEnumerable<Geometry> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<Geometry> collection2 = collection as ICollection<Geometry>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Geometry>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Geometry>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Geometry>);
						foreach (Geometry geometry in collection)
						{
							if (geometry == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							Geometry geometry2 = geometry;
							base.OnFreezablePropertyChanged(null, geometry2);
							this._collection.Add(geometry2);
							this.OnInsert(geometry2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (Geometry geometry3 in collection)
					{
						if (geometry3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, geometry3);
						this.OnInsert(geometry3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x040028D1 RID: 10449
		private static GeometryCollection s_empty;

		// Token: 0x040028D2 RID: 10450
		internal FrugalStructList<Geometry> _collection;

		// Token: 0x040028D3 RID: 10451
		internal uint _version;

		// Token: 0x0200064D RID: 1613
		public struct Enumerator : IEnumerator, IEnumerator<Geometry>, IDisposable
		{
			// Token: 0x06004027 RID: 16423 RVA: 0x00161623 File Offset: 0x0015FC23
			internal Enumerator(GeometryCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06004028 RID: 16424 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06004029 RID: 16425 RVA: 0x00161648 File Offset: 0x0015FC48
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					GeometryCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x0600402A RID: 16426 RVA: 0x001616D9 File Offset: 0x0015FCD9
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

			// Token: 0x17000DFC RID: 3580
			// (get) Token: 0x0600402B RID: 16427 RVA: 0x00161710 File Offset: 0x0015FD10
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000DFD RID: 3581
			// (get) Token: 0x0600402C RID: 16428 RVA: 0x00161718 File Offset: 0x0015FD18
			public Geometry Current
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

			// Token: 0x040028DB RID: 10459
			private Geometry _current;

			// Token: 0x040028DC RID: 10460
			private GeometryCollection _list;

			// Token: 0x040028DD RID: 10461
			private uint _version;

			// Token: 0x040028DE RID: 10462
			private int _index;
		}
	}
}
