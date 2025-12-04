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
	// Token: 0x020001E9 RID: 489
	[TypeConverter(typeof(Vector3DCollectionConverter))]
	[ValueSerializer(typeof(Vector3DCollectionValueSerializer))]
	public sealed class Vector3DCollection : Freezable, IFormattable, IList, ICollection, IEnumerable, IList<Vector3D>, ICollection<Vector3D>, IEnumerable<Vector3D>
	{
		// Token: 0x060017C8 RID: 6088 RVA: 0x000CA624 File Offset: 0x000C8C24
		[FriendAccessAllowed]
		internal static object DeserializeFrom(BinaryReader reader)
		{
			uint num = reader.ReadUInt32();
			Vector3DCollection vector3DCollection = new Vector3DCollection((int)num);
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				Vector3D value = new Vector3D(XamlSerializationHelper.ReadDouble(reader), XamlSerializationHelper.ReadDouble(reader), XamlSerializationHelper.ReadDouble(reader));
				vector3DCollection.Add(value);
			}
			return vector3DCollection;
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x000CA66C File Offset: 0x000C8C6C
		public new Vector3DCollection Clone()
		{
			return (Vector3DCollection)base.Clone();
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x000CA679 File Offset: 0x000C8C79
		public new Vector3DCollection CloneCurrentValue()
		{
			return (Vector3DCollection)base.CloneCurrentValue();
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x000CA686 File Offset: 0x000C8C86
		public void Add(Vector3D value)
		{
			this.AddHelper(value);
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x000CA690 File Offset: 0x000C8C90
		public void Clear()
		{
			base.WritePreamble();
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x000CA6B7 File Offset: 0x000C8CB7
		public bool Contains(Vector3D value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x000CA6CB File Offset: 0x000C8CCB
		public int IndexOf(Vector3D value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x000CA6DF File Offset: 0x000C8CDF
		public void Insert(int index, Vector3D value)
		{
			base.WritePreamble();
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x000CA708 File Offset: 0x000C8D08
		public bool Remove(Vector3D value)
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

		// Token: 0x060017D1 RID: 6097 RVA: 0x000CA74A File Offset: 0x000C8D4A
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x000CA759 File Offset: 0x000C8D59
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x170003D5 RID: 981
		public Vector3D this[int index]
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

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x000CA7B8 File Offset: 0x000C8DB8
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000CA7CC File Offset: 0x000C8DCC
		public void CopyTo(Vector3D[] array, int index)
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

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Vector3D>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x000CA81B File Offset: 0x000C8E1B
		public Vector3DCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new Vector3DCollection.Enumerator(this);
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x000CA829 File Offset: 0x000C8E29
		IEnumerator<Vector3D> IEnumerable<Vector3D>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x000CA836 File Offset: 0x000C8E36
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Vector3D>)this).IsReadOnly;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060017DB RID: 6107 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170003DA RID: 986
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

		// Token: 0x060017DE RID: 6110 RVA: 0x000CA85C File Offset: 0x000C8E5C
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000CA86B File Offset: 0x000C8E6B
		bool IList.Contains(object value)
		{
			return value is Vector3D && this.Contains((Vector3D)value);
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x000CA883 File Offset: 0x000C8E83
		int IList.IndexOf(object value)
		{
			if (value is Vector3D)
			{
				return this.IndexOf((Vector3D)value);
			}
			return -1;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x000CA89B File Offset: 0x000C8E9B
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x000CA8AB File Offset: 0x000C8EAB
		void IList.Remove(object value)
		{
			if (value is Vector3D)
			{
				this.Remove((Vector3D)value);
			}
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x000CA8C4 File Offset: 0x000C8EC4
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

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x060017E5 RID: 6117 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x000CA829 File Offset: 0x000C8E29
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060017E7 RID: 6119 RVA: 0x000CA990 File Offset: 0x000C8F90
		internal static Vector3DCollection Empty
		{
			get
			{
				if (Vector3DCollection.s_empty == null)
				{
					Vector3DCollection vector3DCollection = new Vector3DCollection();
					vector3DCollection.Freeze();
					Vector3DCollection.s_empty = vector3DCollection;
				}
				return Vector3DCollection.s_empty;
			}
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x000CA9AE File Offset: 0x000C8FAE
		internal Vector3D Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x000CA9BC File Offset: 0x000C8FBC
		private Vector3D Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Vector3D))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Vector3D"
				}));
			}
			return (Vector3D)value;
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x000CAA1F File Offset: 0x000C901F
		private int AddHelper(Vector3D value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x000CAA2E File Offset: 0x000C902E
		internal int AddWithoutFiringPublicEvents(Vector3D value)
		{
			base.WritePreamble();
			int result = this._collection.Add(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x000CAA50 File Offset: 0x000C9050
		protected override Freezable CreateInstanceCore()
		{
			return new Vector3DCollection();
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x000CAA58 File Offset: 0x000C9058
		protected override void CloneCore(Freezable source)
		{
			Vector3DCollection vector3DCollection = (Vector3DCollection)source;
			base.CloneCore(source);
			int count = vector3DCollection._collection.Count;
			this._collection = new FrugalStructList<Vector3D>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(vector3DCollection._collection[i]);
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x000CAAB0 File Offset: 0x000C90B0
		protected override void CloneCurrentValueCore(Freezable source)
		{
			Vector3DCollection vector3DCollection = (Vector3DCollection)source;
			base.CloneCurrentValueCore(source);
			int count = vector3DCollection._collection.Count;
			this._collection = new FrugalStructList<Vector3D>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(vector3DCollection._collection[i]);
			}
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x000CAB08 File Offset: 0x000C9108
		protected override void GetAsFrozenCore(Freezable source)
		{
			Vector3DCollection vector3DCollection = (Vector3DCollection)source;
			base.GetAsFrozenCore(source);
			int count = vector3DCollection._collection.Count;
			this._collection = new FrugalStructList<Vector3D>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(vector3DCollection._collection[i]);
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x000CAB60 File Offset: 0x000C9160
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			Vector3DCollection vector3DCollection = (Vector3DCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = vector3DCollection._collection.Count;
			this._collection = new FrugalStructList<Vector3D>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(vector3DCollection._collection[i]);
			}
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x000CABB7 File Offset: 0x000C91B7
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x000CABC7 File Offset: 0x000C91C7
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x000CABD7 File Offset: 0x000C91D7
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x000CABE8 File Offset: 0x000C91E8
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

		// Token: 0x060017F5 RID: 6133 RVA: 0x000CAC70 File Offset: 0x000C9270
		public static Vector3DCollection Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			Vector3DCollection vector3DCollection = new Vector3DCollection();
			while (tokenizerHelper.NextToken())
			{
				Vector3D value = new Vector3D(Convert.ToDouble(tokenizerHelper.GetCurrentToken(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
				vector3DCollection.Add(value);
			}
			return vector3DCollection;
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x000CACCE File Offset: 0x000C92CE
		public Vector3DCollection()
		{
			this._collection = default(FrugalStructList<Vector3D>);
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x000CACE2 File Offset: 0x000C92E2
		public Vector3DCollection(int capacity)
		{
			this._collection = new FrugalStructList<Vector3D>(capacity);
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x000CACF8 File Offset: 0x000C92F8
		public Vector3DCollection(IEnumerable<Vector3D> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				ICollection<Vector3D> collection2 = collection as ICollection<Vector3D>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Vector3D>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Vector3D>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Vector3D>);
						foreach (Vector3D value in collection)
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

		// Token: 0x04000EBF RID: 3775
		private static Vector3DCollection s_empty;

		// Token: 0x04000EC0 RID: 3776
		internal FrugalStructList<Vector3D> _collection;

		// Token: 0x04000EC1 RID: 3777
		internal uint _version;

		// Token: 0x02000736 RID: 1846
		public struct Enumerator : IEnumerator, IEnumerator<Vector3D>, IDisposable
		{
			// Token: 0x060047DF RID: 18399 RVA: 0x00177551 File Offset: 0x00175B51
			internal Enumerator(Vector3DCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = default(Vector3D);
			}

			// Token: 0x060047E0 RID: 18400 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060047E1 RID: 18401 RVA: 0x0017757C File Offset: 0x00175B7C
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					Vector3DCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x060047E2 RID: 18402 RVA: 0x0017760D File Offset: 0x00175C0D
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

			// Token: 0x17000F60 RID: 3936
			// (get) Token: 0x060047E3 RID: 18403 RVA: 0x00177644 File Offset: 0x00175C44
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000F61 RID: 3937
			// (get) Token: 0x060047E4 RID: 18404 RVA: 0x00177651 File Offset: 0x00175C51
			public Vector3D Current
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

			// Token: 0x04002D12 RID: 11538
			private Vector3D _current;

			// Token: 0x04002D13 RID: 11539
			private Vector3DCollection _list;

			// Token: 0x04002D14 RID: 11540
			private uint _version;

			// Token: 0x04002D15 RID: 11541
			private int _index;
		}
	}
}
