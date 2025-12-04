using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Converters;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x02000120 RID: 288
	[TypeConverter(typeof(PathFigureCollectionConverter))]
	[ValueSerializer(typeof(PathFigureCollectionValueSerializer))]
	public sealed class PathFigureCollection : Animatable, IList, ICollection, IEnumerable, IList<PathFigure>, ICollection<PathFigure>, IEnumerable<PathFigure>, IFormattable
	{
		// Token: 0x06000E7F RID: 3711 RVA: 0x000AA1EC File Offset: 0x000A87EC
		internal bool CanSerializeToString()
		{
			bool flag = true;
			int num = 0;
			while (num < this._collection.Count && flag)
			{
				flag &= this._collection[num].CanSerializeToString();
				num++;
			}
			return flag;
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x000AA22A File Offset: 0x000A882A
		public new PathFigureCollection Clone()
		{
			return (PathFigureCollection)base.Clone();
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x000AA237 File Offset: 0x000A8837
		public new PathFigureCollection CloneCurrentValue()
		{
			return (PathFigureCollection)base.CloneCurrentValue();
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x000AA244 File Offset: 0x000A8844
		public void Add(PathFigure value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x000AA250 File Offset: 0x000A8850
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

		// Token: 0x06000E84 RID: 3716 RVA: 0x000AA2AD File Offset: 0x000A88AD
		public bool Contains(PathFigure value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x000AA2C1 File Offset: 0x000A88C1
		public int IndexOf(PathFigure value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x000AA2D8 File Offset: 0x000A88D8
		public void Insert(int index, PathFigure value)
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

		// Token: 0x06000E87 RID: 3719 RVA: 0x000AA328 File Offset: 0x000A8928
		public bool Remove(PathFigure value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				PathFigure oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x000AA37F File Offset: 0x000A897F
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x000AA390 File Offset: 0x000A8990
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			PathFigure oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x170001F6 RID: 502
		public PathFigure this[int index]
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
					PathFigure oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x000AA453 File Offset: 0x000A8A53
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x000AA468 File Offset: 0x000A8A68
		public void CopyTo(PathFigure[] array, int index)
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

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<PathFigure>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x000AA4C5 File Offset: 0x000A8AC5
		public PathFigureCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new PathFigureCollection.Enumerator(this);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x000AA4D3 File Offset: 0x000A8AD3
		IEnumerator<PathFigure> IEnumerable<PathFigure>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x000AA4E0 File Offset: 0x000A8AE0
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<PathFigure>)this).IsReadOnly;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170001FB RID: 507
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

		// Token: 0x06000E95 RID: 3733 RVA: 0x000AA501 File Offset: 0x000A8B01
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x000AA510 File Offset: 0x000A8B10
		bool IList.Contains(object value)
		{
			return this.Contains(value as PathFigure);
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x000AA51E File Offset: 0x000A8B1E
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as PathFigure);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x000AA52C File Offset: 0x000A8B2C
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x000AA53C File Offset: 0x000A8B3C
		void IList.Remove(object value)
		{
			this.Remove(value as PathFigure);
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x000AA54C File Offset: 0x000A8B4C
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

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x000AA4D3 File Offset: 0x000A8AD3
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x000AA634 File Offset: 0x000A8C34
		internal static PathFigureCollection Empty
		{
			get
			{
				if (PathFigureCollection.s_empty == null)
				{
					PathFigureCollection pathFigureCollection = new PathFigureCollection();
					pathFigureCollection.Freeze();
					PathFigureCollection.s_empty = pathFigureCollection;
				}
				return PathFigureCollection.s_empty;
			}
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x000AA652 File Offset: 0x000A8C52
		internal PathFigure Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x000AA660 File Offset: 0x000A8C60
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

		// Token: 0x06000EA1 RID: 3745 RVA: 0x000AA6A8 File Offset: 0x000A8CA8
		private PathFigure Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is PathFigure))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"PathFigure"
				}));
			}
			return (PathFigure)value;
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x000AA70B File Offset: 0x000A8D0B
		private int AddHelper(PathFigure value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x000AA71C File Offset: 0x000A8D1C
		internal int AddWithoutFiringPublicEvents(PathFigure value)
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

		// Token: 0x06000EA4 RID: 3748 RVA: 0x000AA766 File Offset: 0x000A8D66
		protected override Freezable CreateInstanceCore()
		{
			return new PathFigureCollection();
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x000AA770 File Offset: 0x000A8D70
		protected override void CloneCore(Freezable source)
		{
			PathFigureCollection pathFigureCollection = (PathFigureCollection)source;
			base.CloneCore(source);
			int count = pathFigureCollection._collection.Count;
			this._collection = new FrugalStructList<PathFigure>(count);
			for (int i = 0; i < count; i++)
			{
				PathFigure pathFigure = pathFigureCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, pathFigure);
				this._collection.Add(pathFigure);
			}
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x000AA7D8 File Offset: 0x000A8DD8
		protected override void CloneCurrentValueCore(Freezable source)
		{
			PathFigureCollection pathFigureCollection = (PathFigureCollection)source;
			base.CloneCurrentValueCore(source);
			int count = pathFigureCollection._collection.Count;
			this._collection = new FrugalStructList<PathFigure>(count);
			for (int i = 0; i < count; i++)
			{
				PathFigure pathFigure = pathFigureCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, pathFigure);
				this._collection.Add(pathFigure);
			}
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x000AA840 File Offset: 0x000A8E40
		protected override void GetAsFrozenCore(Freezable source)
		{
			PathFigureCollection pathFigureCollection = (PathFigureCollection)source;
			base.GetAsFrozenCore(source);
			int count = pathFigureCollection._collection.Count;
			this._collection = new FrugalStructList<PathFigure>(count);
			for (int i = 0; i < count; i++)
			{
				PathFigure pathFigure = (PathFigure)pathFigureCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, pathFigure);
				this._collection.Add(pathFigure);
			}
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000AA8AC File Offset: 0x000A8EAC
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			PathFigureCollection pathFigureCollection = (PathFigureCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = pathFigureCollection._collection.Count;
			this._collection = new FrugalStructList<PathFigure>(count);
			for (int i = 0; i < count; i++)
			{
				PathFigure pathFigure = (PathFigure)pathFigureCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, pathFigure);
				this._collection.Add(pathFigure);
			}
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x000AA918 File Offset: 0x000A8F18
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

		// Token: 0x06000EAA RID: 3754 RVA: 0x000AA95F File Offset: 0x000A8F5F
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x000AA96F File Offset: 0x000A8F6F
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x000AA97F File Offset: 0x000A8F7F
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x000AA990 File Offset: 0x000A8F90
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			if (this._collection.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this._collection.Count; i++)
			{
				stringBuilder.AppendFormat(provider, "{0:" + format + "}", this._collection[i]);
				if (i != this._collection.Count - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x000AAA14 File Offset: 0x000A9014
		public static PathFigureCollection Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			return Parsers.ParsePathFigureCollection(source, invariantEnglishUS);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x000AAA2E File Offset: 0x000A902E
		public PathFigureCollection()
		{
			this._collection = default(FrugalStructList<PathFigure>);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x000AAA42 File Offset: 0x000A9042
		public PathFigureCollection(int capacity)
		{
			this._collection = new FrugalStructList<PathFigure>(capacity);
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000AAA58 File Offset: 0x000A9058
		public PathFigureCollection(IEnumerable<PathFigure> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<PathFigure> collection2 = collection as ICollection<PathFigure>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<PathFigure>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<PathFigure>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<PathFigure>);
						foreach (PathFigure pathFigure in collection)
						{
							if (pathFigure == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							PathFigure pathFigure2 = pathFigure;
							base.OnFreezablePropertyChanged(null, pathFigure2);
							this._collection.Add(pathFigure2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (PathFigure pathFigure3 in collection)
					{
						if (pathFigure3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, pathFigure3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04000B01 RID: 2817
		private static PathFigureCollection s_empty;

		// Token: 0x04000B02 RID: 2818
		internal FrugalStructList<PathFigure> _collection;

		// Token: 0x04000B03 RID: 2819
		internal uint _version;

		// Token: 0x02000687 RID: 1671
		public struct Enumerator : IEnumerator, IEnumerator<PathFigure>, IDisposable
		{
			// Token: 0x060042D6 RID: 17110 RVA: 0x00169B8F File Offset: 0x0016818F
			internal Enumerator(PathFigureCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x060042D7 RID: 17111 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060042D8 RID: 17112 RVA: 0x00169BB4 File Offset: 0x001681B4
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					PathFigureCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x060042D9 RID: 17113 RVA: 0x00169C45 File Offset: 0x00168245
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

			// Token: 0x17000E8E RID: 3726
			// (get) Token: 0x060042DA RID: 17114 RVA: 0x00169C7C File Offset: 0x0016827C
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000E8F RID: 3727
			// (get) Token: 0x060042DB RID: 17115 RVA: 0x00169C84 File Offset: 0x00168284
			public PathFigure Current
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

			// Token: 0x04002A11 RID: 10769
			private PathFigure _current;

			// Token: 0x04002A12 RID: 10770
			private PathFigureCollection _list;

			// Token: 0x04002A13 RID: 10771
			private uint _version;

			// Token: 0x04002A14 RID: 10772
			private int _index;
		}
	}
}
