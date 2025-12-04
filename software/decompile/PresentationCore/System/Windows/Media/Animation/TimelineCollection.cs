using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000770 RID: 1904
	public sealed class TimelineCollection : Animatable, IList, ICollection, IEnumerable, IList<Timeline>, ICollection<Timeline>, IEnumerable<Timeline>
	{
		// Token: 0x06004957 RID: 18775 RVA: 0x0017BD39 File Offset: 0x0017A339
		public new TimelineCollection Clone()
		{
			return (TimelineCollection)base.Clone();
		}

		// Token: 0x06004958 RID: 18776 RVA: 0x0017BD46 File Offset: 0x0017A346
		public new TimelineCollection CloneCurrentValue()
		{
			return (TimelineCollection)base.CloneCurrentValue();
		}

		// Token: 0x06004959 RID: 18777 RVA: 0x0017BD53 File Offset: 0x0017A353
		public void Add(Timeline value)
		{
			this.AddHelper(value);
		}

		// Token: 0x0600495A RID: 18778 RVA: 0x0017BD60 File Offset: 0x0017A360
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

		// Token: 0x0600495B RID: 18779 RVA: 0x0017BDBD File Offset: 0x0017A3BD
		public bool Contains(Timeline value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x0600495C RID: 18780 RVA: 0x0017BDD1 File Offset: 0x0017A3D1
		public int IndexOf(Timeline value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x0600495D RID: 18781 RVA: 0x0017BDE8 File Offset: 0x0017A3E8
		public void Insert(int index, Timeline value)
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

		// Token: 0x0600495E RID: 18782 RVA: 0x0017BE38 File Offset: 0x0017A438
		public bool Remove(Timeline value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				Timeline oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x0600495F RID: 18783 RVA: 0x0017BE8F File Offset: 0x0017A48F
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06004960 RID: 18784 RVA: 0x0017BEA0 File Offset: 0x0017A4A0
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			Timeline oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000FA9 RID: 4009
		public Timeline this[int index]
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
					Timeline oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06004963 RID: 18787 RVA: 0x0017BF63 File Offset: 0x0017A563
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06004964 RID: 18788 RVA: 0x0017BF78 File Offset: 0x0017A578
		public void CopyTo(Timeline[] array, int index)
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

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06004965 RID: 18789 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Timeline>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004966 RID: 18790 RVA: 0x0017BFC7 File Offset: 0x0017A5C7
		public TimelineCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new TimelineCollection.Enumerator(this);
		}

		// Token: 0x06004967 RID: 18791 RVA: 0x0017BFD5 File Offset: 0x0017A5D5
		IEnumerator<Timeline> IEnumerable<Timeline>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06004968 RID: 18792 RVA: 0x0017BFE2 File Offset: 0x0017A5E2
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Timeline>)this).IsReadOnly;
			}
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06004969 RID: 18793 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000FAE RID: 4014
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

		// Token: 0x0600496C RID: 18796 RVA: 0x0017C003 File Offset: 0x0017A603
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x0600496D RID: 18797 RVA: 0x0017C012 File Offset: 0x0017A612
		bool IList.Contains(object value)
		{
			return this.Contains(value as Timeline);
		}

		// Token: 0x0600496E RID: 18798 RVA: 0x0017C020 File Offset: 0x0017A620
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as Timeline);
		}

		// Token: 0x0600496F RID: 18799 RVA: 0x0017C02E File Offset: 0x0017A62E
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x0017C03E File Offset: 0x0017A63E
		void IList.Remove(object value)
		{
			this.Remove(value as Timeline);
		}

		// Token: 0x06004971 RID: 18801 RVA: 0x0017C050 File Offset: 0x0017A650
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

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06004972 RID: 18802 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06004973 RID: 18803 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06004974 RID: 18804 RVA: 0x0017BFD5 File Offset: 0x0017A5D5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06004975 RID: 18805 RVA: 0x0017C114 File Offset: 0x0017A714
		internal static TimelineCollection Empty
		{
			get
			{
				if (TimelineCollection.s_empty == null)
				{
					TimelineCollection timelineCollection = new TimelineCollection();
					timelineCollection.Freeze();
					TimelineCollection.s_empty = timelineCollection;
				}
				return TimelineCollection.s_empty;
			}
		}

		// Token: 0x06004976 RID: 18806 RVA: 0x0017C132 File Offset: 0x0017A732
		internal Timeline Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06004977 RID: 18807 RVA: 0x0017C140 File Offset: 0x0017A740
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

		// Token: 0x06004978 RID: 18808 RVA: 0x0017C188 File Offset: 0x0017A788
		private Timeline Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Timeline))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Timeline"
				}));
			}
			return (Timeline)value;
		}

		// Token: 0x06004979 RID: 18809 RVA: 0x0017C1EB File Offset: 0x0017A7EB
		private int AddHelper(Timeline value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x0600497A RID: 18810 RVA: 0x0017C1FC File Offset: 0x0017A7FC
		internal int AddWithoutFiringPublicEvents(Timeline value)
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

		// Token: 0x0600497B RID: 18811 RVA: 0x0017C246 File Offset: 0x0017A846
		protected override Freezable CreateInstanceCore()
		{
			return new TimelineCollection();
		}

		// Token: 0x0600497C RID: 18812 RVA: 0x0017C250 File Offset: 0x0017A850
		protected override void CloneCore(Freezable source)
		{
			TimelineCollection timelineCollection = (TimelineCollection)source;
			base.CloneCore(source);
			int count = timelineCollection._collection.Count;
			this._collection = new FrugalStructList<Timeline>(count);
			for (int i = 0; i < count; i++)
			{
				Timeline timeline = timelineCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, timeline);
				this._collection.Add(timeline);
			}
		}

		// Token: 0x0600497D RID: 18813 RVA: 0x0017C2B8 File Offset: 0x0017A8B8
		protected override void CloneCurrentValueCore(Freezable source)
		{
			TimelineCollection timelineCollection = (TimelineCollection)source;
			base.CloneCurrentValueCore(source);
			int count = timelineCollection._collection.Count;
			this._collection = new FrugalStructList<Timeline>(count);
			for (int i = 0; i < count; i++)
			{
				Timeline timeline = timelineCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, timeline);
				this._collection.Add(timeline);
			}
		}

		// Token: 0x0600497E RID: 18814 RVA: 0x0017C320 File Offset: 0x0017A920
		protected override void GetAsFrozenCore(Freezable source)
		{
			TimelineCollection timelineCollection = (TimelineCollection)source;
			base.GetAsFrozenCore(source);
			int count = timelineCollection._collection.Count;
			this._collection = new FrugalStructList<Timeline>(count);
			for (int i = 0; i < count; i++)
			{
				Timeline timeline = (Timeline)timelineCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, timeline);
				this._collection.Add(timeline);
			}
		}

		// Token: 0x0600497F RID: 18815 RVA: 0x0017C38C File Offset: 0x0017A98C
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			TimelineCollection timelineCollection = (TimelineCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = timelineCollection._collection.Count;
			this._collection = new FrugalStructList<Timeline>(count);
			for (int i = 0; i < count; i++)
			{
				Timeline timeline = (Timeline)timelineCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, timeline);
				this._collection.Add(timeline);
			}
		}

		// Token: 0x06004980 RID: 18816 RVA: 0x0017C3F8 File Offset: 0x0017A9F8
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

		// Token: 0x06004981 RID: 18817 RVA: 0x0017C43F File Offset: 0x0017AA3F
		public TimelineCollection()
		{
			this._collection = default(FrugalStructList<Timeline>);
		}

		// Token: 0x06004982 RID: 18818 RVA: 0x0017C453 File Offset: 0x0017AA53
		public TimelineCollection(int capacity)
		{
			this._collection = new FrugalStructList<Timeline>(capacity);
		}

		// Token: 0x06004983 RID: 18819 RVA: 0x0017C468 File Offset: 0x0017AA68
		public TimelineCollection(IEnumerable<Timeline> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<Timeline> collection2 = collection as ICollection<Timeline>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Timeline>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Timeline>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Timeline>);
						foreach (Timeline timeline in collection)
						{
							if (timeline == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							Timeline timeline2 = timeline;
							base.OnFreezablePropertyChanged(null, timeline2);
							this._collection.Add(timeline2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (Timeline timeline3 in collection)
					{
						if (timeline3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, timeline3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04002D8B RID: 11659
		private static TimelineCollection s_empty;

		// Token: 0x04002D8C RID: 11660
		internal FrugalStructList<Timeline> _collection;

		// Token: 0x04002D8D RID: 11661
		internal uint _version;

		// Token: 0x02000848 RID: 2120
		public struct Enumerator : IEnumerator, IEnumerator<Timeline>, IDisposable
		{
			// Token: 0x06005353 RID: 21331 RVA: 0x00198222 File Offset: 0x00196822
			internal Enumerator(TimelineCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06005354 RID: 21332 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06005355 RID: 21333 RVA: 0x00198248 File Offset: 0x00196848
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					TimelineCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x06005356 RID: 21334 RVA: 0x001982D9 File Offset: 0x001968D9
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

			// Token: 0x17001185 RID: 4485
			// (get) Token: 0x06005357 RID: 21335 RVA: 0x00198310 File Offset: 0x00196910
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17001186 RID: 4486
			// (get) Token: 0x06005358 RID: 21336 RVA: 0x00198318 File Offset: 0x00196918
			public Timeline Current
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

			// Token: 0x04002F0A RID: 12042
			private Timeline _current;

			// Token: 0x04002F0B RID: 12043
			private TimelineCollection _list;

			// Token: 0x04002F0C RID: 12044
			private uint _version;

			// Token: 0x04002F0D RID: 12045
			private int _index;
		}
	}
}
