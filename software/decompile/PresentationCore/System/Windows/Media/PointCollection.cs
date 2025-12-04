using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media.Converters;
using MS.Internal;
using MS.Internal.Media;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x020001C9 RID: 457
	[TypeConverter(typeof(PointCollectionConverter))]
	[ValueSerializer(typeof(PointCollectionValueSerializer))]
	public sealed class PointCollection : Freezable, IFormattable, IList, ICollection, IEnumerable, IList<Point>, ICollection<Point>, IEnumerable<Point>
	{
		// Token: 0x06001623 RID: 5667 RVA: 0x000C5C58 File Offset: 0x000C4258
		[FriendAccessAllowed]
		internal static object DeserializeFrom(BinaryReader reader)
		{
			uint num = reader.ReadUInt32();
			PointCollection pointCollection = new PointCollection((int)num);
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				Point value = new Point(XamlSerializationHelper.ReadDouble(reader), XamlSerializationHelper.ReadDouble(reader));
				pointCollection.Add(value);
			}
			return pointCollection;
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x000C5C9A File Offset: 0x000C429A
		public new PointCollection Clone()
		{
			return (PointCollection)base.Clone();
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x000C5CA7 File Offset: 0x000C42A7
		public new PointCollection CloneCurrentValue()
		{
			return (PointCollection)base.CloneCurrentValue();
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x000C5CB4 File Offset: 0x000C42B4
		public void Add(Point value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x000C5CBE File Offset: 0x000C42BE
		public void Clear()
		{
			base.WritePreamble();
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x000C5CE5 File Offset: 0x000C42E5
		public bool Contains(Point value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x000C5CF9 File Offset: 0x000C42F9
		public int IndexOf(Point value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x000C5D0D File Offset: 0x000C430D
		public void Insert(int index, Point value)
		{
			base.WritePreamble();
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x000C5D38 File Offset: 0x000C4338
		public bool Remove(Point value)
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

		// Token: 0x0600162C RID: 5676 RVA: 0x000C5D7A File Offset: 0x000C437A
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x000C5D89 File Offset: 0x000C4389
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000397 RID: 919
		public Point this[int index]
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

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001630 RID: 5680 RVA: 0x000C5DE8 File Offset: 0x000C43E8
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x000C5DFC File Offset: 0x000C43FC
		public void CopyTo(Point[] array, int index)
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

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001632 RID: 5682 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Point>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x000C5E4B File Offset: 0x000C444B
		public PointCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new PointCollection.Enumerator(this);
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x000C5E59 File Offset: 0x000C4459
		IEnumerator<Point> IEnumerable<Point>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x000C5E66 File Offset: 0x000C4466
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Point>)this).IsReadOnly;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x1700039C RID: 924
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

		// Token: 0x06001639 RID: 5689 RVA: 0x000C5E8C File Offset: 0x000C448C
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x000C5E9B File Offset: 0x000C449B
		bool IList.Contains(object value)
		{
			return value is Point && this.Contains((Point)value);
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x000C5EB3 File Offset: 0x000C44B3
		int IList.IndexOf(object value)
		{
			if (value is Point)
			{
				return this.IndexOf((Point)value);
			}
			return -1;
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x000C5ECB File Offset: 0x000C44CB
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x000C5EDB File Offset: 0x000C44DB
		void IList.Remove(object value)
		{
			if (value is Point)
			{
				this.Remove((Point)value);
			}
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x000C5EF4 File Offset: 0x000C44F4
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

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600163F RID: 5695 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001640 RID: 5696 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000C5E59 File Offset: 0x000C4459
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x000C5FC0 File Offset: 0x000C45C0
		internal static PointCollection Empty
		{
			get
			{
				if (PointCollection.s_empty == null)
				{
					PointCollection pointCollection = new PointCollection();
					pointCollection.Freeze();
					PointCollection.s_empty = pointCollection;
				}
				return PointCollection.s_empty;
			}
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000C5FDE File Offset: 0x000C45DE
		internal Point Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x000C5FEC File Offset: 0x000C45EC
		private Point Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Point))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Point"
				}));
			}
			return (Point)value;
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x000C604F File Offset: 0x000C464F
		private int AddHelper(Point value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x000C605E File Offset: 0x000C465E
		internal int AddWithoutFiringPublicEvents(Point value)
		{
			base.WritePreamble();
			int result = this._collection.Add(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x000C6080 File Offset: 0x000C4680
		protected override Freezable CreateInstanceCore()
		{
			return new PointCollection();
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000C6088 File Offset: 0x000C4688
		protected override void CloneCore(Freezable source)
		{
			PointCollection pointCollection = (PointCollection)source;
			base.CloneCore(source);
			int count = pointCollection._collection.Count;
			this._collection = new FrugalStructList<Point>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(pointCollection._collection[i]);
			}
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x000C60E0 File Offset: 0x000C46E0
		protected override void CloneCurrentValueCore(Freezable source)
		{
			PointCollection pointCollection = (PointCollection)source;
			base.CloneCurrentValueCore(source);
			int count = pointCollection._collection.Count;
			this._collection = new FrugalStructList<Point>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(pointCollection._collection[i]);
			}
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000C6138 File Offset: 0x000C4738
		protected override void GetAsFrozenCore(Freezable source)
		{
			PointCollection pointCollection = (PointCollection)source;
			base.GetAsFrozenCore(source);
			int count = pointCollection._collection.Count;
			this._collection = new FrugalStructList<Point>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(pointCollection._collection[i]);
			}
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x000C6190 File Offset: 0x000C4790
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			PointCollection pointCollection = (PointCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = pointCollection._collection.Count;
			this._collection = new FrugalStructList<Point>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(pointCollection._collection[i]);
			}
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000C61E7 File Offset: 0x000C47E7
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x000C61F7 File Offset: 0x000C47F7
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x000C6207 File Offset: 0x000C4807
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x000C6218 File Offset: 0x000C4818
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

		// Token: 0x06001650 RID: 5712 RVA: 0x000C62A0 File Offset: 0x000C48A0
		public static PointCollection Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			PointCollection pointCollection = new PointCollection();
			while (tokenizerHelper.NextToken())
			{
				Point value = new Point(Convert.ToDouble(tokenizerHelper.GetCurrentToken(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
				pointCollection.Add(value);
			}
			return pointCollection;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x000C62F2 File Offset: 0x000C48F2
		public PointCollection()
		{
			this._collection = default(FrugalStructList<Point>);
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x000C6306 File Offset: 0x000C4906
		public PointCollection(int capacity)
		{
			this._collection = new FrugalStructList<Point>(capacity);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x000C631C File Offset: 0x000C491C
		public PointCollection(IEnumerable<Point> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				ICollection<Point> collection2 = collection as ICollection<Point>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Point>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Point>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Point>);
						foreach (Point value in collection)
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

		// Token: 0x04000E38 RID: 3640
		private static PointCollection s_empty;

		// Token: 0x04000E39 RID: 3641
		internal FrugalStructList<Point> _collection;

		// Token: 0x04000E3A RID: 3642
		internal uint _version;

		// Token: 0x02000699 RID: 1689
		public struct Enumerator : IEnumerator, IEnumerator<Point>, IDisposable
		{
			// Token: 0x0600432B RID: 17195 RVA: 0x0016A7D1 File Offset: 0x00168DD1
			internal Enumerator(PointCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = default(Point);
			}

			// Token: 0x0600432C RID: 17196 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600432D RID: 17197 RVA: 0x0016A7FC File Offset: 0x00168DFC
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					PointCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x0600432E RID: 17198 RVA: 0x0016A88D File Offset: 0x00168E8D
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

			// Token: 0x17000E9B RID: 3739
			// (get) Token: 0x0600432F RID: 17199 RVA: 0x0016A8C4 File Offset: 0x00168EC4
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000E9C RID: 3740
			// (get) Token: 0x06004330 RID: 17200 RVA: 0x0016A8D1 File Offset: 0x00168ED1
			public Point Current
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

			// Token: 0x04002A74 RID: 10868
			private Point _current;

			// Token: 0x04002A75 RID: 10869
			private PointCollection _list;

			// Token: 0x04002A76 RID: 10870
			private uint _version;

			// Token: 0x04002A77 RID: 10871
			private int _index;
		}
	}
}
