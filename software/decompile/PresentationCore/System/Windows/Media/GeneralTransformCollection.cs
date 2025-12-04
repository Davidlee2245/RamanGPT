using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x020001CB RID: 459
	public sealed class GeneralTransformCollection : Animatable, IList, ICollection, IEnumerable, IList<GeneralTransform>, ICollection<GeneralTransform>, IEnumerable<GeneralTransform>
	{
		// Token: 0x06001684 RID: 5764 RVA: 0x000C6AE0 File Offset: 0x000C50E0
		public new GeneralTransformCollection Clone()
		{
			return (GeneralTransformCollection)base.Clone();
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x000C6AED File Offset: 0x000C50ED
		public new GeneralTransformCollection CloneCurrentValue()
		{
			return (GeneralTransformCollection)base.CloneCurrentValue();
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x000C6AFA File Offset: 0x000C50FA
		public void Add(GeneralTransform value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x000C6B04 File Offset: 0x000C5104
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

		// Token: 0x06001688 RID: 5768 RVA: 0x000C6B61 File Offset: 0x000C5161
		public bool Contains(GeneralTransform value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x000C6B75 File Offset: 0x000C5175
		public int IndexOf(GeneralTransform value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x000C6B8C File Offset: 0x000C518C
		public void Insert(int index, GeneralTransform value)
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

		// Token: 0x0600168B RID: 5771 RVA: 0x000C6BDC File Offset: 0x000C51DC
		public bool Remove(GeneralTransform value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				GeneralTransform oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x000C6C33 File Offset: 0x000C5233
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x000C6C44 File Offset: 0x000C5244
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			GeneralTransform oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x170003A9 RID: 937
		public GeneralTransform this[int index]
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
					GeneralTransform oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001690 RID: 5776 RVA: 0x000C6D07 File Offset: 0x000C5307
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x000C6D1C File Offset: 0x000C531C
		public void CopyTo(GeneralTransform[] array, int index)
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

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001692 RID: 5778 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<GeneralTransform>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x000C6D6B File Offset: 0x000C536B
		public GeneralTransformCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new GeneralTransformCollection.Enumerator(this);
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x000C6D79 File Offset: 0x000C5379
		IEnumerator<GeneralTransform> IEnumerable<GeneralTransform>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001695 RID: 5781 RVA: 0x000C6D86 File Offset: 0x000C5386
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<GeneralTransform>)this).IsReadOnly;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001696 RID: 5782 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170003AE RID: 942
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

		// Token: 0x06001699 RID: 5785 RVA: 0x000C6DA7 File Offset: 0x000C53A7
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x000C6DB6 File Offset: 0x000C53B6
		bool IList.Contains(object value)
		{
			return this.Contains(value as GeneralTransform);
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x000C6DC4 File Offset: 0x000C53C4
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as GeneralTransform);
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x000C6DD2 File Offset: 0x000C53D2
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x000C6DE2 File Offset: 0x000C53E2
		void IList.Remove(object value)
		{
			this.Remove(value as GeneralTransform);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x000C6DF4 File Offset: 0x000C53F4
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

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600169F RID: 5791 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060016A0 RID: 5792 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x000C6D79 File Offset: 0x000C5379
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060016A2 RID: 5794 RVA: 0x000C6EB8 File Offset: 0x000C54B8
		internal static GeneralTransformCollection Empty
		{
			get
			{
				if (GeneralTransformCollection.s_empty == null)
				{
					GeneralTransformCollection generalTransformCollection = new GeneralTransformCollection();
					generalTransformCollection.Freeze();
					GeneralTransformCollection.s_empty = generalTransformCollection;
				}
				return GeneralTransformCollection.s_empty;
			}
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x000C6ED6 File Offset: 0x000C54D6
		internal GeneralTransform Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x000C6EE4 File Offset: 0x000C54E4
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

		// Token: 0x060016A5 RID: 5797 RVA: 0x000C6F2C File Offset: 0x000C552C
		private GeneralTransform Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is GeneralTransform))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"GeneralTransform"
				}));
			}
			return (GeneralTransform)value;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x000C6F8F File Offset: 0x000C558F
		private int AddHelper(GeneralTransform value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x000C6FA0 File Offset: 0x000C55A0
		internal int AddWithoutFiringPublicEvents(GeneralTransform value)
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

		// Token: 0x060016A8 RID: 5800 RVA: 0x000C6FEA File Offset: 0x000C55EA
		protected override Freezable CreateInstanceCore()
		{
			return new GeneralTransformCollection();
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x000C6FF4 File Offset: 0x000C55F4
		protected override void CloneCore(Freezable source)
		{
			GeneralTransformCollection generalTransformCollection = (GeneralTransformCollection)source;
			base.CloneCore(source);
			int count = generalTransformCollection._collection.Count;
			this._collection = new FrugalStructList<GeneralTransform>(count);
			for (int i = 0; i < count; i++)
			{
				GeneralTransform generalTransform = generalTransformCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, generalTransform);
				this._collection.Add(generalTransform);
			}
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x000C705C File Offset: 0x000C565C
		protected override void CloneCurrentValueCore(Freezable source)
		{
			GeneralTransformCollection generalTransformCollection = (GeneralTransformCollection)source;
			base.CloneCurrentValueCore(source);
			int count = generalTransformCollection._collection.Count;
			this._collection = new FrugalStructList<GeneralTransform>(count);
			for (int i = 0; i < count; i++)
			{
				GeneralTransform generalTransform = generalTransformCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, generalTransform);
				this._collection.Add(generalTransform);
			}
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x000C70C4 File Offset: 0x000C56C4
		protected override void GetAsFrozenCore(Freezable source)
		{
			GeneralTransformCollection generalTransformCollection = (GeneralTransformCollection)source;
			base.GetAsFrozenCore(source);
			int count = generalTransformCollection._collection.Count;
			this._collection = new FrugalStructList<GeneralTransform>(count);
			for (int i = 0; i < count; i++)
			{
				GeneralTransform generalTransform = (GeneralTransform)generalTransformCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, generalTransform);
				this._collection.Add(generalTransform);
			}
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x000C7130 File Offset: 0x000C5730
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			GeneralTransformCollection generalTransformCollection = (GeneralTransformCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = generalTransformCollection._collection.Count;
			this._collection = new FrugalStructList<GeneralTransform>(count);
			for (int i = 0; i < count; i++)
			{
				GeneralTransform generalTransform = (GeneralTransform)generalTransformCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, generalTransform);
				this._collection.Add(generalTransform);
			}
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x000C719C File Offset: 0x000C579C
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

		// Token: 0x060016AE RID: 5806 RVA: 0x000C71E3 File Offset: 0x000C57E3
		public GeneralTransformCollection()
		{
			this._collection = default(FrugalStructList<GeneralTransform>);
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x000C71F7 File Offset: 0x000C57F7
		public GeneralTransformCollection(int capacity)
		{
			this._collection = new FrugalStructList<GeneralTransform>(capacity);
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x000C720C File Offset: 0x000C580C
		public GeneralTransformCollection(IEnumerable<GeneralTransform> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<GeneralTransform> collection2 = collection as ICollection<GeneralTransform>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<GeneralTransform>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<GeneralTransform>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<GeneralTransform>);
						foreach (GeneralTransform generalTransform in collection)
						{
							if (generalTransform == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							GeneralTransform generalTransform2 = generalTransform;
							base.OnFreezablePropertyChanged(null, generalTransform2);
							this._collection.Add(generalTransform2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (GeneralTransform generalTransform3 in collection)
					{
						if (generalTransform3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, generalTransform3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04000E3E RID: 3646
		private static GeneralTransformCollection s_empty;

		// Token: 0x04000E3F RID: 3647
		internal FrugalStructList<GeneralTransform> _collection;

		// Token: 0x04000E40 RID: 3648
		internal uint _version;

		// Token: 0x02000649 RID: 1609
		public struct Enumerator : IEnumerator, IEnumerator<GeneralTransform>, IDisposable
		{
			// Token: 0x0600401A RID: 16410 RVA: 0x001611F4 File Offset: 0x0015F7F4
			internal Enumerator(GeneralTransformCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x0600401B RID: 16411 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600401C RID: 16412 RVA: 0x00161218 File Offset: 0x0015F818
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					GeneralTransformCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x0600401D RID: 16413 RVA: 0x001612A9 File Offset: 0x0015F8A9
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

			// Token: 0x17000DF9 RID: 3577
			// (get) Token: 0x0600401E RID: 16414 RVA: 0x001612E0 File Offset: 0x0015F8E0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000DFA RID: 3578
			// (get) Token: 0x0600401F RID: 16415 RVA: 0x001612E8 File Offset: 0x0015F8E8
			public GeneralTransform Current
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

			// Token: 0x040028D4 RID: 10452
			private GeneralTransform _current;

			// Token: 0x040028D5 RID: 10453
			private GeneralTransformCollection _list;

			// Token: 0x040028D6 RID: 10454
			private uint _version;

			// Token: 0x040028D7 RID: 10455
			private int _index;
		}
	}
}
