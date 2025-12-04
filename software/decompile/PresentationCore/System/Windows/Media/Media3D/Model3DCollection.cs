using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.Collections;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000716 RID: 1814
	public sealed class Model3DCollection : Animatable, IList, ICollection, IEnumerable, IList<Model3D>, ICollection<Model3D>, IEnumerable<Model3D>
	{
		// Token: 0x06004648 RID: 17992 RVA: 0x001727AD File Offset: 0x00170DAD
		public new Model3DCollection Clone()
		{
			return (Model3DCollection)base.Clone();
		}

		// Token: 0x06004649 RID: 17993 RVA: 0x001727BA File Offset: 0x00170DBA
		public new Model3DCollection CloneCurrentValue()
		{
			return (Model3DCollection)base.CloneCurrentValue();
		}

		// Token: 0x0600464A RID: 17994 RVA: 0x001727C7 File Offset: 0x00170DC7
		public void Add(Model3D value)
		{
			this.AddHelper(value);
		}

		// Token: 0x0600464B RID: 17995 RVA: 0x001727D4 File Offset: 0x00170DD4
		public void Clear()
		{
			base.WritePreamble();
			FrugalStructList<Model3D> collection = this._collection;
			this._collection = new FrugalStructList<Model3D>(this._collection.Capacity);
			for (int i = collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(collection[i], null);
				this.OnRemove(collection[i]);
			}
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x0600464C RID: 17996 RVA: 0x00172849 File Offset: 0x00170E49
		public bool Contains(Model3D value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x0600464D RID: 17997 RVA: 0x0017285D File Offset: 0x00170E5D
		public int IndexOf(Model3D value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x0600464E RID: 17998 RVA: 0x00172874 File Offset: 0x00170E74
		public void Insert(int index, Model3D value)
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

		// Token: 0x0600464F RID: 17999 RVA: 0x001728CC File Offset: 0x00170ECC
		public bool Remove(Model3D value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				Model3D oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this.OnRemove(oldValue);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06004650 RID: 18000 RVA: 0x0017292A File Offset: 0x00170F2A
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06004651 RID: 18001 RVA: 0x0017293C File Offset: 0x00170F3C
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			Model3D oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this.OnRemove(oldValue);
			this._version += 1U;
		}

		// Token: 0x17000F12 RID: 3858
		public Model3D this[int index]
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
					Model3D oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
					this.OnSet(oldValue, value);
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06004654 RID: 18004 RVA: 0x00172A0F File Offset: 0x0017100F
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06004655 RID: 18005 RVA: 0x00172A24 File Offset: 0x00171024
		public void CopyTo(Model3D[] array, int index)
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

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06004656 RID: 18006 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Model3D>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004657 RID: 18007 RVA: 0x00172A73 File Offset: 0x00171073
		public Model3DCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new Model3DCollection.Enumerator(this);
		}

		// Token: 0x06004658 RID: 18008 RVA: 0x00172A81 File Offset: 0x00171081
		IEnumerator<Model3D> IEnumerable<Model3D>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06004659 RID: 18009 RVA: 0x00172A8E File Offset: 0x0017108E
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Model3D>)this).IsReadOnly;
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x0600465A RID: 18010 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000F17 RID: 3863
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

		// Token: 0x0600465D RID: 18013 RVA: 0x00172AAF File Offset: 0x001710AF
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x00172ABE File Offset: 0x001710BE
		bool IList.Contains(object value)
		{
			return this.Contains(value as Model3D);
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x00172ACC File Offset: 0x001710CC
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as Model3D);
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x00172ADA File Offset: 0x001710DA
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x00172AEA File Offset: 0x001710EA
		void IList.Remove(object value)
		{
			this.Remove(value as Model3D);
		}

		// Token: 0x06004662 RID: 18018 RVA: 0x00172AFC File Offset: 0x001710FC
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

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06004663 RID: 18019 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06004664 RID: 18020 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x00172A81 File Offset: 0x00171081
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06004666 RID: 18022 RVA: 0x00172BC0 File Offset: 0x001711C0
		internal static Model3DCollection Empty
		{
			get
			{
				if (Model3DCollection.s_empty == null)
				{
					Model3DCollection model3DCollection = new Model3DCollection();
					model3DCollection.Freeze();
					Model3DCollection.s_empty = model3DCollection;
				}
				return Model3DCollection.s_empty;
			}
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x00172BDE File Offset: 0x001711DE
		internal Model3D Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x00172BEC File Offset: 0x001711EC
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

		// Token: 0x06004669 RID: 18025 RVA: 0x00172C34 File Offset: 0x00171234
		private Model3D Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Model3D))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Model3D"
				}));
			}
			return (Model3D)value;
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x00172C97 File Offset: 0x00171297
		private int AddHelper(Model3D value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x00172CA8 File Offset: 0x001712A8
		internal int AddWithoutFiringPublicEvents(Model3D value)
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

		// Token: 0x140001CC RID: 460
		// (add) Token: 0x0600466C RID: 18028 RVA: 0x00172CFC File Offset: 0x001712FC
		// (remove) Token: 0x0600466D RID: 18029 RVA: 0x00172D34 File Offset: 0x00171334
		internal event ItemInsertedHandler ItemInserted;

		// Token: 0x140001CD RID: 461
		// (add) Token: 0x0600466E RID: 18030 RVA: 0x00172D6C File Offset: 0x0017136C
		// (remove) Token: 0x0600466F RID: 18031 RVA: 0x00172DA4 File Offset: 0x001713A4
		internal event ItemRemovedHandler ItemRemoved;

		// Token: 0x06004670 RID: 18032 RVA: 0x00172DD9 File Offset: 0x001713D9
		private void OnInsert(object item)
		{
			if (this.ItemInserted != null)
			{
				this.ItemInserted(this, item);
			}
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x00172DF0 File Offset: 0x001713F0
		private void OnRemove(object oldValue)
		{
			if (this.ItemRemoved != null)
			{
				this.ItemRemoved(this, oldValue);
			}
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x00172E07 File Offset: 0x00171407
		private void OnSet(object oldValue, object newValue)
		{
			this.OnInsert(newValue);
			this.OnRemove(oldValue);
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x00172E17 File Offset: 0x00171417
		protected override Freezable CreateInstanceCore()
		{
			return new Model3DCollection();
		}

		// Token: 0x06004674 RID: 18036 RVA: 0x00172E20 File Offset: 0x00171420
		protected override void CloneCore(Freezable source)
		{
			Model3DCollection model3DCollection = (Model3DCollection)source;
			base.CloneCore(source);
			int count = model3DCollection._collection.Count;
			this._collection = new FrugalStructList<Model3D>(count);
			for (int i = 0; i < count; i++)
			{
				Model3D model3D = model3DCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, model3D);
				this._collection.Add(model3D);
				this.OnInsert(model3D);
			}
		}

		// Token: 0x06004675 RID: 18037 RVA: 0x00172E90 File Offset: 0x00171490
		protected override void CloneCurrentValueCore(Freezable source)
		{
			Model3DCollection model3DCollection = (Model3DCollection)source;
			base.CloneCurrentValueCore(source);
			int count = model3DCollection._collection.Count;
			this._collection = new FrugalStructList<Model3D>(count);
			for (int i = 0; i < count; i++)
			{
				Model3D model3D = model3DCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, model3D);
				this._collection.Add(model3D);
				this.OnInsert(model3D);
			}
		}

		// Token: 0x06004676 RID: 18038 RVA: 0x00172F00 File Offset: 0x00171500
		protected override void GetAsFrozenCore(Freezable source)
		{
			Model3DCollection model3DCollection = (Model3DCollection)source;
			base.GetAsFrozenCore(source);
			int count = model3DCollection._collection.Count;
			this._collection = new FrugalStructList<Model3D>(count);
			for (int i = 0; i < count; i++)
			{
				Model3D model3D = (Model3D)model3DCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, model3D);
				this._collection.Add(model3D);
				this.OnInsert(model3D);
			}
		}

		// Token: 0x06004677 RID: 18039 RVA: 0x00172F74 File Offset: 0x00171574
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			Model3DCollection model3DCollection = (Model3DCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = model3DCollection._collection.Count;
			this._collection = new FrugalStructList<Model3D>(count);
			for (int i = 0; i < count; i++)
			{
				Model3D model3D = (Model3D)model3DCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, model3D);
				this._collection.Add(model3D);
				this.OnInsert(model3D);
			}
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x00172FE8 File Offset: 0x001715E8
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

		// Token: 0x06004679 RID: 18041 RVA: 0x0017302F File Offset: 0x0017162F
		public Model3DCollection()
		{
			this._collection = default(FrugalStructList<Model3D>);
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x00173043 File Offset: 0x00171643
		public Model3DCollection(int capacity)
		{
			this._collection = new FrugalStructList<Model3D>(capacity);
		}

		// Token: 0x0600467B RID: 18043 RVA: 0x00173058 File Offset: 0x00171658
		public Model3DCollection(IEnumerable<Model3D> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<Model3D> collection2 = collection as ICollection<Model3D>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Model3D>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Model3D>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Model3D>);
						foreach (Model3D model3D in collection)
						{
							if (model3D == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							Model3D model3D2 = model3D;
							base.OnFreezablePropertyChanged(null, model3D2);
							this._collection.Add(model3D2);
							this.OnInsert(model3D2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (Model3D model3D3 in collection)
					{
						if (model3D3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, model3D3);
						this.OnInsert(model3D3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04002C2A RID: 11306
		private static Model3DCollection s_empty;

		// Token: 0x04002C2B RID: 11307
		internal FrugalStructList<Model3D> _collection;

		// Token: 0x04002C2C RID: 11308
		internal uint _version;

		// Token: 0x0200073F RID: 1855
		public struct Enumerator : IEnumerator, IEnumerator<Model3D>, IDisposable
		{
			// Token: 0x0600480B RID: 18443 RVA: 0x00177C3A File Offset: 0x0017623A
			internal Enumerator(Model3DCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x0600480C RID: 18444 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600480D RID: 18445 RVA: 0x00177C60 File Offset: 0x00176260
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					Model3DCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x0600480E RID: 18446 RVA: 0x00177CF1 File Offset: 0x001762F1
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

			// Token: 0x17000F68 RID: 3944
			// (get) Token: 0x0600480F RID: 18447 RVA: 0x00177D28 File Offset: 0x00176328
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000F69 RID: 3945
			// (get) Token: 0x06004810 RID: 18448 RVA: 0x00177D30 File Offset: 0x00176330
			public Model3D Current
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

			// Token: 0x04002D23 RID: 11555
			private Model3D _current;

			// Token: 0x04002D24 RID: 11556
			private Model3DCollection _list;

			// Token: 0x04002D25 RID: 11557
			private uint _version;

			// Token: 0x04002D26 RID: 11558
			private int _index;
		}
	}
}
