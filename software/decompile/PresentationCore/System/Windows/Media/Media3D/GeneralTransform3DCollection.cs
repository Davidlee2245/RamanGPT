using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200070A RID: 1802
	public sealed class GeneralTransform3DCollection : Animatable, IList, ICollection, IEnumerable, IList<GeneralTransform3D>, ICollection<GeneralTransform3D>, IEnumerable<GeneralTransform3D>
	{
		// Token: 0x0600458D RID: 17805 RVA: 0x00170206 File Offset: 0x0016E806
		public new GeneralTransform3DCollection Clone()
		{
			return (GeneralTransform3DCollection)base.Clone();
		}

		// Token: 0x0600458E RID: 17806 RVA: 0x00170213 File Offset: 0x0016E813
		public new GeneralTransform3DCollection CloneCurrentValue()
		{
			return (GeneralTransform3DCollection)base.CloneCurrentValue();
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x00170220 File Offset: 0x0016E820
		public void Add(GeneralTransform3D value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x0017022C File Offset: 0x0016E82C
		public void Clear()
		{
			base.WritePreamble();
			for (int i = this._collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(this._collection[i], null);
			}
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x00170289 File Offset: 0x0016E889
		public bool Contains(GeneralTransform3D value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x0017029D File Offset: 0x0016E89D
		public int IndexOf(GeneralTransform3D value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x001702B4 File Offset: 0x0016E8B4
		public void Insert(int index, GeneralTransform3D value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x00170304 File Offset: 0x0016E904
		public bool Remove(GeneralTransform3D value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				GeneralTransform3D oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x0017035B File Offset: 0x0016E95B
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x0017036C File Offset: 0x0016E96C
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			GeneralTransform3D oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000EF3 RID: 3827
		public GeneralTransform3D this[int index]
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
					GeneralTransform3D oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06004599 RID: 17817 RVA: 0x0017042F File Offset: 0x0016EA2F
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x0600459A RID: 17818 RVA: 0x00170444 File Offset: 0x0016EA44
		public void CopyTo(GeneralTransform3D[] array, int index)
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

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x0600459B RID: 17819 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<GeneralTransform3D>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x0600459C RID: 17820 RVA: 0x00170493 File Offset: 0x0016EA93
		public GeneralTransform3DCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new GeneralTransform3DCollection.Enumerator(this);
		}

		// Token: 0x0600459D RID: 17821 RVA: 0x001704A1 File Offset: 0x0016EAA1
		IEnumerator<GeneralTransform3D> IEnumerable<GeneralTransform3D>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x0600459E RID: 17822 RVA: 0x001704AE File Offset: 0x0016EAAE
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<GeneralTransform3D>)this).IsReadOnly;
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x0600459F RID: 17823 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000EF8 RID: 3832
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

		// Token: 0x060045A2 RID: 17826 RVA: 0x001704CF File Offset: 0x0016EACF
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x001704DE File Offset: 0x0016EADE
		bool IList.Contains(object value)
		{
			return this.Contains(value as GeneralTransform3D);
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x001704EC File Offset: 0x0016EAEC
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as GeneralTransform3D);
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x001704FA File Offset: 0x0016EAFA
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x0017050A File Offset: 0x0016EB0A
		void IList.Remove(object value)
		{
			this.Remove(value as GeneralTransform3D);
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x0017051C File Offset: 0x0016EB1C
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

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x060045A8 RID: 17832 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x060045A9 RID: 17833 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x060045AA RID: 17834 RVA: 0x001704A1 File Offset: 0x0016EAA1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x060045AB RID: 17835 RVA: 0x001705E0 File Offset: 0x0016EBE0
		internal static GeneralTransform3DCollection Empty
		{
			get
			{
				if (GeneralTransform3DCollection.s_empty == null)
				{
					GeneralTransform3DCollection generalTransform3DCollection = new GeneralTransform3DCollection();
					generalTransform3DCollection.Freeze();
					GeneralTransform3DCollection.s_empty = generalTransform3DCollection;
				}
				return GeneralTransform3DCollection.s_empty;
			}
		}

		// Token: 0x060045AC RID: 17836 RVA: 0x001705FE File Offset: 0x0016EBFE
		internal GeneralTransform3D Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x060045AD RID: 17837 RVA: 0x0017060C File Offset: 0x0016EC0C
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

		// Token: 0x060045AE RID: 17838 RVA: 0x00170654 File Offset: 0x0016EC54
		private GeneralTransform3D Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is GeneralTransform3D))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"GeneralTransform3D"
				}));
			}
			return (GeneralTransform3D)value;
		}

		// Token: 0x060045AF RID: 17839 RVA: 0x001706B7 File Offset: 0x0016ECB7
		private int AddHelper(GeneralTransform3D value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x060045B0 RID: 17840 RVA: 0x001706C8 File Offset: 0x0016ECC8
		internal int AddWithoutFiringPublicEvents(GeneralTransform3D value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			int result = this._collection.Add(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x060045B1 RID: 17841 RVA: 0x00170712 File Offset: 0x0016ED12
		protected override Freezable CreateInstanceCore()
		{
			return new GeneralTransform3DCollection();
		}

		// Token: 0x060045B2 RID: 17842 RVA: 0x0017071C File Offset: 0x0016ED1C
		protected override void CloneCore(Freezable source)
		{
			GeneralTransform3DCollection generalTransform3DCollection = (GeneralTransform3DCollection)source;
			base.CloneCore(source);
			int count = generalTransform3DCollection._collection.Count;
			this._collection = new FrugalStructList<GeneralTransform3D>(count);
			for (int i = 0; i < count; i++)
			{
				GeneralTransform3D generalTransform3D = generalTransform3DCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, generalTransform3D);
				this._collection.Add(generalTransform3D);
			}
		}

		// Token: 0x060045B3 RID: 17843 RVA: 0x00170784 File Offset: 0x0016ED84
		protected override void CloneCurrentValueCore(Freezable source)
		{
			GeneralTransform3DCollection generalTransform3DCollection = (GeneralTransform3DCollection)source;
			base.CloneCurrentValueCore(source);
			int count = generalTransform3DCollection._collection.Count;
			this._collection = new FrugalStructList<GeneralTransform3D>(count);
			for (int i = 0; i < count; i++)
			{
				GeneralTransform3D generalTransform3D = generalTransform3DCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, generalTransform3D);
				this._collection.Add(generalTransform3D);
			}
		}

		// Token: 0x060045B4 RID: 17844 RVA: 0x001707EC File Offset: 0x0016EDEC
		protected override void GetAsFrozenCore(Freezable source)
		{
			GeneralTransform3DCollection generalTransform3DCollection = (GeneralTransform3DCollection)source;
			base.GetAsFrozenCore(source);
			int count = generalTransform3DCollection._collection.Count;
			this._collection = new FrugalStructList<GeneralTransform3D>(count);
			for (int i = 0; i < count; i++)
			{
				GeneralTransform3D generalTransform3D = (GeneralTransform3D)generalTransform3DCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, generalTransform3D);
				this._collection.Add(generalTransform3D);
			}
		}

		// Token: 0x060045B5 RID: 17845 RVA: 0x00170858 File Offset: 0x0016EE58
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			GeneralTransform3DCollection generalTransform3DCollection = (GeneralTransform3DCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = generalTransform3DCollection._collection.Count;
			this._collection = new FrugalStructList<GeneralTransform3D>(count);
			for (int i = 0; i < count; i++)
			{
				GeneralTransform3D generalTransform3D = (GeneralTransform3D)generalTransform3DCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, generalTransform3D);
				this._collection.Add(generalTransform3D);
			}
		}

		// Token: 0x060045B6 RID: 17846 RVA: 0x001708C4 File Offset: 0x0016EEC4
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

		// Token: 0x060045B7 RID: 17847 RVA: 0x0017090B File Offset: 0x0016EF0B
		public GeneralTransform3DCollection()
		{
			this._collection = default(FrugalStructList<GeneralTransform3D>);
		}

		// Token: 0x060045B8 RID: 17848 RVA: 0x0017091F File Offset: 0x0016EF1F
		public GeneralTransform3DCollection(int capacity)
		{
			this._collection = new FrugalStructList<GeneralTransform3D>(capacity);
		}

		// Token: 0x060045B9 RID: 17849 RVA: 0x00170934 File Offset: 0x0016EF34
		public GeneralTransform3DCollection(IEnumerable<GeneralTransform3D> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<GeneralTransform3D> collection2 = collection as ICollection<GeneralTransform3D>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<GeneralTransform3D>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<GeneralTransform3D>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<GeneralTransform3D>);
						foreach (GeneralTransform3D generalTransform3D in collection)
						{
							if (generalTransform3D == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							GeneralTransform3D generalTransform3D2 = generalTransform3D;
							base.OnFreezablePropertyChanged(null, generalTransform3D2);
							this._collection.Add(generalTransform3D2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (GeneralTransform3D generalTransform3D3 in collection)
					{
						if (generalTransform3D3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, generalTransform3D3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04002BF8 RID: 11256
		private static GeneralTransform3DCollection s_empty;

		// Token: 0x04002BF9 RID: 11257
		internal FrugalStructList<GeneralTransform3D> _collection;

		// Token: 0x04002BFA RID: 11258
		internal uint _version;

		// Token: 0x0200073C RID: 1852
		public struct Enumerator : IEnumerator, IEnumerator<GeneralTransform3D>, IDisposable
		{
			// Token: 0x060047FA RID: 18426 RVA: 0x00177953 File Offset: 0x00175F53
			internal Enumerator(GeneralTransform3DCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x060047FB RID: 18427 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060047FC RID: 18428 RVA: 0x00177978 File Offset: 0x00175F78
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					GeneralTransform3DCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x060047FD RID: 18429 RVA: 0x00177A09 File Offset: 0x00176009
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

			// Token: 0x17000F64 RID: 3940
			// (get) Token: 0x060047FE RID: 18430 RVA: 0x00177A40 File Offset: 0x00176040
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000F65 RID: 3941
			// (get) Token: 0x060047FF RID: 18431 RVA: 0x00177A48 File Offset: 0x00176048
			public GeneralTransform3D Current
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

			// Token: 0x04002D1B RID: 11547
			private GeneralTransform3D _current;

			// Token: 0x04002D1C RID: 11548
			private GeneralTransform3DCollection _list;

			// Token: 0x04002D1D RID: 11549
			private uint _version;

			// Token: 0x04002D1E RID: 11550
			private int _index;
		}
	}
}
