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
	// Token: 0x020006F6 RID: 1782
	[ValueSerializer(typeof(VectorCollectionValueSerializer))]
	[TypeConverter(typeof(VectorCollectionConverter))]
	public sealed class VectorCollection : Freezable, IFormattable, IList, ICollection, IEnumerable, IList<Vector>, ICollection<Vector>, IEnumerable<Vector>
	{
		// Token: 0x060044B0 RID: 17584 RVA: 0x0016E47C File Offset: 0x0016CA7C
		public new VectorCollection Clone()
		{
			return (VectorCollection)base.Clone();
		}

		// Token: 0x060044B1 RID: 17585 RVA: 0x0016E489 File Offset: 0x0016CA89
		public new VectorCollection CloneCurrentValue()
		{
			return (VectorCollection)base.CloneCurrentValue();
		}

		// Token: 0x060044B2 RID: 17586 RVA: 0x0016E496 File Offset: 0x0016CA96
		public void Add(Vector value)
		{
			this.AddHelper(value);
		}

		// Token: 0x060044B3 RID: 17587 RVA: 0x0016E4A0 File Offset: 0x0016CAA0
		public void Clear()
		{
			base.WritePreamble();
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060044B4 RID: 17588 RVA: 0x0016E4C7 File Offset: 0x0016CAC7
		public bool Contains(Vector value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x060044B5 RID: 17589 RVA: 0x0016E4DB File Offset: 0x0016CADB
		public int IndexOf(Vector value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x060044B6 RID: 17590 RVA: 0x0016E4EF File Offset: 0x0016CAEF
		public void Insert(int index, Vector value)
		{
			base.WritePreamble();
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060044B7 RID: 17591 RVA: 0x0016E518 File Offset: 0x0016CB18
		public bool Remove(Vector value)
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

		// Token: 0x060044B8 RID: 17592 RVA: 0x0016E55A File Offset: 0x0016CB5A
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x060044B9 RID: 17593 RVA: 0x0016E569 File Offset: 0x0016CB69
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000ED2 RID: 3794
		public Vector this[int index]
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

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x060044BC RID: 17596 RVA: 0x0016E5C8 File Offset: 0x0016CBC8
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x060044BD RID: 17597 RVA: 0x0016E5DC File Offset: 0x0016CBDC
		public void CopyTo(Vector[] array, int index)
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

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x060044BE RID: 17598 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Vector>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x060044BF RID: 17599 RVA: 0x0016E62B File Offset: 0x0016CC2B
		public VectorCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new VectorCollection.Enumerator(this);
		}

		// Token: 0x060044C0 RID: 17600 RVA: 0x0016E639 File Offset: 0x0016CC39
		IEnumerator<Vector> IEnumerable<Vector>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x060044C1 RID: 17601 RVA: 0x0016E646 File Offset: 0x0016CC46
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Vector>)this).IsReadOnly;
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x060044C2 RID: 17602 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000ED7 RID: 3799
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

		// Token: 0x060044C5 RID: 17605 RVA: 0x0016E66C File Offset: 0x0016CC6C
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x060044C6 RID: 17606 RVA: 0x0016E67B File Offset: 0x0016CC7B
		bool IList.Contains(object value)
		{
			return value is Vector && this.Contains((Vector)value);
		}

		// Token: 0x060044C7 RID: 17607 RVA: 0x0016E693 File Offset: 0x0016CC93
		int IList.IndexOf(object value)
		{
			if (value is Vector)
			{
				return this.IndexOf((Vector)value);
			}
			return -1;
		}

		// Token: 0x060044C8 RID: 17608 RVA: 0x0016E6AB File Offset: 0x0016CCAB
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x0016E6BB File Offset: 0x0016CCBB
		void IList.Remove(object value)
		{
			if (value is Vector)
			{
				this.Remove((Vector)value);
			}
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x0016E6D4 File Offset: 0x0016CCD4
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

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x060044CB RID: 17611 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x060044CC RID: 17612 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x060044CD RID: 17613 RVA: 0x0016E639 File Offset: 0x0016CC39
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x060044CE RID: 17614 RVA: 0x0016E7A0 File Offset: 0x0016CDA0
		internal static VectorCollection Empty
		{
			get
			{
				if (VectorCollection.s_empty == null)
				{
					VectorCollection vectorCollection = new VectorCollection();
					vectorCollection.Freeze();
					VectorCollection.s_empty = vectorCollection;
				}
				return VectorCollection.s_empty;
			}
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x0016E7BE File Offset: 0x0016CDBE
		internal Vector Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x060044D0 RID: 17616 RVA: 0x0016E7CC File Offset: 0x0016CDCC
		private Vector Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Vector))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Vector"
				}));
			}
			return (Vector)value;
		}

		// Token: 0x060044D1 RID: 17617 RVA: 0x0016E82F File Offset: 0x0016CE2F
		private int AddHelper(Vector value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x0016E83E File Offset: 0x0016CE3E
		internal int AddWithoutFiringPublicEvents(Vector value)
		{
			base.WritePreamble();
			int result = this._collection.Add(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x060044D3 RID: 17619 RVA: 0x0016E860 File Offset: 0x0016CE60
		protected override Freezable CreateInstanceCore()
		{
			return new VectorCollection();
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x0016E868 File Offset: 0x0016CE68
		protected override void CloneCore(Freezable source)
		{
			VectorCollection vectorCollection = (VectorCollection)source;
			base.CloneCore(source);
			int count = vectorCollection._collection.Count;
			this._collection = new FrugalStructList<Vector>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(vectorCollection._collection[i]);
			}
		}

		// Token: 0x060044D5 RID: 17621 RVA: 0x0016E8C0 File Offset: 0x0016CEC0
		protected override void CloneCurrentValueCore(Freezable source)
		{
			VectorCollection vectorCollection = (VectorCollection)source;
			base.CloneCurrentValueCore(source);
			int count = vectorCollection._collection.Count;
			this._collection = new FrugalStructList<Vector>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(vectorCollection._collection[i]);
			}
		}

		// Token: 0x060044D6 RID: 17622 RVA: 0x0016E918 File Offset: 0x0016CF18
		protected override void GetAsFrozenCore(Freezable source)
		{
			VectorCollection vectorCollection = (VectorCollection)source;
			base.GetAsFrozenCore(source);
			int count = vectorCollection._collection.Count;
			this._collection = new FrugalStructList<Vector>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(vectorCollection._collection[i]);
			}
		}

		// Token: 0x060044D7 RID: 17623 RVA: 0x0016E970 File Offset: 0x0016CF70
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			VectorCollection vectorCollection = (VectorCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = vectorCollection._collection.Count;
			this._collection = new FrugalStructList<Vector>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(vectorCollection._collection[i]);
			}
		}

		// Token: 0x060044D8 RID: 17624 RVA: 0x0016E9C7 File Offset: 0x0016CFC7
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x060044D9 RID: 17625 RVA: 0x0016E9D7 File Offset: 0x0016CFD7
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060044DA RID: 17626 RVA: 0x0016E9E7 File Offset: 0x0016CFE7
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060044DB RID: 17627 RVA: 0x0016E9F8 File Offset: 0x0016CFF8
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

		// Token: 0x060044DC RID: 17628 RVA: 0x0016EA80 File Offset: 0x0016D080
		public static VectorCollection Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			VectorCollection vectorCollection = new VectorCollection();
			while (tokenizerHelper.NextToken())
			{
				Vector value = new Vector(Convert.ToDouble(tokenizerHelper.GetCurrentToken(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
				vectorCollection.Add(value);
			}
			return vectorCollection;
		}

		// Token: 0x060044DD RID: 17629 RVA: 0x0016EAD2 File Offset: 0x0016D0D2
		public VectorCollection()
		{
			this._collection = default(FrugalStructList<Vector>);
		}

		// Token: 0x060044DE RID: 17630 RVA: 0x0016EAE6 File Offset: 0x0016D0E6
		public VectorCollection(int capacity)
		{
			this._collection = new FrugalStructList<Vector>(capacity);
		}

		// Token: 0x060044DF RID: 17631 RVA: 0x0016EAFC File Offset: 0x0016D0FC
		public VectorCollection(IEnumerable<Vector> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				ICollection<Vector> collection2 = collection as ICollection<Vector>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Vector>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Vector>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Vector>);
						foreach (Vector value in collection)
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

		// Token: 0x04002BB5 RID: 11189
		private static VectorCollection s_empty;

		// Token: 0x04002BB6 RID: 11190
		internal FrugalStructList<Vector> _collection;

		// Token: 0x04002BB7 RID: 11191
		internal uint _version;

		// Token: 0x020006F7 RID: 1783
		public struct Enumerator : IEnumerator, IEnumerator<Vector>, IDisposable
		{
			// Token: 0x060044E0 RID: 17632 RVA: 0x0016EBA8 File Offset: 0x0016D1A8
			internal Enumerator(VectorCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = default(Vector);
			}

			// Token: 0x060044E1 RID: 17633 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060044E2 RID: 17634 RVA: 0x0016EBD0 File Offset: 0x0016D1D0
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					VectorCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x060044E3 RID: 17635 RVA: 0x0016EC61 File Offset: 0x0016D261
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

			// Token: 0x17000EDB RID: 3803
			// (get) Token: 0x060044E4 RID: 17636 RVA: 0x0016EC98 File Offset: 0x0016D298
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000EDC RID: 3804
			// (get) Token: 0x060044E5 RID: 17637 RVA: 0x0016ECA5 File Offset: 0x0016D2A5
			public Vector Current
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

			// Token: 0x04002BB8 RID: 11192
			private Vector _current;

			// Token: 0x04002BB9 RID: 11193
			private VectorCollection _list;

			// Token: 0x04002BBA RID: 11194
			private uint _version;

			// Token: 0x04002BBB RID: 11195
			private int _index;
		}
	}
}
