using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media.Converters;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x020003F9 RID: 1017
	[TypeConverter(typeof(DoubleCollectionConverter))]
	[ValueSerializer(typeof(DoubleCollectionValueSerializer))]
	public sealed class DoubleCollection : Freezable, IFormattable, IList, ICollection, IEnumerable, IList<double>, ICollection<double>, IEnumerable<double>
	{
		// Token: 0x06002A80 RID: 10880 RVA: 0x001183B8 File Offset: 0x001169B8
		public new DoubleCollection Clone()
		{
			return (DoubleCollection)base.Clone();
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x001183C5 File Offset: 0x001169C5
		public new DoubleCollection CloneCurrentValue()
		{
			return (DoubleCollection)base.CloneCurrentValue();
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x001183D2 File Offset: 0x001169D2
		public void Add(double value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x001183DC File Offset: 0x001169DC
		public void Clear()
		{
			base.WritePreamble();
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x00118403 File Offset: 0x00116A03
		public bool Contains(double value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x00118417 File Offset: 0x00116A17
		public int IndexOf(double value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x0011842B File Offset: 0x00116A2B
		public void Insert(int index, double value)
		{
			base.WritePreamble();
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x00118454 File Offset: 0x00116A54
		public bool Remove(double value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x00118496 File Offset: 0x00116A96
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x001184A5 File Offset: 0x00116AA5
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000836 RID: 2102
		public double this[int index]
		{
			get
			{
				base.ReadPreamble();
				return this._collection[index];
			}
			set
			{
				base.WritePreamble();
				this._collection[index] = value;
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06002A8C RID: 10892 RVA: 0x00118504 File Offset: 0x00116B04
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x00118518 File Offset: 0x00116B18
		public void CopyTo(double[] array, int index)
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

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<double>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x00118567 File Offset: 0x00116B67
		public DoubleCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new DoubleCollection.Enumerator(this);
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x00118575 File Offset: 0x00116B75
		IEnumerator<double> IEnumerable<double>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x00118582 File Offset: 0x00116B82
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<double>)this).IsReadOnly;
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06002A92 RID: 10898 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x1700083B RID: 2107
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

		// Token: 0x06002A95 RID: 10901 RVA: 0x001185A8 File Offset: 0x00116BA8
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x001185B7 File Offset: 0x00116BB7
		bool IList.Contains(object value)
		{
			return value is double && this.Contains((double)value);
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x001185CF File Offset: 0x00116BCF
		int IList.IndexOf(object value)
		{
			if (value is double)
			{
				return this.IndexOf((double)value);
			}
			return -1;
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x001185E7 File Offset: 0x00116BE7
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x001185F7 File Offset: 0x00116BF7
		void IList.Remove(object value)
		{
			if (value is double)
			{
				this.Remove((double)value);
			}
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x00118610 File Offset: 0x00116C10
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

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x00118575 File Offset: 0x00116B75
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06002A9E RID: 10910 RVA: 0x001186DC File Offset: 0x00116CDC
		internal static DoubleCollection Empty
		{
			get
			{
				if (DoubleCollection.s_empty == null)
				{
					DoubleCollection doubleCollection = new DoubleCollection();
					doubleCollection.Freeze();
					DoubleCollection.s_empty = doubleCollection;
				}
				return DoubleCollection.s_empty;
			}
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x001186FA File Offset: 0x00116CFA
		internal double Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x00118708 File Offset: 0x00116D08
		private double Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is double))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"double"
				}));
			}
			return (double)value;
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x0011876B File Offset: 0x00116D6B
		private int AddHelper(double value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x0011877A File Offset: 0x00116D7A
		internal int AddWithoutFiringPublicEvents(double value)
		{
			base.WritePreamble();
			int result = this._collection.Add(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x0011879C File Offset: 0x00116D9C
		protected override Freezable CreateInstanceCore()
		{
			return new DoubleCollection();
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x001187A4 File Offset: 0x00116DA4
		protected override void CloneCore(Freezable source)
		{
			DoubleCollection doubleCollection = (DoubleCollection)source;
			base.CloneCore(source);
			int count = doubleCollection._collection.Count;
			this._collection = new FrugalStructList<double>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(doubleCollection._collection[i]);
			}
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x001187FC File Offset: 0x00116DFC
		protected override void CloneCurrentValueCore(Freezable source)
		{
			DoubleCollection doubleCollection = (DoubleCollection)source;
			base.CloneCurrentValueCore(source);
			int count = doubleCollection._collection.Count;
			this._collection = new FrugalStructList<double>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(doubleCollection._collection[i]);
			}
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x00118854 File Offset: 0x00116E54
		protected override void GetAsFrozenCore(Freezable source)
		{
			DoubleCollection doubleCollection = (DoubleCollection)source;
			base.GetAsFrozenCore(source);
			int count = doubleCollection._collection.Count;
			this._collection = new FrugalStructList<double>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(doubleCollection._collection[i]);
			}
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x001188AC File Offset: 0x00116EAC
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			DoubleCollection doubleCollection = (DoubleCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = doubleCollection._collection.Count;
			this._collection = new FrugalStructList<double>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(doubleCollection._collection[i]);
			}
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x00118903 File Offset: 0x00116F03
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x00118913 File Offset: 0x00116F13
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x00118923 File Offset: 0x00116F23
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x00118934 File Offset: 0x00116F34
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

		// Token: 0x06002AAC RID: 10924 RVA: 0x001189BC File Offset: 0x00116FBC
		public static DoubleCollection Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			DoubleCollection doubleCollection = new DoubleCollection();
			while (tokenizerHelper.NextToken())
			{
				double value = Convert.ToDouble(tokenizerHelper.GetCurrentToken(), invariantEnglishUS);
				doubleCollection.Add(value);
			}
			return doubleCollection;
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x001189FC File Offset: 0x00116FFC
		public DoubleCollection()
		{
			this._collection = default(FrugalStructList<double>);
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x00118A10 File Offset: 0x00117010
		public DoubleCollection(int capacity)
		{
			this._collection = new FrugalStructList<double>(capacity);
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x00118A24 File Offset: 0x00117024
		public DoubleCollection(IEnumerable<double> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				ICollection<double> collection2 = collection as ICollection<double>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<double>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<double>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<double>);
						foreach (double value in collection)
						{
							this._collection.Add(value);
						}
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04001D82 RID: 7554
		private static DoubleCollection s_empty;

		// Token: 0x04001D83 RID: 7555
		internal FrugalStructList<double> _collection;

		// Token: 0x04001D84 RID: 7556
		internal uint _version;

		// Token: 0x020006EA RID: 1770
		public struct Enumerator : IEnumerator, IEnumerator<double>, IDisposable
		{
			// Token: 0x0600447A RID: 17530 RVA: 0x0016DAB0 File Offset: 0x0016C0B0
			internal Enumerator(DoubleCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = 0.0;
			}

			// Token: 0x0600447B RID: 17531 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600447C RID: 17532 RVA: 0x0016DADC File Offset: 0x0016C0DC
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					DoubleCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x0600447D RID: 17533 RVA: 0x0016DB6D File Offset: 0x0016C16D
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

			// Token: 0x17000ECA RID: 3786
			// (get) Token: 0x0600447E RID: 17534 RVA: 0x0016DBA4 File Offset: 0x0016C1A4
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000ECB RID: 3787
			// (get) Token: 0x0600447F RID: 17535 RVA: 0x0016DBB1 File Offset: 0x0016C1B1
			public double Current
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

			// Token: 0x04002B9D RID: 11165
			private double _current;

			// Token: 0x04002B9E RID: 11166
			private DoubleCollection _list;

			// Token: 0x04002B9F RID: 11167
			private uint _version;

			// Token: 0x04002BA0 RID: 11168
			private int _index;
		}
	}
}
