using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.Collections;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200070F RID: 1807
	public sealed class MaterialCollection : Animatable, IList, ICollection, IEnumerable, IList<Material>, ICollection<Material>, IEnumerable<Material>
	{
		// Token: 0x060045EB RID: 17899 RVA: 0x00171489 File Offset: 0x0016FA89
		public new MaterialCollection Clone()
		{
			return (MaterialCollection)base.Clone();
		}

		// Token: 0x060045EC RID: 17900 RVA: 0x00171496 File Offset: 0x0016FA96
		public new MaterialCollection CloneCurrentValue()
		{
			return (MaterialCollection)base.CloneCurrentValue();
		}

		// Token: 0x060045ED RID: 17901 RVA: 0x001714A3 File Offset: 0x0016FAA3
		public void Add(Material value)
		{
			this.AddHelper(value);
		}

		// Token: 0x060045EE RID: 17902 RVA: 0x001714B0 File Offset: 0x0016FAB0
		public void Clear()
		{
			base.WritePreamble();
			FrugalStructList<Material> collection = this._collection;
			this._collection = new FrugalStructList<Material>(this._collection.Capacity);
			for (int i = collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(collection[i], null);
				this.OnRemove(collection[i]);
			}
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060045EF RID: 17903 RVA: 0x00171525 File Offset: 0x0016FB25
		public bool Contains(Material value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x060045F0 RID: 17904 RVA: 0x00171539 File Offset: 0x0016FB39
		public int IndexOf(Material value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x060045F1 RID: 17905 RVA: 0x00171550 File Offset: 0x0016FB50
		public void Insert(int index, Material value)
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

		// Token: 0x060045F2 RID: 17906 RVA: 0x001715A8 File Offset: 0x0016FBA8
		public bool Remove(Material value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				Material oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this.OnRemove(oldValue);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x060045F3 RID: 17907 RVA: 0x00171606 File Offset: 0x0016FC06
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x060045F4 RID: 17908 RVA: 0x00171618 File Offset: 0x0016FC18
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			Material oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this.OnRemove(oldValue);
			this._version += 1U;
		}

		// Token: 0x17000F04 RID: 3844
		public Material this[int index]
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
					Material oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
					this.OnSet(oldValue, value);
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060045F7 RID: 17911 RVA: 0x001716EB File Offset: 0x0016FCEB
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x060045F8 RID: 17912 RVA: 0x00171700 File Offset: 0x0016FD00
		public void CopyTo(Material[] array, int index)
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

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060045F9 RID: 17913 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Material>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x060045FA RID: 17914 RVA: 0x0017174F File Offset: 0x0016FD4F
		public MaterialCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new MaterialCollection.Enumerator(this);
		}

		// Token: 0x060045FB RID: 17915 RVA: 0x0017175D File Offset: 0x0016FD5D
		IEnumerator<Material> IEnumerable<Material>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060045FC RID: 17916 RVA: 0x0017176A File Offset: 0x0016FD6A
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Material>)this).IsReadOnly;
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060045FD RID: 17917 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000F09 RID: 3849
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

		// Token: 0x06004600 RID: 17920 RVA: 0x0017178B File Offset: 0x0016FD8B
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06004601 RID: 17921 RVA: 0x0017179A File Offset: 0x0016FD9A
		bool IList.Contains(object value)
		{
			return this.Contains(value as Material);
		}

		// Token: 0x06004602 RID: 17922 RVA: 0x001717A8 File Offset: 0x0016FDA8
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as Material);
		}

		// Token: 0x06004603 RID: 17923 RVA: 0x001717B6 File Offset: 0x0016FDB6
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06004604 RID: 17924 RVA: 0x001717C6 File Offset: 0x0016FDC6
		void IList.Remove(object value)
		{
			this.Remove(value as Material);
		}

		// Token: 0x06004605 RID: 17925 RVA: 0x001717D8 File Offset: 0x0016FDD8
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

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06004606 RID: 17926 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06004607 RID: 17927 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06004608 RID: 17928 RVA: 0x0017175D File Offset: 0x0016FD5D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06004609 RID: 17929 RVA: 0x0017189C File Offset: 0x0016FE9C
		internal static MaterialCollection Empty
		{
			get
			{
				if (MaterialCollection.s_empty == null)
				{
					MaterialCollection materialCollection = new MaterialCollection();
					materialCollection.Freeze();
					MaterialCollection.s_empty = materialCollection;
				}
				return MaterialCollection.s_empty;
			}
		}

		// Token: 0x0600460A RID: 17930 RVA: 0x001718BA File Offset: 0x0016FEBA
		internal Material Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x0600460B RID: 17931 RVA: 0x001718C8 File Offset: 0x0016FEC8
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

		// Token: 0x0600460C RID: 17932 RVA: 0x00171910 File Offset: 0x0016FF10
		private Material Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Material))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Material"
				}));
			}
			return (Material)value;
		}

		// Token: 0x0600460D RID: 17933 RVA: 0x00171973 File Offset: 0x0016FF73
		private int AddHelper(Material value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x0600460E RID: 17934 RVA: 0x00171984 File Offset: 0x0016FF84
		internal int AddWithoutFiringPublicEvents(Material value)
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

		// Token: 0x140001CA RID: 458
		// (add) Token: 0x0600460F RID: 17935 RVA: 0x001719D8 File Offset: 0x0016FFD8
		// (remove) Token: 0x06004610 RID: 17936 RVA: 0x00171A10 File Offset: 0x00170010
		internal event ItemInsertedHandler ItemInserted;

		// Token: 0x140001CB RID: 459
		// (add) Token: 0x06004611 RID: 17937 RVA: 0x00171A48 File Offset: 0x00170048
		// (remove) Token: 0x06004612 RID: 17938 RVA: 0x00171A80 File Offset: 0x00170080
		internal event ItemRemovedHandler ItemRemoved;

		// Token: 0x06004613 RID: 17939 RVA: 0x00171AB5 File Offset: 0x001700B5
		private void OnInsert(object item)
		{
			if (this.ItemInserted != null)
			{
				this.ItemInserted(this, item);
			}
		}

		// Token: 0x06004614 RID: 17940 RVA: 0x00171ACC File Offset: 0x001700CC
		private void OnRemove(object oldValue)
		{
			if (this.ItemRemoved != null)
			{
				this.ItemRemoved(this, oldValue);
			}
		}

		// Token: 0x06004615 RID: 17941 RVA: 0x00171AE3 File Offset: 0x001700E3
		private void OnSet(object oldValue, object newValue)
		{
			this.OnInsert(newValue);
			this.OnRemove(oldValue);
		}

		// Token: 0x06004616 RID: 17942 RVA: 0x00171AF3 File Offset: 0x001700F3
		protected override Freezable CreateInstanceCore()
		{
			return new MaterialCollection();
		}

		// Token: 0x06004617 RID: 17943 RVA: 0x00171AFC File Offset: 0x001700FC
		protected override void CloneCore(Freezable source)
		{
			MaterialCollection materialCollection = (MaterialCollection)source;
			base.CloneCore(source);
			int count = materialCollection._collection.Count;
			this._collection = new FrugalStructList<Material>(count);
			for (int i = 0; i < count; i++)
			{
				Material material = materialCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, material);
				this._collection.Add(material);
				this.OnInsert(material);
			}
		}

		// Token: 0x06004618 RID: 17944 RVA: 0x00171B6C File Offset: 0x0017016C
		protected override void CloneCurrentValueCore(Freezable source)
		{
			MaterialCollection materialCollection = (MaterialCollection)source;
			base.CloneCurrentValueCore(source);
			int count = materialCollection._collection.Count;
			this._collection = new FrugalStructList<Material>(count);
			for (int i = 0; i < count; i++)
			{
				Material material = materialCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, material);
				this._collection.Add(material);
				this.OnInsert(material);
			}
		}

		// Token: 0x06004619 RID: 17945 RVA: 0x00171BDC File Offset: 0x001701DC
		protected override void GetAsFrozenCore(Freezable source)
		{
			MaterialCollection materialCollection = (MaterialCollection)source;
			base.GetAsFrozenCore(source);
			int count = materialCollection._collection.Count;
			this._collection = new FrugalStructList<Material>(count);
			for (int i = 0; i < count; i++)
			{
				Material material = (Material)materialCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, material);
				this._collection.Add(material);
				this.OnInsert(material);
			}
		}

		// Token: 0x0600461A RID: 17946 RVA: 0x00171C50 File Offset: 0x00170250
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			MaterialCollection materialCollection = (MaterialCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = materialCollection._collection.Count;
			this._collection = new FrugalStructList<Material>(count);
			for (int i = 0; i < count; i++)
			{
				Material material = (Material)materialCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, material);
				this._collection.Add(material);
				this.OnInsert(material);
			}
		}

		// Token: 0x0600461B RID: 17947 RVA: 0x00171CC4 File Offset: 0x001702C4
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

		// Token: 0x0600461C RID: 17948 RVA: 0x00171D0B File Offset: 0x0017030B
		public MaterialCollection()
		{
			this._collection = default(FrugalStructList<Material>);
		}

		// Token: 0x0600461D RID: 17949 RVA: 0x00171D1F File Offset: 0x0017031F
		public MaterialCollection(int capacity)
		{
			this._collection = new FrugalStructList<Material>(capacity);
		}

		// Token: 0x0600461E RID: 17950 RVA: 0x00171D34 File Offset: 0x00170334
		public MaterialCollection(IEnumerable<Material> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<Material> collection2 = collection as ICollection<Material>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Material>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Material>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Material>);
						foreach (Material material in collection)
						{
							if (material == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							Material material2 = material;
							base.OnFreezablePropertyChanged(null, material2);
							this._collection.Add(material2);
							this.OnInsert(material2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (Material material3 in collection)
					{
						if (material3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, material3);
						this.OnInsert(material3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04002C0B RID: 11275
		private static MaterialCollection s_empty;

		// Token: 0x04002C0C RID: 11276
		internal FrugalStructList<Material> _collection;

		// Token: 0x04002C0D RID: 11277
		internal uint _version;

		// Token: 0x0200073D RID: 1853
		public struct Enumerator : IEnumerator, IEnumerator<Material>, IDisposable
		{
			// Token: 0x06004800 RID: 18432 RVA: 0x00177A82 File Offset: 0x00176082
			internal Enumerator(MaterialCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06004801 RID: 18433 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06004802 RID: 18434 RVA: 0x00177AA8 File Offset: 0x001760A8
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					MaterialCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x06004803 RID: 18435 RVA: 0x00177B39 File Offset: 0x00176139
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

			// Token: 0x17000F66 RID: 3942
			// (get) Token: 0x06004804 RID: 18436 RVA: 0x00177B70 File Offset: 0x00176170
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000F67 RID: 3943
			// (get) Token: 0x06004805 RID: 18437 RVA: 0x00177B78 File Offset: 0x00176178
			public Material Current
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

			// Token: 0x04002D1F RID: 11551
			private Material _current;

			// Token: 0x04002D20 RID: 11552
			private MaterialCollection _list;

			// Token: 0x04002D21 RID: 11553
			private uint _version;

			// Token: 0x04002D22 RID: 11554
			private int _index;
		}
	}
}
