using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008A6 RID: 2214
	public sealed class BitmapEffectCollection : Animatable, IList, ICollection, IEnumerable, IList<BitmapEffect>, ICollection<BitmapEffect>, IEnumerable<BitmapEffect>
	{
		// Token: 0x06005741 RID: 22337 RVA: 0x001A5C2E File Offset: 0x001A422E
		public new BitmapEffectCollection Clone()
		{
			return (BitmapEffectCollection)base.Clone();
		}

		// Token: 0x06005742 RID: 22338 RVA: 0x001A5C3B File Offset: 0x001A423B
		public new BitmapEffectCollection CloneCurrentValue()
		{
			return (BitmapEffectCollection)base.CloneCurrentValue();
		}

		// Token: 0x06005743 RID: 22339 RVA: 0x001A5C48 File Offset: 0x001A4248
		public void Add(BitmapEffect value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06005744 RID: 22340 RVA: 0x001A5C54 File Offset: 0x001A4254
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

		// Token: 0x06005745 RID: 22341 RVA: 0x001A5CB1 File Offset: 0x001A42B1
		public bool Contains(BitmapEffect value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06005746 RID: 22342 RVA: 0x001A5CC5 File Offset: 0x001A42C5
		public int IndexOf(BitmapEffect value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06005747 RID: 22343 RVA: 0x001A5CDC File Offset: 0x001A42DC
		public void Insert(int index, BitmapEffect value)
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

		// Token: 0x06005748 RID: 22344 RVA: 0x001A5D2C File Offset: 0x001A432C
		public bool Remove(BitmapEffect value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				BitmapEffect oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06005749 RID: 22345 RVA: 0x001A5D83 File Offset: 0x001A4383
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x0600574A RID: 22346 RVA: 0x001A5D94 File Offset: 0x001A4394
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			BitmapEffect oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x1700125C RID: 4700
		public BitmapEffect this[int index]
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
					BitmapEffect oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x0600574D RID: 22349 RVA: 0x001A5E57 File Offset: 0x001A4457
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x0600574E RID: 22350 RVA: 0x001A5E6C File Offset: 0x001A446C
		public void CopyTo(BitmapEffect[] array, int index)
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

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x0600574F RID: 22351 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<BitmapEffect>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06005750 RID: 22352 RVA: 0x001A5EBB File Offset: 0x001A44BB
		public BitmapEffectCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new BitmapEffectCollection.Enumerator(this);
		}

		// Token: 0x06005751 RID: 22353 RVA: 0x001A5EC9 File Offset: 0x001A44C9
		IEnumerator<BitmapEffect> IEnumerable<BitmapEffect>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x06005752 RID: 22354 RVA: 0x001A5ED6 File Offset: 0x001A44D6
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<BitmapEffect>)this).IsReadOnly;
			}
		}

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x06005753 RID: 22355 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001261 RID: 4705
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

		// Token: 0x06005756 RID: 22358 RVA: 0x001A5EF7 File Offset: 0x001A44F7
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06005757 RID: 22359 RVA: 0x001A5F06 File Offset: 0x001A4506
		bool IList.Contains(object value)
		{
			return this.Contains(value as BitmapEffect);
		}

		// Token: 0x06005758 RID: 22360 RVA: 0x001A5F14 File Offset: 0x001A4514
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as BitmapEffect);
		}

		// Token: 0x06005759 RID: 22361 RVA: 0x001A5F22 File Offset: 0x001A4522
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x0600575A RID: 22362 RVA: 0x001A5F32 File Offset: 0x001A4532
		void IList.Remove(object value)
		{
			this.Remove(value as BitmapEffect);
		}

		// Token: 0x0600575B RID: 22363 RVA: 0x001A5F44 File Offset: 0x001A4544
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

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x0600575C RID: 22364 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x0600575D RID: 22365 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x0600575E RID: 22366 RVA: 0x001A5EC9 File Offset: 0x001A44C9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x0600575F RID: 22367 RVA: 0x001A6008 File Offset: 0x001A4608
		internal static BitmapEffectCollection Empty
		{
			get
			{
				if (BitmapEffectCollection.s_empty == null)
				{
					BitmapEffectCollection bitmapEffectCollection = new BitmapEffectCollection();
					bitmapEffectCollection.Freeze();
					BitmapEffectCollection.s_empty = bitmapEffectCollection;
				}
				return BitmapEffectCollection.s_empty;
			}
		}

		// Token: 0x06005760 RID: 22368 RVA: 0x001A6026 File Offset: 0x001A4626
		internal BitmapEffect Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06005761 RID: 22369 RVA: 0x001A6034 File Offset: 0x001A4634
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

		// Token: 0x06005762 RID: 22370 RVA: 0x001A607C File Offset: 0x001A467C
		private BitmapEffect Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is BitmapEffect))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"BitmapEffect"
				}));
			}
			return (BitmapEffect)value;
		}

		// Token: 0x06005763 RID: 22371 RVA: 0x001A60DF File Offset: 0x001A46DF
		private int AddHelper(BitmapEffect value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06005764 RID: 22372 RVA: 0x001A60F0 File Offset: 0x001A46F0
		internal int AddWithoutFiringPublicEvents(BitmapEffect value)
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

		// Token: 0x06005765 RID: 22373 RVA: 0x001A613A File Offset: 0x001A473A
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapEffectCollection();
		}

		// Token: 0x06005766 RID: 22374 RVA: 0x001A6144 File Offset: 0x001A4744
		protected override void CloneCore(Freezable source)
		{
			BitmapEffectCollection bitmapEffectCollection = (BitmapEffectCollection)source;
			base.CloneCore(source);
			int count = bitmapEffectCollection._collection.Count;
			this._collection = new FrugalStructList<BitmapEffect>(count);
			for (int i = 0; i < count; i++)
			{
				BitmapEffect bitmapEffect = bitmapEffectCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, bitmapEffect);
				this._collection.Add(bitmapEffect);
			}
		}

		// Token: 0x06005767 RID: 22375 RVA: 0x001A61AC File Offset: 0x001A47AC
		protected override void CloneCurrentValueCore(Freezable source)
		{
			BitmapEffectCollection bitmapEffectCollection = (BitmapEffectCollection)source;
			base.CloneCurrentValueCore(source);
			int count = bitmapEffectCollection._collection.Count;
			this._collection = new FrugalStructList<BitmapEffect>(count);
			for (int i = 0; i < count; i++)
			{
				BitmapEffect bitmapEffect = bitmapEffectCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, bitmapEffect);
				this._collection.Add(bitmapEffect);
			}
		}

		// Token: 0x06005768 RID: 22376 RVA: 0x001A6214 File Offset: 0x001A4814
		protected override void GetAsFrozenCore(Freezable source)
		{
			BitmapEffectCollection bitmapEffectCollection = (BitmapEffectCollection)source;
			base.GetAsFrozenCore(source);
			int count = bitmapEffectCollection._collection.Count;
			this._collection = new FrugalStructList<BitmapEffect>(count);
			for (int i = 0; i < count; i++)
			{
				BitmapEffect bitmapEffect = (BitmapEffect)bitmapEffectCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, bitmapEffect);
				this._collection.Add(bitmapEffect);
			}
		}

		// Token: 0x06005769 RID: 22377 RVA: 0x001A6280 File Offset: 0x001A4880
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			BitmapEffectCollection bitmapEffectCollection = (BitmapEffectCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = bitmapEffectCollection._collection.Count;
			this._collection = new FrugalStructList<BitmapEffect>(count);
			for (int i = 0; i < count; i++)
			{
				BitmapEffect bitmapEffect = (BitmapEffect)bitmapEffectCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, bitmapEffect);
				this._collection.Add(bitmapEffect);
			}
		}

		// Token: 0x0600576A RID: 22378 RVA: 0x001A62EC File Offset: 0x001A48EC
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

		// Token: 0x0600576B RID: 22379 RVA: 0x001A6333 File Offset: 0x001A4933
		public BitmapEffectCollection()
		{
			this._collection = default(FrugalStructList<BitmapEffect>);
		}

		// Token: 0x0600576C RID: 22380 RVA: 0x001A6347 File Offset: 0x001A4947
		public BitmapEffectCollection(int capacity)
		{
			this._collection = new FrugalStructList<BitmapEffect>(capacity);
		}

		// Token: 0x0600576D RID: 22381 RVA: 0x001A635C File Offset: 0x001A495C
		public BitmapEffectCollection(IEnumerable<BitmapEffect> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<BitmapEffect> collection2 = collection as ICollection<BitmapEffect>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<BitmapEffect>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<BitmapEffect>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<BitmapEffect>);
						foreach (BitmapEffect bitmapEffect in collection)
						{
							if (bitmapEffect == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							BitmapEffect bitmapEffect2 = bitmapEffect;
							base.OnFreezablePropertyChanged(null, bitmapEffect2);
							this._collection.Add(bitmapEffect2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (BitmapEffect bitmapEffect3 in collection)
					{
						if (bitmapEffect3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, bitmapEffect3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x0400306A RID: 12394
		private static BitmapEffectCollection s_empty;

		// Token: 0x0400306B RID: 12395
		internal FrugalStructList<BitmapEffect> _collection;

		// Token: 0x0400306C RID: 12396
		internal uint _version;

		// Token: 0x020008BC RID: 2236
		public struct Enumerator : IEnumerator, IEnumerator<BitmapEffect>, IDisposable
		{
			// Token: 0x06005854 RID: 22612 RVA: 0x001A9690 File Offset: 0x001A7C90
			internal Enumerator(BitmapEffectCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06005855 RID: 22613 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06005856 RID: 22614 RVA: 0x001A96B4 File Offset: 0x001A7CB4
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					BitmapEffectCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x06005857 RID: 22615 RVA: 0x001A9745 File Offset: 0x001A7D45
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

			// Token: 0x17001288 RID: 4744
			// (get) Token: 0x06005858 RID: 22616 RVA: 0x001A977C File Offset: 0x001A7D7C
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17001289 RID: 4745
			// (get) Token: 0x06005859 RID: 22617 RVA: 0x001A9784 File Offset: 0x001A7D84
			public BitmapEffect Current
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

			// Token: 0x04003102 RID: 12546
			private BitmapEffect _current;

			// Token: 0x04003103 RID: 12547
			private BitmapEffectCollection _list;

			// Token: 0x04003104 RID: 12548
			private uint _version;

			// Token: 0x04003105 RID: 12549
			private int _index;
		}
	}
}
