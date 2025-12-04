using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media.Media3D.Converters;
using MS.Internal;
using MS.Internal.Media;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001C8 RID: 456
	[ValueSerializer(typeof(Point3DCollectionValueSerializer))]
	[TypeConverter(typeof(Point3DCollectionConverter))]
	public sealed class Point3DCollection : Freezable, IFormattable, IList, ICollection, IEnumerable, IList<Point3D>, ICollection<Point3D>, IEnumerable<Point3D>
	{
		// Token: 0x060015F2 RID: 5618 RVA: 0x000C54D8 File Offset: 0x000C3AD8
		[FriendAccessAllowed]
		internal static object DeserializeFrom(BinaryReader reader)
		{
			uint num = reader.ReadUInt32();
			Point3DCollection point3DCollection = new Point3DCollection((int)num);
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				Point3D value = new Point3D(XamlSerializationHelper.ReadDouble(reader), XamlSerializationHelper.ReadDouble(reader), XamlSerializationHelper.ReadDouble(reader));
				point3DCollection.Add(value);
			}
			return point3DCollection;
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x000C5520 File Offset: 0x000C3B20
		public new Point3DCollection Clone()
		{
			return (Point3DCollection)base.Clone();
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x000C552D File Offset: 0x000C3B2D
		public new Point3DCollection CloneCurrentValue()
		{
			return (Point3DCollection)base.CloneCurrentValue();
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x000C553A File Offset: 0x000C3B3A
		public void Add(Point3D value)
		{
			this.AddHelper(value);
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x000C5544 File Offset: 0x000C3B44
		public void Clear()
		{
			base.WritePreamble();
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000C556B File Offset: 0x000C3B6B
		public bool Contains(Point3D value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x000C557F File Offset: 0x000C3B7F
		public int IndexOf(Point3D value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x000C5593 File Offset: 0x000C3B93
		public void Insert(int index, Point3D value)
		{
			base.WritePreamble();
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x000C55BC File Offset: 0x000C3BBC
		public bool Remove(Point3D value)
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

		// Token: 0x060015FB RID: 5627 RVA: 0x000C55FE File Offset: 0x000C3BFE
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x000C560D File Offset: 0x000C3C0D
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x1700038E RID: 910
		public Point3D this[int index]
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

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x000C566C File Offset: 0x000C3C6C
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x000C5680 File Offset: 0x000C3C80
		public void CopyTo(Point3D[] array, int index)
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

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Point3D>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x000C56CF File Offset: 0x000C3CCF
		public Point3DCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new Point3DCollection.Enumerator(this);
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x000C56DD File Offset: 0x000C3CDD
		IEnumerator<Point3D> IEnumerable<Point3D>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x000C56EA File Offset: 0x000C3CEA
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Point3D>)this).IsReadOnly;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000393 RID: 915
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

		// Token: 0x06001608 RID: 5640 RVA: 0x000C5710 File Offset: 0x000C3D10
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x000C571F File Offset: 0x000C3D1F
		bool IList.Contains(object value)
		{
			return value is Point3D && this.Contains((Point3D)value);
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x000C5737 File Offset: 0x000C3D37
		int IList.IndexOf(object value)
		{
			if (value is Point3D)
			{
				return this.IndexOf((Point3D)value);
			}
			return -1;
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x000C574F File Offset: 0x000C3D4F
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x000C575F File Offset: 0x000C3D5F
		void IList.Remove(object value)
		{
			if (value is Point3D)
			{
				this.Remove((Point3D)value);
			}
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x000C5778 File Offset: 0x000C3D78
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

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x000C56DD File Offset: 0x000C3CDD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x000C5844 File Offset: 0x000C3E44
		internal static Point3DCollection Empty
		{
			get
			{
				if (Point3DCollection.s_empty == null)
				{
					Point3DCollection point3DCollection = new Point3DCollection();
					point3DCollection.Freeze();
					Point3DCollection.s_empty = point3DCollection;
				}
				return Point3DCollection.s_empty;
			}
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x000C5862 File Offset: 0x000C3E62
		internal Point3D Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x000C5870 File Offset: 0x000C3E70
		private Point3D Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Point3D))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Point3D"
				}));
			}
			return (Point3D)value;
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x000C58D3 File Offset: 0x000C3ED3
		private int AddHelper(Point3D value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x000C58E2 File Offset: 0x000C3EE2
		internal int AddWithoutFiringPublicEvents(Point3D value)
		{
			base.WritePreamble();
			int result = this._collection.Add(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x000C5904 File Offset: 0x000C3F04
		protected override Freezable CreateInstanceCore()
		{
			return new Point3DCollection();
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x000C590C File Offset: 0x000C3F0C
		protected override void CloneCore(Freezable source)
		{
			Point3DCollection point3DCollection = (Point3DCollection)source;
			base.CloneCore(source);
			int count = point3DCollection._collection.Count;
			this._collection = new FrugalStructList<Point3D>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(point3DCollection._collection[i]);
			}
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x000C5964 File Offset: 0x000C3F64
		protected override void CloneCurrentValueCore(Freezable source)
		{
			Point3DCollection point3DCollection = (Point3DCollection)source;
			base.CloneCurrentValueCore(source);
			int count = point3DCollection._collection.Count;
			this._collection = new FrugalStructList<Point3D>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(point3DCollection._collection[i]);
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x000C59BC File Offset: 0x000C3FBC
		protected override void GetAsFrozenCore(Freezable source)
		{
			Point3DCollection point3DCollection = (Point3DCollection)source;
			base.GetAsFrozenCore(source);
			int count = point3DCollection._collection.Count;
			this._collection = new FrugalStructList<Point3D>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(point3DCollection._collection[i]);
			}
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x000C5A14 File Offset: 0x000C4014
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			Point3DCollection point3DCollection = (Point3DCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = point3DCollection._collection.Count;
			this._collection = new FrugalStructList<Point3D>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(point3DCollection._collection[i]);
			}
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x000C5A6B File Offset: 0x000C406B
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x000C5A7B File Offset: 0x000C407B
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x000C5A8B File Offset: 0x000C408B
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x000C5A9C File Offset: 0x000C409C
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

		// Token: 0x0600161F RID: 5663 RVA: 0x000C5B24 File Offset: 0x000C4124
		public static Point3DCollection Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			Point3DCollection point3DCollection = new Point3DCollection();
			while (tokenizerHelper.NextToken())
			{
				Point3D value = new Point3D(Convert.ToDouble(tokenizerHelper.GetCurrentToken(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
				point3DCollection.Add(value);
			}
			return point3DCollection;
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x000C5B82 File Offset: 0x000C4182
		public Point3DCollection()
		{
			this._collection = default(FrugalStructList<Point3D>);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x000C5B96 File Offset: 0x000C4196
		public Point3DCollection(int capacity)
		{
			this._collection = new FrugalStructList<Point3D>(capacity);
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x000C5BAC File Offset: 0x000C41AC
		public Point3DCollection(IEnumerable<Point3D> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				ICollection<Point3D> collection2 = collection as ICollection<Point3D>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Point3D>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Point3D>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Point3D>);
						foreach (Point3D value in collection)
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

		// Token: 0x04000E35 RID: 3637
		private static Point3DCollection s_empty;

		// Token: 0x04000E36 RID: 3638
		internal FrugalStructList<Point3D> _collection;

		// Token: 0x04000E37 RID: 3639
		internal uint _version;

		// Token: 0x02000721 RID: 1825
		public struct Enumerator : IEnumerator, IEnumerator<Point3D>, IDisposable
		{
			// Token: 0x060046CE RID: 18126 RVA: 0x001743AF File Offset: 0x001729AF
			internal Enumerator(Point3DCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = default(Point3D);
			}

			// Token: 0x060046CF RID: 18127 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060046D0 RID: 18128 RVA: 0x001743D8 File Offset: 0x001729D8
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					Point3DCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x060046D1 RID: 18129 RVA: 0x00174469 File Offset: 0x00172A69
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

			// Token: 0x17000F27 RID: 3879
			// (get) Token: 0x060046D2 RID: 18130 RVA: 0x001744A0 File Offset: 0x00172AA0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000F28 RID: 3880
			// (get) Token: 0x060046D3 RID: 18131 RVA: 0x001744AD File Offset: 0x00172AAD
			public Point3D Current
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

			// Token: 0x04002C65 RID: 11365
			private Point3D _current;

			// Token: 0x04002C66 RID: 11366
			private Point3DCollection _list;

			// Token: 0x04002C67 RID: 11367
			private uint _version;

			// Token: 0x04002C68 RID: 11368
			private int _index;
		}
	}
}
